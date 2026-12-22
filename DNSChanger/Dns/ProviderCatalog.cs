using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace DNSChanger.Dns
{
    /// <summary>
    /// Loads the list of DNS services from PredefinedDNSList.json next to the app.
    /// If that file is missing or broken, the built-in list is used instead.
    /// </summary>
    internal static class ProviderCatalog
    {
        public const string FileName = "PredefinedDNSList.json";

        public static List<DnsProvider> Load(string folder)
        {
            try
            {
                var path = Path.Combine(folder ?? AppDomain.CurrentDomain.BaseDirectory, FileName);
                if (File.Exists(path))
                {
                    var fromFile = Clean(JsonConvert.DeserializeObject<List<DnsProvider>>(File.ReadAllText(path)));
                    if (fromFile.Count > 0) return fromFile;
                }
            }
            catch (Exception)
            {
                // A hand-edited file with a typo shouldn't stop the app. Fall back to the built-in list.
            }

            return BuiltIn();
        }

        /// <summary>Keeps only entries with a name and at least one valid IPv4 address.</summary>
        public static List<DnsProvider> Clean(IEnumerable<DnsProvider> providers)
        {
            var result = new List<DnsProvider>();
            foreach (var provider in providers ?? Enumerable.Empty<DnsProvider>())
            {
                if (provider == null || string.IsNullOrWhiteSpace(provider.Name)) continue;

                var clean = new DnsProvider { Name = provider.Name.Trim(), Description = (provider.Description ?? string.Empty).Trim() };
                foreach (var text in (provider.IPv4 ?? new List<string>()).Take(2))
                {
                    string value, error;
                    if (DnsAddress.TryParseIPv4(text, out value, out error)) clean.IPv4.Add(value);
                }

                foreach (var text in (provider.IPv6 ?? new List<string>()).Take(2))
                {
                    string value, error;
                    if (DnsAddress.TryParseIPv6(text, out value, out error)) clean.IPv6.Add(value);
                }

                if (clean.IPv4.Count > 0) result.Add(clean);
            }

            return result;
        }

        /// <summary>Addresses checked against each service's own documentation in December 2026.</summary>
        public static List<DnsProvider> BuiltIn()
        {
            return new List<DnsProvider>
            {
                Make("Cloudflare", "Fast, no filtering.", "1.1.1.1", "1.0.0.1", "2606:4700:4700::1111", "2606:4700:4700::1001"),
                Make("Cloudflare (block malware)", "Blocks known malware sites.", "1.1.1.2", "1.0.0.2", "2606:4700:4700::1112", "2606:4700:4700::1002"),
                Make("Cloudflare (block malware and adult content)", "Family filter.", "1.1.1.3", "1.0.0.3", "2606:4700:4700::1113", "2606:4700:4700::1003"),
                Make("Google Public DNS", "No filtering.", "8.8.8.8", "8.8.4.4", "2001:4860:4860::8888", "2001:4860:4860::8844"),
                Make("Quad9 (block malware)", "Blocks known malware sites.", "9.9.9.9", "149.112.112.112", "2620:fe::fe", "2620:fe::9"),
                Make("Quad9 (no blocking)", "No filtering.", "9.9.9.10", "149.112.112.10", "2620:fe::10", "2620:fe::fe:10"),
                Make("OpenDNS Home", "Blocks phishing sites.", "208.67.222.222", "208.67.220.220", "2620:119:35::35", "2620:119:53::53"),
                Make("AdGuard (block ads and trackers)", "Blocks ads, trackers and phishing.", "94.140.14.14", "94.140.15.15", "2a10:50c0::ad1:ff", "2a10:50c0::ad2:ff"),
                Make("AdGuard Family", "Blocks ads, trackers and adult content, and turns on safe search.", "94.140.14.15", "94.140.15.16", "2a10:50c0::bad1:ff", "2a10:50c0::bad2:ff"),
                Make("AdGuard (no filtering)", "No filtering.", "94.140.14.140", "94.140.14.141", "2a10:50c0::1:ff", "2a10:50c0::2:ff"),
            };
        }

        private static DnsProvider Make(string name, string description, string v4a, string v4b, string v6a, string v6b)
        {
            var provider = new DnsProvider { Name = name, Description = description };
            provider.IPv4.Add(v4a);
            provider.IPv4.Add(v4b);
            provider.IPv6.Add(v6a);
            provider.IPv6.Add(v6b);
            return provider;
        }
    }
}
