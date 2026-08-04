# Awear Objects Automation

Successor to the legacy `awear-objects` tool (`WinAweAR`, `CreateAwObj`, `ConsoleApp`) that
generates Awear Object types, guided-workflow SQL, and IIoT simulation flows, then mutates the
`Awear-Webview2` Unity project checkout.

The full inventory of what the legacy tool does today — including every known bug and disposition
decision (reimplement / wrap as-is / retire) — lives in `awear-objects/doc/legacy-inventory.md`
and is the source of truth this rework is built against. This repo does not import that document;
consult it in the `awear-objects` checkout when working on a given capability.

## Scope of this rework

This is a from-scratch reimplementation, not a port. The legacy WPF app is being replaced with:

- **Core generation logic**, reimplemented one capability at a time from the inventory above.
- **Real automation** for the steps the legacy tool only ever faked (fire-and-forget Unity
  `-batchmode` subprocesses with swallowed output, copy/paste Ansible one-liners) — this pass
  should capture output, surface failures, and verify preconditions (e.g. prefab existence) where
  the legacy tool didn't.
- **A basic WPF app** for manual use/testing while capabilities are being built — one tab per
  capability, growing alongside the underlying logic. Not a goal in itself; it exists so a person
  can exercise each feature by hand as it lands, without waiting for a full pipeline.

## Projects

| Project | Purpose |
|---|---|
| `src/Awear.Generation` | Roslyn-based type/ref/test file synthesis, config + type discovery, SQL/JSON emission — the `CreateAwObj` equivalent |
| `src/Awear.Automation` | Actually running Unity batch-mode and Ansible steps, with captured output and verified preconditions, instead of fire-and-forget |
| `src/Awear.Cli` | Real CLI entry point wiring generation + automation together — the `ConsoleApp` equivalent |
| `src/Awear.Gui` | Basic WPF app for manual use — the `WinAweAR` equivalent, built incrementally alongside the core logic |
| `tests/Awear.Generation.Tests` | MSTest tests for `Awear.Generation` |
| `tests/Awear.Automation.Tests` | MSTest tests for `Awear.Automation` |

## Setup

**Prerequisites:** .NET 8 SDK, and Windows (the WPF app doesn't run cross-platform).

1. Clone the repo and restore/build:
   ```
   dotnet build
   ```
2. Create your own local config override — this repo never commits real developer paths, so
   each checkout needs this file (it's gitignored):
   - `src/Awear.Cli/appsettings.Local.json`
   - `src/Awear.Gui/appsettings.Local.json`

   Both take the same shape:
   ```json
   {
     "UnityProjectPath": "C:/path/to/your/Awear-Webview2/checkout",
     "UnityExePath": "C:/Program Files/Unity/Hub/Editor/<version>/Editor/Unity.exe"
   }
   ```
   (`appsettings.json` next to each is the checked-in placeholder — don't edit it; override values
   in your own `appsettings.Local.json`, or via `AWEAR_UnityProjectPath` /
   `AWEAR_UnityExePath` environment variables, which take precedence over both files.)
3. Build again so the local override gets copied to the output folder alongside the exe:
   ```
   dotnet build
   ```
4. **Run the GUI** by launching the exe directly from its output folder — not via `dotnet run`,
   which runs with the repo root as its working directory and won't find the config files sitting
   next to the exe:
   ```
   src/Awear.Gui/bin/Debug/net8.0-windows/Awear.Gui.exe
   ```
   (double-clicking it in Explorer works the same way, since Windows uses the exe's own folder as
   the working directory).
5. **Run the CLI** the same way:
   ```
   src/Awear.Cli/bin/Debug/net8.0/Awear.Cli.exe
   ```

## Workflow

Each capability from the legacy inventory is tackled one at a time, on its own branch, pushed via
GitHub Desktop once the change is in a reviewable state.
