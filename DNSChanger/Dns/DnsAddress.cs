using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace DNSChanger.Dns
{
    /// <summary>Checks and normalizes the DNS server addresses people type in.</summary>
    internal static class DnsAddress
    {
        private static readonly Regex DottedQuad = new Regex(@"^\d{1,3}(\.\d{1,3}){3}$", RegexOptions.CultureInvariant);

        /// <summary>
        /// Reads an IPv4 address such as 1.1.1.1. Shorthand forms that Windows would also
        /// accept (for example "1" for 0.0.0.1) are refused, because they are almost always typos.
        /// </summary>
        public static bool TryParseIPv4(string text, out string normalized, out string error)
        {
            normalized = null;
            error = null;
            var value = (text ?? string.Empty).Trim();

            IPAddress address;
            if (!DottedQuad.IsMatch(value) || !IPAddress.TryParse(value, out address)
                || address.AddressFamily != AddressFamily.InterNetwork)
            {
                error = "\"" + value + "\" isn't an IPv4 address. It should look like 1.1.1.1.";
                return false;
            }

            var bytes = address.GetAddressBytes();
            if (bytes[0] == 0 || bytes[0] >= 224 || IPAddress.Broadcast.Equals(address))
            {
                error = value + " can't be used as a DNS server.";
                return false;
            }

            normalized = address.ToString();
            return true;
        }

        /// <summary>Reads an IPv6 address such as 2606:4700:4700::1111.</summary>
        public static bool TryParseIPv6(string text, out string normalized, out string error)
        {
            normalized = null;
            error = null;
            var value = (text ?? string.Empty).Trim();

            IPAddress address;
            if (value.IndexOf(':') < 0 || value.IndexOf('%') >= 0 || !IPAddress.TryParse(value, out address)
                || address.AddressFamily != AddressFamily.InterNetworkV6)
            {
                error = "\"" + value + "\" isn't an IPv6 address. It should look like 2606:4700:4700::1111.";
                return false;
            }

            if (IPAddress.IPv6Any.Equals(address) || IPAddress.IPv6Loopback.Equals(address) || address.IsIPv6Multicast)
            {
                error = value + " can't be used as a DNS server.";
                return false;
            }

            normalized = address.ToString();
            return true;
        }

        /// <summary>
        /// Normalizes an address Windows reports, dropping any "%12" zone suffix.
        /// Returns null for addresses that only mean "no server set".
        /// </summary>
        public static string FromSystem(IPAddress address)
        {
            if (address == null) return null;

            if (address.AddressFamily == AddressFamily.InterNetworkV6)
            {
                // Windows lists fec0:0:0:ffff::1, ::2 and ::3 when no IPv6 DNS server is known.
                if (address.IsIPv6SiteLocal) return null;
                var copy = new IPAddress(address.GetAddressBytes());
                return copy.ToString();
            }

            return address.ToString();
        }

        /// <summary>True when both lists hold the same addresses, in any order.</summary>
        public static bool SameServers(IEnumerable<string> a, IEnumerable<string> b)
        {
            var left = new HashSet<string>(a ?? Enumerable.Empty<string>());
            var right = new HashSet<string>(b ?? Enumerable.Empty<string>());
            return left.SetEquals(right);
        }
    }
}
