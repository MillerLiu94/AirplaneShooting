---

description: "Task list for visual art improvement"

---

# Tasks: 美術優化 (Visual Art Improvement)

**Input**: Design documents from `specs/002-art-improvement/`

**Prerequisites**: plan.md, spec.md

**Tests**: Manual only — visual verification via WinForms game window.

**Organization**: Tasks grouped by visual component, ordered by priority (P1→P2→P3).

## Format: `[ID] [P?] Description`

- **[P]**: Can run in parallel (independent drawing code)
- Include exact file paths in descriptions

## Path Conventions

- **Project root**: `AirplaneShooting/`
- All rendering changes in `GameEngine.cs` `Render(Graphics g)` method
- Main menu background in `MainForm.cs` `OnMainMenuPaint`

---

## Phase 1: Player Airplane & Engine Flame

**Purpose**: Replace the rectangle player airplane with a triangular polygon + engine flame animation.

- [ ] T001 [US1] Define player airplane polygon vertices (5-point shape: nose, wingtips, wing roots) in Render()
- [ ] T002 [US1] Implement `FillPolygon` for player fuselage, color per PlayerID (P1=`#00FF88`, P2=`#00D4FF`)
- [ ] T002b [US1] Draw cockpit as lighter semi-transparent rectangle on top of fuselage center
- [ ] T003 [US1] Implement engine flame animation: flickering triangle beneath aircraft using ScrollOffset or frame counter
- [ ] T004 [US1] Implement muzzle flash: brief (2-3 frame) bright glow at nose when player fires

**Checkpoint**: Player airplane appears as triangular fighter with animated flame visual.

---

## Phase 2: Enemy Shapes & HP Bars

**Purpose**: Replace rectangle enemies with distinct geometric shapes per type. Upgrade HP bar visuals.

- [ ] T005 [P] [US2] Implement Scout diamond shape (4-point `FillPolygon`, rotated 45°) in Render()
- [ ] T006 [P] [US2] Implement Fighter hexagon shape (6-point `FillPolygon`) in Render()
- [ ] T007 [P] [US2] Implement Tank octagon shape (8-point `FillPolygon`) in Render()
- [ ] T008 [US2] Apply new enemy colors: Scout=`#FF3366`, Fighter=`#CC44FF`, Tank=`#8800AA`
- [ ] T009 [US2] Upgrade HP bar: add 1px white border, color changes by ratio (green→yellow→red)
- [ ] T010 [US2] Add entering animation glow effect (semi-transparent ring while `State == Entering`)

**Checkpoint**: Three enemy types visually distinct at a glance. HP bars have colored gradient and border.

---

## Phase 3: Bullets & Explosion Effects

**Purpose**: Upgrade bullet visuals to laser/energy bolts, explosions to multi-layer particle effects.

- [ ] T011 [P] [US3] Redesign player bullet: elongated ellipse (2x16) + outer semi-transparent glow ellipse
- [ ] T012 [P] [US3] Redesign enemy bullet: solid filled circle + outer semi-transparent glow circle
- [ ] T013 [US3] Apply bullet colors: player=`#00FFCC`, enemy=`#FF4477`
- [ ] T014 [US3] Implement multi-layer explosion: white core circle + orange mid circle + red outer glow ring
- [ ] T015 [US3] Add explosion debris: 4-6 small rectangles flying outward radially

**Checkpoint**: Bullets visually distinct per owner. Explosions show layered particle burst.

---

## Phase 4: Background & HUD

**Purpose**: Add parallax scrolling starfield, nebula effects, and upgraded HUD panel.

- [ ] T016 [US3] Add secondary star layer: smaller stars at half speed, rendered as 1x1 dots
- [ ] T017 [US3] Add nebula effect: 2-3 large semi-transparent ellipses drifting at slow speed
- [ ] T018 [US3] Redesign HUD: semi-transparent black panel background (`Color.FromArgb(140, 0, 0, 0)`)
- [ ] T019 [US3] Replace numeric lives with small triangular icon representations
- [ ] T020 [US3] Add wave progress indicator (bar or stylized text with border)
- [ ] T021 [US3] Add FPS counter in top-right corner (optional, disabled by default)

**Checkpoint**: Parallax starfield visible during gameplay. HUD has styled panel with icons.

---

## Phase 5: 60-30-10 UI 配色體系

**Purpose**: Apply 60-30-10 color scheme across HUD and menu UI for visual consistency.

- [ ] T022 [P] [Color] Update HUD panel background: `hudBg` from `(140,0,0,0)` → `(170,12,18,42)` in `GameEngine.cs Render()`
- [ ] T023 [P] [Color] Update HUD separator line from `(60,255,255,255)` → `(180,0,212,255)` in `GameEngine.cs Render()`
- [ ] T024 [P] [Color] Update score/wave text from `White` → `#00D4FF` in `GameEngine.cs Render()`
- [ ] T025 [P] [Color] Update FPS text to `(100,192,200,216)` in `GameEngine.cs Render()`
- [ ] T026 [Color] Update MainForm: background panels to `#0A0A22` in `MainForm.Designer.cs`
- [ ] T027 [Color] Style all 4 buttons: FlatStyle+Flat, dark bg `#0F1429`, cyan border `#00D4FF` in `MainForm.Designer.cs`
- [ ] T028 [Color] Style textboxes: dark bg `#08121E`, cyan text `#00D4FF` in `MainForm.Designer.cs`
- [ ] T029 [Color] Update all labels foreground colors (title=accent, labels=text, scores=green) in `MainForm.Designer.cs`
- [ ] T030 [Color] Update `OnMainMenuPaint` background gradient to match `#0A0A22` in `MainForm.cs`

**Checkpoint**: Overall UI follows consistent 60-30-10 dark sci-fi color scheme.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Player)**: No dependencies — fundamental visual element
- **Phase 2 (Enemies)**: No dependencies — independent of Phase 1
- **Phase 3 (Bullets/Explosions)**: No dependencies — independent of Phase 1/2
- **Phase 4 (Background/HUD)**: Depends on nothing — can be done last
- **Phase 5 (60-30-10 Color)**: Depends on Phase 4 (modifies HUD panel from Phase 4)

### Execution Strategy

- Phases 1-3 can run in any order (independent drawing code)
- Each phase directly modifies `GameEngine.cs Render()`
- **STOP after each phase** to visually verify the changes
- Phase 4 touches both `GameEngine.cs` (background) and `MainForm.cs` (menu bg)
- Phase 5 touches `GameEngine.cs` (HUD), `MainForm.Designer.cs` (controls), and `MainForm.cs` (menu bg)

### Parallel Opportunities

- T001-T004 (Player) can run in parallel
- T005-T010 (Enemies) can run in parallel
- T011-T015 (Bullets/Explosion) can run in parallel
- T016-T021 (Background/HUD) can run in parallel
- T022-T030 (60-30-10 Color) can run in parallel
