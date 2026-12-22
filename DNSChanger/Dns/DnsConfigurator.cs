using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace DNSChanger.Dns
{
    /// <summary>
    /// Changes DNS settings with netsh, one adapter at a time. Needs administrator rights,
    /// so it runs either in an elevated copy of the app or in the app itself when it was
    /// started as administrator.
    /// </summary>
    internal static class DnsConfigurator
    {
        public static OperationResult Apply(DnsChange change)
        {
            if (change.IPv4Index == null && change.IPv6Index == null)
                return OperationResult.Fail(change.AdapterName + " has neither IPv4 nor IPv6 turned on, so it has no DNS settings to change.");

            if (change.IPv4Index != null)
            {
                var ipv4 = change.Automatic ? SetAutomatic("ipv4", change.IPv4Index.Value) : SetStatic("ipv4", change.IPv4Index.Value, change.IPv4);
                if (!ipv4.Success) return ipv4;
            }

            if (change.IPv6Index != null)
            {
                // Without IPv6 servers, IPv6 goes back to automatic rather than keeping old typed-in servers.
                var ipv6 = change.Automatic || change.IPv6.Count == 0
                    ? SetAutomatic("ipv6", change.IPv6Index.Value)
                    : SetStatic("ipv6", change.IPv6Index.Value, change.IPv6);
                if (!ipv6.Success) return ipv6;
            }

            // Forget answers from the old servers so the change takes effect straight away.
            FlushCache();
            return OperationResult.Ok();
        }

        public static OperationResult FlushCache()
        {
            var result = Run("ipconfig.exe", "/flushdns");
            return result.ExitCode == 0
                ? OperationResult.Ok()
                : OperationResult.Fail("Windows couldn't clear the DNS cache. " + result.Output);
        }

        private static OperationResult SetAutomatic(string family, int index)
        {
            var result = Netsh(string.Format(CultureInfo.InvariantCulture,
                "interface {0} set dnsservers name={1} source=dhcp", family, index));
            return ToResult(result, family);
        }

        private static OperationResult SetStatic(string family, int index, IList<string> servers)
        {
            if (servers == null || servers.Count == 0)
                return OperationResult.Fail("No " + (family == "ipv4" ? "IPv4" : "IPv6") + " DNS server was given.");

            var first = Netsh(string.Format(CultureInfo.InvariantCulture,
                "interface {0} set dnsservers name={1} source=static address={2} register=primary validate=no",
                family, index, servers[0]));
            if (first.ExitCode != 0) return ToResult(first, family);

            for (int i = 1; i < servers.Count; i++)
            {
                var next = Netsh(string.Format(CultureInfo.InvariantCulture,
                    "interface {0} add dnsservers name={1} address={2} index={3} validate=no",
                    family, index, servers[i], i + 1));
                if (next.ExitCode != 0) return ToResult(next, family);
            }

            return OperationResult.Ok();
        }

        private static OperationResult ToResult(CommandResult result, string family)
        {
            if (result.ExitCode == 0) return OperationResult.Ok();

            var message = "Windows couldn't change the " + (family == "ipv4" ? "IPv4" : "IPv6") + " DNS servers.";
            if (!string.IsNullOrWhiteSpace(result.Output)) message += " " + result.Output.Trim();
            return OperationResult.Fail(message);
        }

        private static CommandResult Netsh(string arguments)
        {
            return Run("netsh.exe", arguments);
        }

        private static CommandResult Run(string fileName, string arguments)
        {
            // Always the copy in the Windows folder. By name alone, Windows would look next to DNSChanger.exe
            // first, and this runs as administrator.
            var system = Environment.SystemDirectory;
            var info = new ProcessStartInfo(Path.Combine(system, fileName), arguments)
            {
                WorkingDirectory = system,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.Default,
                StandardErrorEncoding = Encoding.Default,
            };

            try
            {
                using (var process = Process.Start(info))
                {
                    var output = process.StandardOutput.ReadToEndAsync();
                    var error = process.StandardError.ReadToEnd();
                    process.WaitForExit();
                    var text = (output.Result + " " + error).Trim();
                    return new CommandResult(process.ExitCode, text);
                }
            }
            catch (Exception ex)
            {
                return new CommandResult(-1, ex.Message);
            }
        }

        private struct CommandResult
        {
            public CommandResult(int exitCode, string output)
            {
                ExitCode = exitCode;
                Output = output;
            }

            public int ExitCode;
            public string Output;
        }
    }
}
