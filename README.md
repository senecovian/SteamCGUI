# SteamCGUI ![GitHub Downloads (all assets, all releases)](https://img.shields.io/github/downloads/senecovian/SteamCGUI/total)

A WPF Fluent interface for [SteamCMD](https://developer.valvesoftware.com/wiki/SteamCMD) with a Workshop browser and downloader.

![Workshop browser](docs/screenshots/workshop-browser.png)

| Apps and servers | All commands | Variables |
| --- | --- | --- |
| ![Apps and servers](docs/screenshots/apps-and-servers.png) | ![All commands](docs/screenshots/all-commands.png) | ![Variables](docs/screenshots/variables.png) |

## What it covers

| Page | Purpose |
| --- | --- |
| Account | Password, Steam Guard, anonymous, offline and token sign-in, licenses, packages |
| Apps and servers | Install, update, verify, uninstall, launch, betas, languages, platforms, download limits |
| App info and depots | App metadata, branches, depots, manifests and direct depot downloads |
| Workshop browser | Browse Steam and queue the current item or collection |
| Workshop downloads | Queue, retries, library, update checks and installation into supported games |
| Workshop publishing | Create or update items and their VDF files |
| App builds | Create, preview and upload SteamPipe builds |
| All commands | Every SteamCMD command with typed arguments |
| Variables | Every SteamCMD variable, with values that can be applied at each start |
| Scripts | Write, run and export SteamCMD scripts |

The command and variable lists come from SteamCMD's own `find` output. **Refresh** reads them again, so commands added by later SteamCMD versions also appear.

The start page, the pages shown in the menu and the theme can be changed in **Settings**. So can the console, which is hidden by default and on the Workshop pages. The theme follows Windows by default and changes as soon as it is saved.

SteamCGUI checks this repository for a newer release when it starts, shows what changed and updates itself with one click. In **Settings** the check can be turned off, or updates can be installed automatically.

## Requirements

- 64-bit Windows 10 version 1809 or later
- Microsoft Edge WebView2 Runtime for the Workshop browser
- Internet access

SteamCMD is downloaded from Valve on first use, or an existing copy can be chosen. Data is kept in a `data` folder beside the program, or in `%LOCALAPPDATA%\SteamCGUI` when that folder is not writable. Passwords are passed to SteamCMD and never saved.

## Building

Requires the .NET 11 SDK.

```powershell
dotnet publish src/SteamCGUI/SteamCGUI.csproj -c Release -o publish
```

## License

[GNU Lesser General Public License, version 2.1](LICENSE). Not affiliated with Valve.

The program includes the Microsoft Edge WebView2 SDK, Copyright (C) Microsoft Corporation, under its [BSD-style license](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.4443.33/License).
