# Ec Data

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Ec/Assets/takt-txt.png" alt="Ec Data" width="96" />
</p>

<p align="center"><strong>Calculate takt · Balance the line · Stabilize production</strong></p>

Read fixed-length `ec.txt` and `ec-sub.txt` (SAP 4110 / UTF-8), import them into the business tables, and optionally sync to the design change database.

Windows 10.0.17763 or later · WinUI 3 · Self-contained

> [!NOTE]
> Project **Takt.EcnTxt** · Version **0.1.0.0** · Developer **Takt365**.
> Copy `appsettings.example.json` to `appsettings.json` and fill in the local connection string. Do not commit `appsettings.json`.

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/en-US/main.png" alt="Main window" width="860" />
</p>

<p align="center"><em>Main window. Left pane: Home, Settings, Import, Ec Query, Identity, Localization, Logs, and Help.</em></p>

[Highlights](#highlights) ·
[Install](#install) ·
[First run](#first-run) ·
[Daily use](#daily-use) ·
[How it works](#how-it-works) ·
[Configuration](#configuration) ·
[Required components](#required-components) ·
[Project layout](#project-layout) ·
[Development](#development) ·
[Help](#help) ·
[Screenshots](#screenshots) ·
[License](#license)

---

## Highlights

### Preview, then import
Confirm the import folder, preview EcHeader and EcLine, then import into the business tables. Sync to the design change database when needed.

### Keep the source files
After a successful import, the app **copies** timestamped files into `BackFile`. Source files stay in the import folder for another preview or import.

### Query by change number
Look up imported data by Ecn number and other conditions. Export is supported.

---

## Install

1. Run `Takt.EcnTxt-{version}-win-x86_64.exe` or `Takt.EcnTxt-{version}-win-arm64.exe`. You can also extract `artifacts\publish\{tfm}\win-x86`, `win-x64`, or `win-arm64` and run `Takt.Ec.exe`.
2. Confirm the install folder contains `appsettings.json` with the local connection string.

Setup first checks the installed OS, architecture, .NET Desktop Runtime 8.0 or later, and the Visual C++ redistributable. If they do not match, it reports the current version, the required version, and how to install or upgrade.

The first install needs administrator rights. Install the installer that matches the machine architecture.

---

## First run

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/en-US/login.png" alt="Sign-in window" width="640" />
</p>

<p align="center"><em>Sign-in window: current domain user, Cancel / Sign in.</em></p>

1. Start the app and sign in with the current domain user.
2. Open the main window.
3. Open Settings → Directory and confirm the import folder that holds `ec.txt` and `ec-sub.txt`. The backup folder is `BackFile` under that folder.

---

## Daily use

| Page | What it does |
|---|---|
| Home | Shortcuts to the main tasks. |
| Settings | Tabs: Directory, Configs, and Passwords. Directory switches the import folder. Backup becomes `BackFile` under that folder. Configs shows the current database environment. |
| Import | Preview `ec.txt` / `ec-sub.txt`, then import into the business tables. Sync to the design change database when needed. |
| Ec Query | Query imported data by Ecn number and other conditions. Export is supported. |
| Help | Tabs: Docs, License, About, and System Info. |

---

## How it works

1. Confirm the import folder, then choose Preview.
2. Check EcHeader and EcLine, then Import into the business tables.
3. When needed, sync to the design change database.

After a successful import, source files are **copied** to the backup folder. File names look like:

- `yyyyMMddHHmm_manual_ec.txt`
- `yyyyMMddHHmm_manual_ec-sub.txt`

If the same name already exists, `_n` is appended. Source files stay in the import folder.

---

## Configuration

| Node | Purpose |
|---|---|
| `ConnectionStrings:Default` | MSSQL connection string. See `appsettings.example.json`. Real values go only in local `appsettings.json`. |
| `Database:InitDb` | `true` creates the database and tables. |
| `Import:DefaultDirectory` | Default TXT folder. |

Version and copyright come from `Directory.Build.props` in the repo root.

---

## Required components

Keep **build tools** and **runtime** separate. Installing only the Visual C++ redistributable cannot compile. Installing only MSVC build tools can compile; the target machine still needs the Visual C++ redistributable.

### Development machine

Used by `.\build.bat`, `.\startup.bat`, and Visual Studio F5.

| Component | Required | Notes |
|---|---|---|
| Windows 10.0.17763 or later | Yes | `TargetPlatformMinVersion=10.0.17763.0` |
| .NET 10 SDK | Yes | https://dotnet.microsoft.com/download/dotnet/10.0 |
| MSVC build tools | Yes | Build Tools: https://aka.ms/vs/17/release/vs_BuildTools.exe. Select Desktop development with C++ / MSVC build tools. |
| Visual Studio IDE | Optional | A C++ workload is enough. Without the IDE, use Build Tools. |
| Local MSSQL | No | Connect to the server in the connection string. |

`.\build.bat` installs missing .NET 10 SDK and MSVC Build Tools.

### Packaging machine

On top of a complete development machine:

| Component | Required | Notes |
|---|---|---|
| Inno Setup 7 | Yes, for `package.bat` | https://jrsoftware.org/isdl.php · `winget install JRSoftware.InnoSetup.7` |
| MSVC ARM64 build tools | Yes, for ARM packaging | `Microsoft.VisualStudio.Component.VC.Tools.ARM64`. `publish.bat` checks this. |

### End-user machine

Publish uses `--self-contained` + `WindowsAppSDKSelfContained=true` + Unpackaged.

| Component | Required | Notes |
|---|---|---|
| Windows 10.0.17763 or later | Yes | Setup checks the installed version first. |
| Matching architecture | Yes | Install the matching installer. |
| Visual C++ redistributable | Yes, if the OS does not already include it | [Latest supported downloads](https://learn.microsoft.com/cpp/windows/latest-supported-vc-redist) |
| .NET Desktop Runtime 8.0 or later | Yes | Setup asks to install the matching architecture if needed. |
| Windows App SDK runtime | No separate install | Bundled by `WindowsAppSDKSelfContained=true`. |
| MSVC build tools, Visual Studio, SDK, Inno Setup | No | Development and packaging only. |
| Local MSSQL | No | The client connects to the remote database. |

---

## Project layout

```
Takt.EcnTxt.slnx
src/
├── Takt.Models          ← anemic entities (SqlSugar attributes) + DTOs/constants & seeds/enums/paging & utilities; repository & port interfaces, RBAC, config options
├── Takt.Infrastructure  ← SqlSugar context & schema, generic repository TaktRepository<T> (with transactions), config, Serilog logging, DPAPI crypto & current user
├── Takt.Services        ← use cases & interfaces: Auth/Biz service interfaces & implementations, FluentValidation, Mapster; coordinates ITaktRepository<T> without owning a DB connection
└── Takt.Ec            ← startup project (WinUI 3): windows/pages/controls, ViewModels (MVVM), commands/binding/navigation, localization; business via Services, connection test/password re-encrypt/config read-write reach Infrastructure directly
    └── Docs
        ├── Images/{language}/              ← screenshots shared by README and the guide
        └── Guides/{language}/index.html    ← in-app guide
```

Dependency direction: `Takt.Ec → Takt.Services → Takt.Models` and `Takt.Ec → Takt.Infrastructure → Takt.Models` (UI references both Services and Infrastructure).  
Targets: `net8.0-windows10.0.26100.0`, `net9.0-windows10.0.26100.0`, `net10.0-windows10.0.26100.0`.

---

## Development

```bat
.\build.bat
.\startup.bat
.\publish.bat
.\package.bat
```

| Script | Purpose |
|---|---|
| `build.bat` | Install missing .NET 10 SDK and MSVC Build Tools, then build |
| `startup.bat` | `dotnet watch --project src/Takt.Ec run` |
| `publish.bat` | Self-contained publish: .NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | Call `publish.bat` first, then use Inno Setup 7 to build `-win-x86_64` and `-win-arm64` installers |

```text
.\package.bat
→ artifacts\setup\Takt.EcnTxt-{version}-win-x86_64.exe
→ artifacts\setup\Takt.EcnTxt-{version}-win-arm64.exe
```

---

## Help

Open Help on the left pane:

- **Docs**: in-app guide. Loads `Docs\Guides\{language}\index.html`.
- **License**: proprietary license and copyright.
- **About**: product name, version, and developer.
- **System Info**: current database environment.

---

## Screenshots

The in-app guide loads `src/Takt.Ec/Docs/Guides/{language}/index.html` for the current language. Screenshots live only in `src/Takt.Ec/Docs/Images/{language}/` and are shared by the guide and this README. Other language folders show the same pages with a different UI language: `zh-CN`, `en-US`, `ja-JP`, `zh-HK`.

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/en-US/import.png" alt="TXT import" width="860" />
</p>

<p align="center"><em>TXT import</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/en-US/query.png" alt="Ec Query" width="860" />
</p>

<p align="center"><em>Ec Query</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/en-US/dirs.png" alt="Settings → Directory" width="860" />
</p>

<p align="center"><em>Settings → Directory</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/en-US/system.png" alt="Help → System Info" width="860" />
</p>

<p align="center"><em>Help → System Info</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/en-US/perm.png" alt="Authentication" width="860" />
</p>

<p align="center"><em>Authentication</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/en-US/culture.png" alt="Localization" width="860" />
</p>

<p align="center"><em>Localization</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/en-US/help.png" alt="Docs" width="860" />
</p>

<p align="center"><em>Docs</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/en-US/license.png" alt="License" width="860" />
</p>

<p align="center"><em>License</em></p>

<p align="center">
  <img src="src/Takt.Ec/Docs/Images/en-US/about.png" alt="About" width="860" />
</p>

<p align="center"><em>About</em></p>

Refresh screenshots, save them to `src\Takt.Ec\Docs\Images\{language}`, and sync them to output `Docs\Images`:

```powershell
.\tools\Capture-DocsScreenshots.ps1
```

---

## License

| Item | Content |
|---|---|
| Project | Takt.EcnTxt |
| Product | Ec Data |
| Developer | Takt365 |
| Version | 0.1.0.0 |
| License | Proprietary software. Copying, modification, distribution, or other use without authorization is not allowed. |
| Copyright | Copyright (c) 2025-2026 Takt Technology Co., Ltd. All rights reserved. |

Keep the line on the customer's takt.
