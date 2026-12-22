using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Principal;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace DNSChanger.Dns
{
    /// <summary>What the window needs from Windows. Kept behind an interface so the window can be tried without touching real settings.</summary>
    internal interface IDnsBackend
    {
        /// <summary>True when the app already runs as administrator, so no prompt is needed.</summary>
        bool IsElevated { get; }

        IList<AdapterInfo> GetAdapters();

        Task<OperationResult> ApplyAsync(DnsChange change);

        Task<OperationResult> FlushCacheAsync();
    }

    internal sealed class WindowsDnsBackend : IDnsBackend
    {
        public bool IsElevated
        {
            get
            {
                using (var identity = WindowsIdentity.GetCurrent())
                {
                    return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
        }

        public IList<AdapterInfo> GetAdapters()
        {
            var adapters = new List<AdapterInfo>();
            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback
                    || nic.NetworkInterfaceType == NetworkInterfaceType.Tunnel
                    || !Enum.IsDefined(typeof(NetworkInterfaceType), nic.NetworkInterfaceType))
                    continue;

                try
                {
                    adapters.Add(Read(nic));
                }
                catch (NetworkInformationException)
                {
                    // The adapter went away while we were reading it.
                }
            }

            return adapters
                .OrderByDescending(a => a.IsConnected)
                .ThenBy(a => a.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        private static AdapterInfo Read(NetworkInterface nic)
        {
            var info = new AdapterInfo
            {
                Id = nic.Id,
                Name = nic.Name,
                Description = nic.Description,
                IsConnected = nic.OperationalStatus == OperationalStatus.Up,
            };

            var props = nic.GetIPProperties();
            info.IPv4Index = TryIndex(() => props.GetIPv4Properties());
            info.IPv6Index = TryIndex(() => props.GetIPv6Properties());

            foreach (var address in props.DnsAddresses)
            {
                var text = DnsAddress.FromSystem(address);
                if (text == null) continue;
                if (address.AddressFamily == AddressFamily.InterNetwork) info.IPv4Servers.Add(text);
                else if (address.AddressFamily == AddressFamily.InterNetworkV6) info.IPv6Servers.Add(text);
            }

            // Typed-in servers are read from where Windows keeps them, so they show even while the adapter is disconnected.
            var typedIPv4 = TypedInServers(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces\" + nic.Id, true);
            var typedIPv6 = TypedInServers(@"SYSTEM\CurrentControlSet\Services\Tcpip6\Parameters\Interfaces\" + nic.Id, false);
            info.IPv4Automatic = typedIPv4.Count == 0;
            info.IPv6Automatic = typedIPv6.Count == 0;
            if (!info.IPv4Automatic)
            {
                info.IPv4Servers.Clear();
                info.IPv4Servers.AddRange(typedIPv4);
            }

            if (!info.IPv6Automatic)
            {
                info.IPv6Servers.Clear();
                info.IPv6Servers.AddRange(typedIPv6);
            }

            return info;
        }

        private static int? TryIndex(Func<IPv4InterfaceProperties> read)
        {
            try
            {
                var props = read();
                return props == null ? (int?)null : props.Index;
            }
            catch (NetworkInformationException)
            {
                return null;
            }
        }

        private static int? TryIndex(Func<IPv6InterfaceProperties> read)
        {
            try
            {
                var props = read();
                return props == null ? (int?)null : props.Index;
            }
            catch (NetworkInformationException)
            {
                return null;
            }
        }

        /// <summary>Windows keeps typed-in DNS servers in the adapter's NameServer value. Empty means automatic.</summary>
        private static List<string> TypedInServers(string keyPath, bool ipv4)
        {
            var servers = new List<string>();
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(keyPath))
                {
                    var value = key == null ? null : key.GetValue("NameServer") as string;
                    if (string.IsNullOrWhiteSpace(value)) return servers;

                    foreach (var part in value.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        string normalized, error;
                        var ok = ipv4 ? DnsAddress.TryParseIPv4(part, out normalized, out error) : DnsAddress.TryParseIPv6(part, out normalized, out error);
                        if (ok && !servers.Contains(normalized)) servers.Add(normalized);
                    }
                }
            }
            catch (Exception)
            {
                // Can't read it: treat as automatic and show what the adapter reports.
            }

            return servers;
        }

        public Task<OperationResult> ApplyAsync(DnsChange change)
        {
            if (IsElevated) return Task.Run(() => DnsConfigurator.Apply(change));
            return ElevatedHelper.ApplyAsync(change);
        }

        public async Task<OperationResult> FlushCacheAsync()
        {
            // Clearing the cache usually works without administrator rights. Ask for them only if it doesn't.
            var result = await Task.Run(() => DnsConfigurator.FlushCache()).ConfigureAwait(false);
            if (result.Success || IsElevated) return result;
            return await ElevatedHelper.FlushAsync().ConfigureAwait(false);
        }
    }
}
