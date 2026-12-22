using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DNSChanger.Dns
{
    /// <summary>
    /// The app runs as a normal user. Only the moment of applying a change starts a second,
    /// elevated copy of DNSChanger.exe (Windows shows its administrator prompt for it).
    /// That copy does the one change, reports back over a named pipe and exits.
    /// </summary>
    internal static class ElevatedHelper
    {
        public const string ApplyArgument = "--apply-dns";
        public const string FlushArgument = "--flush-dns";

        private const int ErrorCancelled = 1223;

        public static bool IsHelperCall(string[] args)
        {
            return args != null && args.Length > 0 && (args[0] == ApplyArgument || args[0] == FlushArgument);
        }

        // ---- Normal (non-elevated) side ----

        public static Task<OperationResult> ApplyAsync(DnsChange change)
        {
            var args = new List<string>
            {
                ApplyArgument,
                null, // pipe name, filled in below
                change.Automatic ? "auto" : "static",
                IndexText(change.IPv4Index),
                IndexText(change.IPv6Index),
                ListText(change.IPv4),
                ListText(change.IPv6),
            };
            return RunElevatedAsync(args);
        }

        public static Task<OperationResult> FlushAsync()
        {
            return RunElevatedAsync(new List<string> { FlushArgument, null });
        }

        private static async Task<OperationResult> RunElevatedAsync(List<string> args)
        {
            var pipeName = "DNSChanger-" + Guid.NewGuid().ToString("N");
            args[1] = pipeName;

            using (var server = new NamedPipeServerStream(pipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous, 4096, 4096))
            using (var stopWaiting = new CancellationTokenSource())
            {
                // Read the report while the elevated copy runs, so its write never waits on us.
                var reportTask = ReadReportAsync(server, stopWaiting.Token);

                int exitCode;
                try
                {
                    var info = new ProcessStartInfo(Process.GetCurrentProcess().MainModule.FileName, string.Join(" ", args))
                    {
                        UseShellExecute = true,
                        Verb = "runas",
                    };

                    using (var process = Process.Start(info))
                    {
                        await Task.Run(() => process.WaitForExit()).ConfigureAwait(false);
                        exitCode = process.ExitCode;
                    }
                }
                catch (Win32Exception ex) when (ex.NativeErrorCode == ErrorCancelled)
                {
                    stopWaiting.Cancel();
                    return OperationResult.UserCancelled();
                }
                catch (Exception ex)
                {
                    stopWaiting.Cancel();
                    return OperationResult.Fail("Couldn't start the administrator step: " + ex.Message);
                }

                // The copy has exited, so anything it wrote is already in the pipe.
                if (await Task.WhenAny(reportTask, Task.Delay(2000)).ConfigureAwait(false) != reportTask) stopWaiting.Cancel();

                string report = null;
                try
                {
                    report = await reportTask.ConfigureAwait(false);
                }
                catch (Exception)
                {
                    // No report came back. Fall back to the exit code below.
                }

                return ParseReport(report, exitCode);
            }
        }

        private static async Task<string> ReadReportAsync(NamedPipeServerStream server, CancellationToken token)
        {
            await server.WaitForConnectionAsync(token).ConfigureAwait(false);
            var buffer = new byte[4096];
            var collected = new MemoryStream();
            int read;
            while ((read = await server.ReadAsync(buffer, 0, buffer.Length, token).ConfigureAwait(false)) > 0)
            {
                collected.Write(buffer, 0, read);
                if (collected.Length > 64 * 1024) break;
            }

            return Encoding.UTF8.GetString(collected.ToArray());
        }

        private static OperationResult ParseReport(string report, int exitCode)
        {
            if (!string.IsNullOrEmpty(report))
            {
                var newline = report.IndexOf('\n');
                var status = newline < 0 ? report : report.Substring(0, newline);
                var message = newline < 0 ? null : report.Substring(newline + 1).Trim();
                if (status == "OK") return OperationResult.Ok(message);
                return OperationResult.Fail(string.IsNullOrEmpty(message) ? "The change didn't go through." : message);
            }

            return exitCode == 0
                ? OperationResult.Ok()
                : OperationResult.Fail("The change didn't go through (error " + exitCode.ToString(CultureInfo.InvariantCulture) + ").");
        }

        private static string IndexText(int? index)
        {
            return index.HasValue ? index.Value.ToString(CultureInfo.InvariantCulture) : "-";
        }

        private static string ListText(IList<string> servers)
        {
            return servers == null || servers.Count == 0 ? "-" : string.Join(",", servers);
        }

        // ---- Elevated side ----

        /// <summary>Runs in the elevated copy. Every argument is checked again before use.</summary>
        public static int Run(string[] args)
        {
            if (args.Length < 2 || !IsPipeName(args[1])) return 64;
            var pipeName = args[1];

            OperationResult result;
            if (args[0] == FlushArgument)
            {
                result = DnsConfigurator.FlushCache();
            }
            else
            {
                DnsChange change;
                string error;
                if (!TryReadChange(args, out change, out error))
                {
                    Report(pipeName, OperationResult.Fail(error));
                    return 64;
                }

                result = DnsConfigurator.Apply(change);
            }

            Report(pipeName, result);
            return result.Success ? 0 : 1;
        }

        internal static bool TryReadChange(string[] args, out DnsChange change, out string error)
        {
            change = null;
            error = "The administrator step was started with unexpected settings.";
            if (args.Length != 7 || args[0] != ApplyArgument) return false;
            if (args[2] != "auto" && args[2] != "static") return false;

            int? ipv4Index, ipv6Index;
            if (!TryReadIndex(args[3], out ipv4Index) || !TryReadIndex(args[4], out ipv6Index)) return false;

            List<string> ipv4, ipv6;
            if (!TryReadList(args[5], true, out ipv4, out error) || !TryReadList(args[6], false, out ipv6, out error)) return false;

            change = new DnsChange
            {
                AdapterName = "This adapter",
                Automatic = args[2] == "auto",
                IPv4Index = ipv4Index,
                IPv6Index = ipv6Index,
                IPv4 = ipv4,
                IPv6 = ipv6,
            };

            if (!change.Automatic && ipv4Index != null && ipv4.Count == 0)
            {
                error = "No IPv4 DNS server was given.";
                return false;
            }

            return true;
        }

        private static bool TryReadIndex(string text, out int? index)
        {
            index = null;
            if (text == "-") return true;
            int value;
            if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value) || value <= 0) return false;
            index = value;
            return true;
        }

        private static bool TryReadList(string text, bool ipv4, out List<string> servers, out string error)
        {
            servers = new List<string>();
            error = null;
            if (text == "-") return true;

            var parts = text.Split(',');
            if (parts.Length > 2)
            {
                error = "Too many DNS servers were given.";
                return false;
            }

            foreach (var part in parts)
            {
                string value;
                var ok = ipv4 ? DnsAddress.TryParseIPv4(part, out value, out error) : DnsAddress.TryParseIPv6(part, out value, out error);
                if (!ok) return false;
                servers.Add(value);
            }

            return true;
        }

        private static bool IsPipeName(string text)
        {
            const string prefix = "DNSChanger-";
            return text.StartsWith(prefix, StringComparison.Ordinal) && text.Length == prefix.Length + 32
                && text.Substring(prefix.Length).All(Uri.IsHexDigit);
        }

        private static void Report(string pipeName, OperationResult result)
        {
            try
            {
                using (var client = new NamedPipeClientStream(".", pipeName, PipeDirection.Out))
                {
                    client.Connect(3000);
                    var text = (result.Success ? "OK" : "FAIL") + "\n" + (result.Message ?? string.Empty);
                    var bytes = Encoding.UTF8.GetBytes(text);
                    client.Write(bytes, 0, bytes.Length);
                }
            }
            catch (Exception)
            {
                // The window falls back to the exit code.
            }
        }
    }
}
