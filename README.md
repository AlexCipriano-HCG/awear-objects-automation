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

- **Core generation logic** — no GUI. A GUI is an explicit later phase, not part of this pass.
- **Real automation** for the steps the legacy tool only ever faked (fire-and-forget Unity
  `-batchmode` subprocesses with swallowed output, copy/paste Ansible one-liners) — this pass
  should capture output, surface failures, and verify preconditions (e.g. prefab existence) where
  the legacy tool didn't.

## Projects

| Project | Purpose |
|---|---|
| `src/Awear.Generation` | Roslyn-based type/ref/test file synthesis, config + type discovery, SQL/JSON emission — the `CreateAwObj` equivalent |
| `src/Awear.Automation` | Actually running Unity batch-mode and Ansible steps, with captured output and verified preconditions, instead of fire-and-forget |
| `src/Awear.Cli` | Real CLI entry point wiring generation + automation together — the `ConsoleApp` equivalent |
| `tests/Awear.Generation.Tests` | MSTest tests for `Awear.Generation` |
| `tests/Awear.Automation.Tests` | MSTest tests for `Awear.Automation` |

## Workflow

Each capability from the legacy inventory is tackled one at a time, on its own branch, pushed via
GitHub Desktop once the change is in a reviewable state.
