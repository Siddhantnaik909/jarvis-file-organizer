# Architecture Overview

## Native Stack
- **Language / Runtime:** C# on .NET 10.0 LTS (`win-x64`, self-contained single-file publish)
- **UI Framework:** WPF (Windows Presentation Foundation)
- **Theme:** Obsidian & Champagne (`#121212`, `#1B1B1B`, `#282828`, `#D4B483`, `#F2EEE8`, `#A8A39C`)
- **Monitoring:** `System.IO.FileSystemWatcher` (recursive Created / Changed / Deleted / Renamed)
- **File Opening:** Native `Process.Start` with `UseShellExecute = true`

## Components
| File | Responsibility |
| --- | --- |
| `src/App.xaml` | Application entry and Obsidian & Champagne ResourceDictionary |
| `src/MainWindow.xaml(.cs)` | Main workspace, dynamic drive/folder discovery, async scanner, monitoring |
| `src/FirstRunWindow.xaml(.cs)` | First-time setup wizard for selecting managed folders |
| `src/ClassifierService.cs` | Local rule-based file classification and restricted credential detection |
| `installer/JARVIS_Setup_v3.iss` | Inno Setup 6 installer script |
