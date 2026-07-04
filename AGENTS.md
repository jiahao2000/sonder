# Sonder — AGENTS.md

## Project

Godot 4.7 GDScript 2D narrative puzzle game (vertical slice). GL Compatibility renderer.

## Project status

- **M1 vertical slice is functionally complete and playable end-to-end**: two scenes, three strangers, fragment capture, constellation solving, star-map cross-scene connection, and save/load all work. The slice is in polish/maintenance, not mid-build.
- **No git tags set**: the plan called for `m1-logic-green` and `m1-complete`, but neither exists — do not expect them.
- **3D C# migration is underway (Tasks 1–4 done, Task 5 next)**: the migration plan lives at `docs/superpowers/plans/2026-06-30-sonder-3d-csharp-migration.md`. Environment is already upgraded (Godot 4.7 .NET/mono + .NET SDK installed). The `codex/3d-csharp-migration` worktree has `Sonder.csproj` + `Sonder.slnx`, C# ports under `src/Sonder/Core/` (`GraphMatch`, `GameProgress`) and `src/Sonder/Content/` (`FragmentData`/`StrangerData`/`ConnectionData`/`ContentLibrary`) with 7 passing xUnit tests in `test/csharp/Sonder.Tests/`. `scenes3d/` and the rest of `src/` (third-person, interaction, world, UI) are still empty.
- Authoritative scope docs live under `docs/superpowers/plans/` and `docs/superpowers/specs/` — read these before changing scope.

## Active branch

`feat/m1-vertical-slice` — the 2D slice lives here. The 3D migration happens in a parallel worktree at `.worktrees/3d-csharp-migration/` (branch `codex/3d-csharp-migration`), which holds the C# project scaffold and the core + content ports (`Sonder.csproj` + `Sonder.slnx`, `src/Sonder/Core/`, `src/Sonder/Content/`); do 3D/C# work there.

## Entrypoint & architecture

- `res://scenes/main.tscn` → `main.gd` is the composition root. All game scenes are **built in code** (no per-scene .tscn).
- Single autoload: `GameState` (`res://core/game_state.gd`) — progress, save/load to `user://sonder_save.json`.
- Scenes defined in `main.gd:SCENE_DEFS` dict. Input actions registered programmatically in `_ensure_input()` (WASD/arrows + Enter).
- Modal gating: player movement blocked when any system overlay is visible.

## Directory layout

| Directory | Contents |
|---|---|
| `core/` | `GameState` autoload, `GraphMatch` static utility |
| `data/` | `ContentLibrary` (RefCounted), typed Resources (`FragmentData`, `StrangerData`, `ConnectionData`), JSON content files |
| `player/` | `CharacterBody2D` with Area2D proximity sensing |
| `systems/` | `FragmentField`, `ArrangementBoard`, `Narrator`, `StarMap`, `SceneController`, `EdgeLines` — all `Control` overlays |
| `scenes/` | Only `main.tscn` + `main.gd` |
| `test/unit/` | 11 GUT test files |
| `addons/gut/` | GUT v9.7.0 test framework |
| `docs/` | Design specs under `docs/superpowers/` |

## Content data

- `data/content/strangers.json` — stranger/fragment definitions
- `data/content/connections.json` — cross-scene connection definitions
- JSON loaded at runtime by `ContentLibrary` in `main.gd:_ready()`.
- Edge validation via `GraphMatch.edges_match()` — undirected edge-set comparison.

## Running tests

```bash
godot --headless -d -s addons/gut/gut_cmdln.gd -gdir=res://test/unit -gexit
```

- All tests are GUT `extends GutTest`. No other test framework.
- No CI, no linter, no typechecker, no formatter configured.

## Key conventions

- All identifiers in **snake_case** (GDScript convention throughout).
- Signals use `snake_case` names. `class_name` exported types are PascalCase.
- Player speed export: `180.0`.
- Narrator typewriter speed: 28 CPS (hardcoded in `narrator.gd`).
- Save path: `user://sonder_save.json`.
- Tests live in `test/unit/` — one file per system, plus `test_main_flow.gd` for integration.

## 3D C# migration (in progress)

Full plan: `docs/superpowers/plans/2026-06-30-sonder-3d-csharp-migration.md`. The 2D slice stays as working reference until 3D reaches parity; do not delete 2D files until the migration gates (plan §"Migration Gates") are met. `data/content/` JSON is shared production content, not legacy.

**Environment (already upgraded — Task 1 complete):**
- Engine is Godot 4.7 **.NET (mono)**: `godot --version` prints `4.7.stable.mono.official...`.
- .NET SDK installed: `dotnet --version` prints `10.0.301`; the .NET 10 runtime is the only one present locally, so C# projects target `net10.0`.
- The editor app bundle is `/Applications/Godot_mono.app` (the plan's Task 1 assumes `Godot.app`, but the mono build installs as `Godot_mono.app`); `/opt/homebrew/bin/godot` symlinks to its binary. Launch the editor with `open /Applications/Godot_mono.app --args -e --path <project-dir>` — `open -a Godot` fails because the app isn't registered by that name.
- If either is missing on a fresh machine, see plan Task 1 for install steps.

**Planned structure & conventions (C# differs from GDScript):**
- C# project: `Sonder.csproj` / `Sonder.slnx` at root — `Godot.NET.Sdk/4.7.0`, `net10.0`.
- C# sources under `src/Sonder/` with namespaces `Sonder.Core`, `Sonder.Content`, `Sonder.ThirdPerson`, `Sonder.Interaction`, `Sonder.World`, `Sonder.UI`. C# uses **PascalCase** (unlike GDScript `snake_case`).
- 3D entry: `scenes3d/main_3d.tscn` → `Main3D.cs`. Becomes the default `run/main_scene` only after parity (plan Task 10) — not before.
- C# tests: `test/csharp/Sonder.Tests/` with **xUnit** (run via `dotnet test`), separate from the GUT suite.
- Second autoload `GameState3D` (C#) alongside the existing `GameState` (GDScript); 3D save path is `user://sonder_save_3d.json` (separate from the 2D `user://sonder_save.json`).
- Language strategy: C# leads new systems; GDScript only for legacy 2D, glue, editor tooling, or quick prototypes.

**Tests once C# exists:**
```bash
dotnet test test/csharp/Sonder.Tests/Sonder.Tests.csproj
godot --headless -d -s addons/gut/gut_cmdln.gd -gdir=res://test/unit -gexit
```
