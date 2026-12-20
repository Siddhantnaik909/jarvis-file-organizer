# Contributing

Thank you for your interest in **JARVIS — Intelligent File Organizer**.

## Development Setup
1. Install the **.NET 10 SDK** on Windows 10/11 (x64).
2. Build the project:
   ```powershell
   dotnet build src/JARVIS.csproj -c Release
   ```
3. Keep all changes local-first, avoid hardcoded user paths, and never commit personal files, credentials, or build outputs (`bin/`, `obj/`, `*.exe`).

## Pull Requests
- Keep changes focused and minimal.
- Test builds cleanly with `dotnet build src/JARVIS.csproj -c Release`.
