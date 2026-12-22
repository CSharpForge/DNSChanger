# DNSChanger

A lightweight Windows desktop app for viewing and changing the DNS servers used by your network adapters.

## Features

- Lists your network adapters, connected ones first, and shows the DNS servers each one uses right now (IPv4 and IPv6), including which provider that is
- Switches one adapter to a public DNS service (Cloudflare, Google, Quad9, OpenDNS, AdGuard, with malware and family filtering options), to your own servers, or back to automatic. Only the adapter you picked is changed
- Sets IPv6 DNS servers too, so IPv6 lookups don't quietly keep using your old servers
- Checks typed addresses before applying and shows Windows' own error if a change fails
- Clears the DNS cache after every change, or on its own with **Clear DNS cache**
- Opens without an administrator prompt; Windows asks for permission only when you apply a change

## Requirements

- Windows 10 or 11 with .NET Framework 4.8
- Administrator permission to apply a change (Windows shows its prompt when you press **Apply**)

## Download

Grab the latest build from the [Releases](../../releases) page.

## Building from source

1. Open `DNSChanger.sln` in Visual Studio 2019/2022 (or run `msbuild`/`nuget restore` from the command line)
2. Restore NuGet packages (Newtonsoft.Json)
3. Build the `DNSChanger` project in `Release` configuration

## Releases

Releases make themselves. Every push to `main` that changes the app (not just documents or
workflows) is built, gets the next version number (`1.0.0` becomes `1.0.1`) and is published on
the [Releases](../../releases) page by `.github/workflows/release.yml`. If something fails,
nothing is released. For a bigger step (`1.1.0` or `2.0.0`), run the Release workflow by hand from
the Actions tab and pick `minor` or `major`.

## Usage

1. Launch `DNSChanger.exe`
2. Pick a network adapter. The box under it shows what that adapter uses now
3. Choose **Automatic**, **A public DNS service** or **Custom servers**
4. Press **Apply** (or Enter) and approve the Windows prompt
5. Press **Refresh** (or F5) after plugging in or switching networks

The list of public DNS services lives in [`PredefinedDNSList.json`](DNSChanger/PredefinedDNSList.json) next to the app, so you can add your own. If that file is missing or can't be read, the built-in list is used.
