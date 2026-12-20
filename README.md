<div align="center">

<img src="assets/branding/jarvis_logo.png" alt="JARVIS Logo" width="160"/>

# JARVIS — Intelligent File Organizer

**A native, local-first Windows desktop file manager built with C# and .NET 10 WPF.**

![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011%20x64-121212?style=flat-square&labelColor=1B1B1B&color=D4B483)
![Framework](https://img.shields.io/badge/.NET-10.0%20LTS%20WPF-121212?style=flat-square&labelColor=1B1B1B&color=D4B483)
![Version](https://img.shields.io/badge/Version-0.1.0--alpha-121212?style=flat-square&labelColor=1B1B1B&color=D4B483)
![Privacy](https://img.shields.io/badge/Privacy-100%25%20Local-121212?style=flat-square&labelColor=1B1B1B&color=D4B483)

</div>

---

## Overview

**JARVIS** helps you organize Windows folders and drives cleanly without Python, Command Prompt windows, localhost servers, browsers, or cloud uploads. Designed in the **Obsidian & Champagne** palette (`#121212`, `#1B1B1B`, `#282828`, `#D4B483`), it runs as a single self-contained native Windows executable.

## Key Features

- **100% Native Windows Desktop** — Built on C# / .NET 10 WPF (`win-x64`, self-contained single file).
- **Zero Runtime Dependencies** — No Python, CMD, PowerShell, HTTP server, or WebView required.
- **Dynamic Folder & Drive Discovery** — Automatically detects `Desktop`, `Downloads`, `Documents`, `Pictures`, `Videos`, `Music`, `OneDrive`, and all ready drives with live free/total capacity.
- **Recursive File Monitoring** — Native `FileSystemWatcher` tracks Created, Changed, Deleted, and Renamed events.
- **First-Time Setup Wizard** — Lets new users choose exactly which folders to manage on launch.
- **Intelligent Local Classification** — `ClassifierService` categorizes documents, media, code, archives, installers, backups, tenders, and flags restricted credential filenames.
- **Native File Opening** — Double-click files directly to open them in their default Windows application.

## Architecture

```mermaid
flowchart TD
    UI["Native WPF Interface (Obsidian & Champagne)"] --> VM["MainWindow / FirstRunWindow"]
    VM --> CL["ClassifierService (Local Rules)"]
    VM --> FSW["FileSystemWatcher (Recursive)"]
    VM --> SCAN["Async Folder Scanner"]
    FSW --> FS["Windows Filesystem & Drives"]
    SCAN --> FS
```

> No Python runtime, localhost server, HTTP backend, or WebView is used at runtime.

## Installation

### Option A — Windows Installer (Recommended)
1. Download `JARVIS_Setup_v3.exe` from **Releases**.
2. Run the installer (creates Desktop & Start Menu shortcuts and a clean uninstaller).
3. Launch **JARVIS File Manager**.

### Option B — Portable Executable
1. Download `JARVIS.exe` from **Releases**.
2. Run it directly — no installation or separate `.NET` runtime required.

### Option C — Build From Source
Requirements: **.NET 10 SDK** on Windows x64, **Inno Setup 6** (optional, for installer).

```powershell
# Restore & build
dotnet build src/JARVIS.csproj -c Release

# Publish self-contained single-file EXE
dotnet publish src/JARVIS.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish

# Optional: compile installer with Inno Setup
iscc installer/JARVIS_Setup_v3.iss
```

## Privacy & Security

- **100% local processing** — no telemetry, no accounts, no cloud uploads.
- **No personal data bundled** — clean user-specific state on every installation.
- **Zero destructive automation** — never deletes or overwrites files without explicit action.
- See [SECURITY.md](SECURITY.md) and [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for details.

## Author

**Siddhant Naik** — [github.com/Siddhantnaik909/jarvis-file-organizer](https://github.com/Siddhantnaik909/jarvis-file-organizer)

## License

Copyright (c) 2026 Siddhant Naik. All rights reserved. See [LICENSE](LICENSE) (proprietary draft).
