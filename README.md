<div align="center">

<img src="assets/branding/jarvis_logo.png" alt="JARVIS Logo" width="150"/>

# JARVIS — Intelligent File Organizer

**Organize intelligently. Work effortlessly.**

A privacy-first, native Windows desktop file manager built with C# and .NET 10 WPF.

![Version](https://img.shields.io/badge/Version-0.1.0--alpha-121212?style=flat-square&labelColor=1B1B1B&color=D4B483)
![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011%20x64-121212?style=flat-square&labelColor=1B1B1B&color=D4B483)
![Framework](https://img.shields.io/badge/.NET-10.0%20LTS%20WPF-121212?style=flat-square&labelColor=1B1B1B&color=D4B483)
![Privacy](https://img.shields.io/badge/Privacy-100%25%20Local-121212?style=flat-square&labelColor=1B1B1B&color=D4B483)
[![Build](https://github.com/Siddhantnaik909/jarvis-file-organizer/actions/workflows/build.yml/badge.svg)](https://github.com/Siddhantnaik909/jarvis-file-organizer/actions/workflows/build.yml)

[Download](https://github.com/Siddhantnaik909/jarvis-file-organizer/releases) · [Website](https://siddhantnaik909.github.io/jarvis-file-organizer/) · [Features](#features) · [Architecture](#architecture) · [Install](#installation) · [Roadmap](#roadmap) · [Security](SECURITY.md)

</div>

---

## Overview

**JARVIS** is a native Windows desktop application designed to keep your folders, drives, and downloads organized without relying on Python runtimes, Command Prompt windows, localhost servers, browsers, or cloud uploads.

Styled in the **Obsidian & Champagne** design system (`#121212`, `#1B1B1B`, `#282828`, `#D4B483`), it ships as a single self-contained Windows x64 executable.

## From Clutter to Clarity

| Before *(Cluttered Workspace)* | After *(Suggested Structure)* |
| --- | --- |
| `Document_final2.pdf` | `Documents/` |
| `IMG_0023.jpg` | `Media & Design/` |
| `Project_Source.zip` | `Archives/` |
| `RFP_Tender_Draft.xlsx` | `Tenders & PreSales/` |
| `Setup_Tool.exe` | `Software & Installers/` |

*Illustrative example using synthetic filenames.*

## Features

| Feature | Status |
| --- | --- |
| Native C# / .NET 10 WPF desktop interface | Implemented (`v0.1.0-alpha`) |
| Self-contained single-file EXE (no Python, CMD, HTTP, or WebView) | Implemented (`v0.1.0-alpha`) |
| Obsidian & Champagne theme & custom branding | Implemented (`v0.1.0-alpha`) |
| Dynamic Windows known-folder & drive discovery | Implemented (`v0.1.0-alpha`) |
| Recursive `FileSystemWatcher` monitoring (Created, Changed, Deleted, Renamed) | Implemented (`v0.1.0-alpha`) |
| First-time setup wizard (`FirstRunWindow`) | Implemented (`v0.1.0-alpha`) |
| Local file classification (`ClassifierService`) | Implemented (`v0.1.0-alpha`) |
| Adaptive responsive layout breakpoints (`< 800`, `800–1199`, `>= 1200` DIU) | Implemented (`v0.1.0-alpha`) |
| SQLite persistent inventory & incremental analysis | Planned (`v0.2.0-alpha`) |
| System tray integration & background scheduling | Planned (`v0.3.0-alpha`) |

## Architecture

```mermaid
flowchart TD
    UI["Native WPF Interface (Obsidian & Champagne)"] --> MW["MainWindow / FirstRunWindow"]
    MW --> CL["ClassifierService (Local Rules)"]
    MW --> FSW["FileSystemWatcher (Recursive)"]
    MW --> SCAN["Async Folder Scanner"]
    FSW --> FS["Windows Filesystem & Drives"]
    SCAN --> FS
```

### How It Works

```mermaid
flowchart LR
    A["Select Locations"] --> B["Discover Files"] --> C["Classify Locally"] --> D["Monitor Changes"]
```

> No Python runtime, localhost server, HTTP backend, or WebView is used at runtime.

## Installation

### Option 1 — Windows Installer (Recommended)
1. Download **`JARVIS_Setup_v0.1.0-alpha.exe`** (`42.99 MB`) from [GitHub Releases](https://github.com/Siddhantnaik909/jarvis-file-organizer/releases).
2. Run the installer (creates Desktop & Start Menu shortcuts and a clean uninstaller).
3. Launch **JARVIS File Manager**.

### Option 2 — Portable Executable
1. Download **`JARVIS_Portable_v0.1.0-alpha.exe`** (`133.61 MB`) from [GitHub Releases](https://github.com/Siddhantnaik909/jarvis-file-organizer/releases).
2. Run it directly — no installation or separate `.NET` runtime required.

### Option 3 — Build From Source
Requirements: **.NET 10 SDK** on Windows 10/11 (x64). Optional: **Inno Setup 6** for compiling the installer.

```powershell
git clone https://github.com/Siddhantnaik909/jarvis-file-organizer.git
cd jarvis-file-organizer

# Build
dotnet build src/JARVIS.csproj -c Release

# Publish self-contained win-x64 EXE
dotnet publish src/JARVIS.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish

# Optional: compile installer
iscc installer/JARVIS_Setup_v3.iss
```

## Documentation

- [Getting Started](docs/GETTING_STARTED.md)
- [FAQ](docs/FAQ.md)
- [Architecture Overview](docs/ARCHITECTURE.md)
- [Product Website](https://siddhantnaik909.github.io/jarvis-file-organizer/)
- [Changelog](CHANGELOG.md)
- [Release Notes (`v0.1.0-alpha`)](RELEASE_NOTES.md)
- [Support](SUPPORT.md)
- [Contributing](CONTRIBUTING.md)
- [Code of Conduct](CODE_OF_CONDUCT.md)
- [Security Policy](SECURITY.md)

## Privacy & Security

- **100% local processing** — no telemetry, no accounts, no cloud uploads.
- **Restricted credential awareness** — filenames matching `.env`, `recovery-codes`, `password`, or `secret` are flagged automatically.
- **Zero destructive automation** — never deletes or overwrites files without explicit action.
- **Unsigned alpha notice:** Windows SmartScreen warnings may appear until code signing is added.

## Roadmap

- **`v0.1.0-alpha`** — Initial public preview (native WPF, discovery, monitoring, branding, installer)
- **`v0.2.0-alpha`** — SQLite persistence, incremental analysis, and rule editor
- **`v0.3.0-alpha`** — System tray integration and scheduled background automation
- **`v0.5.0-beta`** — Expanded duplicate management and recovery center
- **`v0.9.0-rc`** — Security hardening and compatibility testing
- **`v1.0.0`** — First stable production release

## Author & License

Designed and developed by **Siddhant Naik** · [GitHub](https://github.com/Siddhantnaik909/jarvis-file-organizer)

Copyright (c) 2026 Siddhant Naik. All rights reserved. See [LICENSE](LICENSE) (proprietary draft).
