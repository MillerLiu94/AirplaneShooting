<!--
  Sync Impact Report
  ==================
  Version change: template (v0.0.0-placeholder) → 1.0.0
  Modified principles:
    - [PRINCIPLE_1_NAME] → I. 核心技術與框架 (Core Tech Stack)
    - [PRINCIPLE_2_NAME] → II. 繪圖與遊戲迴圈 (Rendering & Game Loop)
    - [PRINCIPLE_3_NAME] → III. 網路通訊架構 (Networking Architecture)
    - [PRINCIPLE_4_NAME] → IV. 遊戲狀態同步 (State Synchronization)
    - [PRINCIPLE_5_NAME] → V. AI 開發行為準則 (AI Development Conduct)
  Added sections: (none — all placeholders replaced with concrete content)
  Removed sections: (none)
  Templates requiring updates:
    - .specify/templates/plan-template.md ✅ (Constitution Check section is generic, no changes needed)
    - .specify/templates/spec-template.md ✅ (no constitution references)
    - .specify/templates/tasks-template.md ✅ (no constitution references)
    - .specify/templates/checklist-template.md ✅ (no constitution references)
    - .specify/templates/constitution-template.md ✅ (source template unchanged, active document updated)
  Follow-up TODOs: None
-->

# AirplaneShooting Constitution

## Core Principles

### I. 核心技術與框架 (Core Tech Stack)

- **Language & Platform**: MUST use C# with Windows Forms (.NET Framework).
- **UI Restriction**: The entire game MUST use a single `Form` instance; all scene
  transitions (main menu, settings, gameplay) MUST be controlled by showing/hiding
  `Panel` controls via `Visible`.

### II. 繪圖與遊戲迴圈 (Rendering & Game Loop)

- **No Control Movement**: Dynamic entities (player, enemies, bullets, background
  scrolling) MUST NOT use `PictureBox`, `Label`, or any WinForms Control for
  coordinate movement.
- **GDI+ Only**: All game rendering MUST use `e.Graphics` methods (e.g.,
  `DrawImage`, `FillRectangle`) inside a single `Panel`'s `Paint` event.
- **Double Buffering**: The rendering Panel MUST have `DoubleBuffered = true` to
  prevent flickering.
- **Game Loop**: A single `System.Windows.Forms.Timer` MUST drive the core
  `Update()` and screen invalidation (`Invalidate()`) cycles at approximately
  60 FPS.

### III. 網路通訊架構 (Networking Architecture)

- **UDP Only**: Networking MUST use UDP protocol via the `UdpClient` class for
  LAN connections.
- **Async Mandatory**: All network receive operations MUST be asynchronous
  (`ReceiveAsync` or `Task.Run`). Blocking calls on the UI thread are strictly
  forbidden.
- **Cross-Thread Safety**: Background UDP packet handlers that update UI or
  game state MUST use `Invoke` or `BeginInvoke` to marshal back to the UI thread.

### IV. 遊戲狀態同步 (State Synchronization)

- **Host-Client Architecture**: The game uses a Host-Client authoritative model.
- **Host Authority**: The Host owns all world authority and computes all physics,
  collisions, enemy spawning, bullet hit detection, and damage logic.
- **Client Restrictions**: The Client is "stateless". It MUST NOT compute enemy
  movement or collisions. The Client's sole responsibilities are:
  1. Send local player keyboard input or plane coordinates to the Host.
  2. Receive the complete `GameState` from the Host and render it accordingly.

### V. AI 開發行為準則 (AI Development Conduct)

- **Single Task Focus**: Implement only one specified task at a time. Do not
  expand functionality beyond what is requested.
- **Modular Code**: Keep logic modular. Extract networking logic into
  `NetworkManager` and game logic into `GameEngine`; do not put everything in
  `MainForm.cs`.

## Additional Technical Constraints

- All code MUST target the .NET Framework runtime available on the project
  environment.
- Source control (Git) MUST be used with meaningful commit messages.
- The project directory structure MUST follow the conventions established at
  initialization; new files should align with existing patterns.

## Development Workflow & Compliance

- Each implementation phase MUST verify compliance with all Core Principles
  before proceeding to the next phase.
- Complexity MUST be justified; prefer simple, readable solutions over
  over-engineered designs.
- Any deviation from these principles MUST be documented with rationale before
  implementation begins.

## Governance

This Constitution supersedes all ad-hoc development practices. Amendments
require documentation of the change, approval rationale, and a migration plan
if backward-incompatible. The Constitution MUST be reviewed and updated as the
project evolves.

**Version**: 1.0.0 | **Ratified**: 2026-06-07 | **Last Amended**: 2026-06-07
