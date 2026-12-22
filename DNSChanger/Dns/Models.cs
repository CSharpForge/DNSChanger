using System.Collections.Generic;
using System.Linq;

namespace DNSChanger.Dns
{
    /// <summary>A network adapter and the DNS servers it uses right now.</summary>
    internal sealed class AdapterInfo
    {
        public AdapterInfo()
        {
            IPv4Servers = new List<string>();
            IPv6Servers = new List<string>();
        }

        /// <summary>The adapter's GUID, for example {6B7E...}.</summary>
        public string Id { get; set; }

        /// <summary>The name shown in Windows, for example Wi-Fi.</summary>
        public string Name { get; set; }

        /// <summary>The hardware description, for example Intel(R) Wi-Fi 6E AX211.</summary>
        public string Description { get; set; }

        public bool IsConnected { get; set; }

        /// <summary>The interface index for IPv4, or null when IPv4 is off for this adapter.</summary>
        public int? IPv4Index { get; set; }

        /// <summary>The interface index for IPv6, or null when IPv6 is off for this adapter.</summary>
        public int? IPv6Index { get; set; }

        public List<string> IPv4Servers { get; private set; }

        public List<string> IPv6Servers { get; private set; }

        /// <summary>True when the IPv4 DNS servers come from the network (DHCP), not typed in.</summary>
        public bool IPv4Automatic { get; set; }

        /// <summary>True when the IPv6 DNS servers come from the network, not typed in.</summary>
        public bool IPv6Automatic { get; set; }

        public bool IsAutomatic
        {
            get { return IPv4Automatic && (IPv6Index == null || IPv6Automatic); }
        }

        public override string ToString()
        {
            return Name + (IsConnected ? "  (connected)" : "  (not connected)");
        }
    }

    /// <summary>A public DNS service from the built-in list.</summary>
    internal sealed class DnsProvider
    {
        public DnsProvider()
        {
            IPv4 = new List<string>();
            IPv6 = new List<string>();
        }

        public string Name { get; set; }

        public string Description { get; set; }

        public List<string> IPv4 { get; set; }

        public List<string> IPv6 { get; set; }

        public bool Matches(AdapterInfo adapter)
        {
            return adapter != null && !adapter.IPv4Automatic && adapter.IPv4Servers.Count > 0
                && DnsAddress.SameServers(adapter.IPv4Servers, IPv4);
        }

        public override string ToString()
        {
            return Name;
        }
    }

    /// <summary>What to set on one adapter.</summary>
    internal sealed class DnsChange
    {
        public DnsChange()
        {
            IPv4 = new List<string>();
            IPv6 = new List<string>();
        }

        public string AdapterId { get; set; }

        public string AdapterName { get; set; }

        public int? IPv4Index { get; set; }

        public int? IPv6Index { get; set; }

        /// <summary>True to go back to the servers the network hands out.</summary>
        public bool Automatic { get; set; }

        public List<string> IPv4 { get; set; }

        /// <summary>When empty, IPv6 goes back to automatic.</summary>
        public List<string> IPv6 { get; set; }

        /// <summary>True when applying this change would leave the adapter exactly as it is.</summary>
        public bool IsAlreadyApplied(AdapterInfo adapter)
        {
            if (adapter == null) return false;

            if (Automatic) return adapter.IsAutomatic;

            if (adapter.IPv4Automatic || !DnsAddress.SameServers(adapter.IPv4Servers, IPv4)) return false;
            if (IPv6Index == null) return true;
            if (IPv6.Count == 0) return adapter.IPv6Automatic;
            return !adapter.IPv6Automatic && DnsAddress.SameServers(adapter.IPv6Servers, IPv6);
        }
    }

    internal sealed class OperationResult
    {
        public bool Success { get; private set; }

        /// <summary>True when the person said no to the Windows administrator prompt.</summary>
        public bool Cancelled { get; private set; }

        public string Message { get; private set; }

        public static OperationResult Ok(string message = null)
        {
            return new OperationResult { Success = true, Message = message };
        }

        public static OperationResult Fail(string message)
        {
            return new OperationResult { Message = message };
        }

        public static OperationResult UserCancelled()
        {
            return new OperationResult { Cancelled = true, Message = "Nothing changed, because the administrator prompt was cancelled." };
        }

        public static string JoinServers(IEnumerable<string> servers)
        {
            var list = (servers ?? Enumerable.Empty<string>()).ToList();
            return list.Count == 0 ? "none" : string.Join(", ", list);
        }
    }
}
