<div align="center">
  <img src="assets/branding/jarvis_logo.png" width="112" alt="JARVIS logo">
  <h1>JARVIS — Intelligent File Organizer</h1>
  <p><strong>Organize intelligently. Work effortlessly.</strong></p>
  <p>Native Windows file discovery, local classification and continuous workspace monitoring.</p>

  [![Version](https://img.shields.io/badge/release-v0.1.0--alpha-D4B483?labelColor=1B1B1B&style=flat-square)](https://github.com/Siddhantnaik909/jarvis-file-organizer/releases)
  [![Windows](https://img.shields.io/badge/platform-Windows%20x64-D4B483?labelColor=1B1B1B&style=flat-square)](#system-requirements)
  ![C#](https://img.shields.io/badge/C%23-WPF-D4B483?labelColor=1B1B1B&style=flat-square)
  ![.NET](https://img.shields.io/badge/.NET-10-D4B483?labelColor=1B1B1B&style=flat-square)
  [![Build](https://github.com/Siddhantnaik909/jarvis-file-organizer/actions/workflows/build.yml/badge.svg)](https://github.com/Siddhantnaik909/jarvis-file-organizer/actions/workflows/build.yml)

  **[Downloads](#installation) · [Product website](https://siddhantnaik909.github.io/jarvis-file-organizer/) · [How it works](#how-it-works) · [Architecture](#architecture) · [Documentation](#documentation) · [Roadmap](#roadmap)**
</div>

<img src="assets/animations/jarvis-banner.svg" width="100%" alt="JARVIS — a local-first Windows workspace for discovering, understanding and organizing files">

> [!IMPORTANT]
> **Early alpha — v0.1.0-alpha.** Test with a disposable sample folder first. Persistent SQLite inventory, complete incremental analysis, advanced duplicate handling and native recovery are roadmap items. The binaries are reported unsigned; clean-profile installation and full DPI compatibility testing remain pending.

## Overview

Files accumulate across downloads, working folders, client projects and external drives. JARVIS provides a single native workspace for inspecting those locations and categorizing files using local rules.

Unlike a browser-based dashboard, the current desktop edition is built with C# and WPF and is distributed as a self-contained Windows x64 application. No separately installed Python runtime or localhost HTTP server is intended for normal operation.

### Who is it for?

| Workspace | Examples |
| --- | --- |
| Personal | Documents, photos, downloads and archives |
| Developers | Source code, software projects and installers |
| Professionals | Reports, tender documents and client work |
| Students | Notes, certificates and learning materials |

## How it works

<img src="assets/animations/organization-flow.svg" width="100%" alt="Illustrative workflow: select a location, scan, classify and monitor">

*Conceptual workflow animation, not a recording of the running application. The alpha currently focuses on discovery, scanning, rule-based classification and monitoring.*

1. Choose the locations you want to inspect in the first-run experience.
2. Scan accessible files in those locations.
3. View classifications based on local rules.
4. Open a file using its Windows-associated application.
5. Monitor changes while JARVIS is running.

Automatic organization, persistent intelligence and full recovery are future stages; no assumption should be made that a suggested category has already moved a file.

<details>
<summary>See an illustrative before-and-after workspace</summary>

| Before | Suggested category |
| --- | --- |
| Document_final2.pdf | Documents |
| IMG_0023.jpg | Media & Design |
| Project_Source.zip | Archives |
| RFP_Tender_Draft.xlsx | Tenders & PreSales |
| Setup_Tool.exe | Software & Installers |

These are synthetic examples, not contents from a real user's device.

</details>

## Features

| Capability | Alpha status |
| --- | --- |
| Native WPF desktop interface | Implemented |
| Obsidian & Champagne branding | Implemented |
| Windows location and drive discovery | Implemented |
| First-run location selection | Implemented |
| Asynchronous folder scanning | Implemented |
| Local rule-based classification | Implemented |
| Credential filename flagging | Implemented |
| Recursive file change monitoring | Implemented |
| Native file opening | Implemented |
| Adaptive main-window layout | Implemented; broader DPI testing pending |
| SQLite persistent file inventory | Planned |
| Persistent incremental analysis and rule editor | Planned |
| Tray operation and scheduled automation | Planned |
| Expanded duplicate management, approvals and recovery | Planned |

Implementation labels reflect the current repository documentation; they do not constitute independent runtime acceptance tests.

## Architecture

The alpha uses a native presentation layer and local file services. This diagram shows the currently documented components rather than a proposed database architecture.

```mermaid
flowchart TB
    UI["Native WPF interface"] --> MW["MainWindow"]
    UI --> FR["FirstRunWindow"]
    MW --> SC["Asynchronous folder scanner"]
    MW --> CL["ClassifierService · local rules"]
    MW --> FS["FileSystemWatcher"]
    FR --> ROOT["Selected locations"]
    SC --> ROOT
    FS --> ROOT
    ROOT --> WIN["Windows filesystem"]
```

<details>
<summary>Planned intelligent automation pipeline</summary>

The following is the proposed architecture for future alpha milestones, not a claim that the current binary implements it.

```mermaid
flowchart TD
    A["File event"] --> B["Debounce and readiness check"]
    B --> C["Extract metadata"]
    C --> D["Evaluate classification rules"]
    D --> E{"Protected or uncertain?"}
    E -->|Yes| F["Manual review"]
    E -->|No| G["Compare fingerprints"]
    G --> H["Recommend destination"]
    H --> I{"Authorized?"}
    I -->|No| F
    I -->|Yes| J["Verify safe file operation"]
    J --> K["Update inventory and recovery journal"]
```

</details>

Read the [architecture documentation](docs/ARCHITECTURE.md) for additional details.

## Installation

Visit [GitHub Releases](https://github.com/Siddhantnaik909/jarvis-file-organizer/releases) to check whether the alpha assets are available.

| Distribution | Filename | Intended use |
| --- | --- | --- |
| Installer | `JARVIS_Setup_v0.1.0-alpha.exe` | Standard Windows installation |
| Portable | `JARVIS_Portable_v0.1.0-alpha.exe` | Run without installing |
| Checksums | `SHA256SUMS.txt` | Download integrity check |

If the release page does not list these assets yet, the binary release is not available there. Developers can follow the source build instructions below.

### System requirements

- Windows x64 desktop environment; Windows 10/11 compatibility is targeted, with clean-install testing pending.
- Sufficient free disk space for the application and selected workspace.
- No separate Python or .NET installation intended for self-contained builds.
- Native Android, iOS, macOS and Linux applications are not provided.

### Quick start

1. Download the installer or portable application from the Releases page, when available.
2. Verify the SHA-256 checksum against the published checksum file.
3. Run the application and select a small, non-sensitive test location first.
4. Start scanning and inspect the resulting categories.
5. Expand managed locations only after verifying behavior.

Unsigned alpha executables may trigger Windows SmartScreen. Verify the origin and integrity of any download; do not disable Windows security protections to run the app.

## Build from source

**Developer requirements:** Git, the .NET 10 SDK, Windows x64 and optionally Inno Setup 6 for installer packaging.

```powershell
git clone https://github.com/Siddhantnaik909/jarvis-file-organizer.git
cd jarvis-file-organizer
dotnet restore src/JARVIS.csproj
dotnet build src/JARVIS.csproj -c Release
dotnet run --project src/JARVIS.csproj -c Release
```

Publish a self-contained Windows executable:

```powershell
dotnet publish src/JARVIS.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

The resulting executable is placed in the `publish` directory. For installer builds, inspect the source path in `installer/JARVIS_Setup_v3.iss` before compiling with Inno Setup. Use the [build workflow](.github/workflows/build.yml) for the repository's current CI configuration.

<details>
<summary>Repository structure</summary>

```text
jarvis-file-organizer/
├── .github/workflows/   Build automation
├── assets/             Branding and visuals
├── docs/               User and architecture documentation
├── installer/          Inno Setup configuration
├── src/                Native WPF source
├── README.md
├── RELEASE_NOTES.md
├── CHANGELOG.md
├── CONTRIBUTING.md
├── SECURITY.md
└── LICENSE
```

</details>

## Documentation

| Start here | Technical and project resources |
| --- | --- |
| [Getting started](docs/GETTING_STARTED.md) | [Architecture](docs/ARCHITECTURE.md) |
| [FAQ](docs/FAQ.md) | [Build workflow](.github/workflows/build.yml) |
| [Product website](https://siddhantnaik909.github.io/jarvis-file-organizer/) | [Changelog](CHANGELOG.md) |
| [Support](SUPPORT.md) | [Alpha release notes](RELEASE_NOTES.md) |
| [Security policy](SECURITY.md) | [Contributing](CONTRIBUTING.md) |

## Privacy & security

JARVIS is designed around local-first processing. The alpha's classifier uses local rules and includes basic credential filename awareness. Filename-based flagging is not a comprehensive secret detector.

- Choose only directories that you are authorized to inspect.
- Use test files or backups before trying file-management operations.
- Do not assume that full rollback or automatic recovery exists in the native alpha.
- Do not include credentials, personal paths or private documents in bug reports.
- Report vulnerabilities according to [SECURITY.md](SECURITY.md).

## Roadmap

| Milestone | Direction |
| --- | --- |
| **v0.1.0-alpha** | Native application, discovery, initial classification and monitoring |
| v0.2.x-alpha | SQLite inventory, incremental analysis and rule editor |
| v0.3.x-alpha | Background scheduling and tray integration |
| v0.5.x-beta | Expanded duplicate management, organization approvals and recovery |
| v0.9.x-rc | Security, accessibility and compatibility validation |
| v1.0.0 | First stable release after acceptance testing |

Roadmap items are planned, not commitments or currently available capabilities.

## Feedback & license

Report reproducible issues through [GitHub Issues](https://github.com/Siddhantnaik909/jarvis-file-organizer/issues). Include the version, Windows build, reproduction steps and sanitized screenshots.

Read the [contribution guide](CONTRIBUTING.md) and [code of conduct](CODE_OF_CONDUCT.md). Licensing is governed by the repository's [LICENSE](LICENSE); this documentation update does not change it.

---

<div align="center">
  <img src="assets/branding/jarvis_logo.png" width="48" alt="JARVIS">
  <p><strong>Designed and developed by <a href="https://github.com/Siddhantnaik909">Siddhant Naik</a></strong></p>
  <p>Native Windows · Local-first · Intelligent organization</p>
</div>
