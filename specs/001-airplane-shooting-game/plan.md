# Implementation Plan: Airplane Shooting Game

**Branch**: `001-airplane-shooting-game` | **Date**: 2026-06-07 | **Spec**: specs/001-airplane-shooting-game/spec.md

**Input**: Feature specification from `specs/001-airplane-shooting-game/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

Build a top-down airplane shooting game (C# WinForms) with single-player score-chase mode and two-player LAN co-op via Host-Client UDP architecture. Features 3 enemy types, wave-spawning with dynamic difficulty, WASD + Space controls, 3-life system, and GDI+ rendering.

## Technical Context

**Language/Version**: C# with .NET Framework 4.x (Windows Forms)

**Primary Dependencies**: System.Windows.Forms, System.Drawing (GDI+), System.Net.Sockets (UdpClient)

**Storage**: Local file (plain text for high score persistence)

**Testing**: Manual testing — WinForms game with visual-only output; no automated test framework

**Target Platform**: Windows desktop (x86/x64)

**Project Type**: Desktop game application (WinForms)

**Performance Goals**: 60 FPS target via Timer; stable under 7 simultaneous enemies + bullets

**Constraints**:
- Single Form only; scene transitions via Panel Visible toggle
- GDI+ rendering only (e.Graphics) — no PictureBox/Label movement
- DoubleBuffered Panel required
- UDP only for networking; async receive mandatory
- Host authoritative; Client stateless (render-only)

**Scale/Scope**: 2-player LAN co-op; single screen 1024x768

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Gate | Source | Compliance |
|------|--------|------------|
| C# + WinForms (.NET Framework) | Constitution I | ✅ Spec-conformant |
| Single Form + Panel switching | Constitution I | ✅ Spec-conformant |
| GDI+ rendering (e.Graphics) | Constitution II | ✅ Spec-conformant |
| No WinForms Control movement | Constitution II | ✅ Spec-conformant |
| DoubleBuffered = true | Constitution II | ✅ Spec-conformant |
| Single Timer game loop ~60 FPS | Constitution II | ✅ Spec-conformant |
| UDP only via UdpClient | Constitution III | ✅ Spec-conformant |
| Async networking (no blocking) | Constitution III | ✅ Spec-conformant |
| Cross-thread Invoke pattern | Constitution III | ✅ Spec-conformant |
| Host-Client authoritative | Constitution IV | ✅ Spec-conformant |
| Client stateless (render-only) | Constitution IV | ✅ Spec-conformant |
| Modular: NetworkManager + GameEngine | Constitution V | ✅ Planned |

**All gates pass.** No violations requiring complexity justification.

## Project Structure

### Documentation (this feature)

```text
specs/001-airplane-shooting-game/
├── plan.md              # This file
├── spec.md              # Feature specification
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/           # Phase 1 output (UDP protocol contracts)
├── checklists/
│   └── requirements.md  # Spec quality checklist
└── tasks.md             # Phase 2 output (/speckit.tasks command)
```

### Source Code (repository root)

```text
AirplaneShooting/
├── MainForm.cs              # Single Form with Panel switching logic
├── GameEngine.cs            # Core game loop, spawning, collision, scoring
├── NetworkManager.cs        # UDP send/receive, game state serialization
├── Entities/
│   ├── Player.cs            # Player data (position, lives, score, ID)
│   ├── Enemy.cs             # Enemy data (type, HP, position, state)
│   ├── Bullet.cs            # Bullet data (position, direction, owner)
│   └── GameState.cs         # World state snapshot (for network sync)
├── Properties/
│   └── Settings.cs          # High score persistence, config
└── Program.cs               # Application entry point
```

**Structure Decision**: Single-project WinForms app with separated concerns. Logic split into GameEngine (gameplay), NetworkManager (networking), and Entity models (data). No test project — manual testing via visual verification.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

No violations. Complexity Tracking section not applicable.

## Phase 0: Research

### Unknowns Identified

| Unknown | Context | Resolution |
|---------|---------|------------|
| Target .NET Framework version | Constitution requires .NET Framework | Check system registry |
| UDP message format | Need to define wire protocol | Design in contracts |
| GameState serialization | Efficient binary format for network sync | BinaryWriter/BinaryReader |
| High score file format | Simple local persistence | Plain text file |

### Resolved Decisions

- **.NET Framework**: 4.7.2 (confirmed via project file)
- **Serialization**: Manual byte-level packing via BinaryWriter/BinaryReader over MemoryStream — deterministic, no extra dependencies
- **UDP Protocol**: Header-byte approach — message type (1 byte) + packed payload fields
- **High Score**: Plain text file (single integer value)

## Phase 1: Design & Contracts

### Data Model

See `data-model.md` for full entity definitions, fields, and relationships.

### UDP Protocol Contracts

See `contracts/udp-protocol.md` for message format definitions.

### Quickstart Validation

See `quickstart.md` for runnable validation scenarios.
