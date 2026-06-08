---

description: "Task list for Airplane Shooting Game implementation"

---

# Tasks: Airplane Shooting Game

**Input**: Design documents from `specs/001-airplane-shooting-game/`

**Prerequisites**: plan.md, spec.md, data-model.md, contracts/udp-protocol.md

**Tests**: Manual only — WinForms game with visual output.

**Organization**: Tasks are grouped by user story (P1 → P2 → P3) with a shared foundational phase.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (US1, US2, US3)
- Include exact file paths in descriptions

## Path Conventions

- **Project root**: `AirplaneShooting/`
- WinForms app with single Form + Panel switching

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the WinForms project, main Form, Panel scaffolding, and basic structure.

- [ ] T001 Create WinForms project `AirplaneShooting` targeting .NET Framework 4.7.2
- [ ] T002 [P] Design MainForm with 3 Panels (panelMainMenu, panelRoomSetting, panelGame) stacked with Visible=false
- [ ] T003 [P] Enable DoubleBuffered on the game Panel (panelGame) in MainForm constructor
- [ ] T004 Set up Entity directory structure: `AirplaneShooting/Entities/`

**Checkpoint**: Project builds and runs. MainForm shows empty Panels.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core classes that ALL user stories depend on — entities, GameEngine skeleton, GameState.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete.

- [ ] T005 [P] [Foundation] Create `Player.cs` in `AirplaneShooting/Entities/` with fields: PlayerID, X, Y, Lives, Score, IsAlive
- [ ] T006 [P] [Foundation] Create `Enemy.cs` in `AirplaneShooting/Entities/` with fields: EnemyID, Type enum, HP, MaxHP, X, Y, Speed, State enum (Entering/Fighting/Exploding/Dead), EnterTimer, ExplodeTimer
- [ ] T007 [P] [Foundation] Create `Bullet.cs` in `AirplaneShooting/Entities/` with fields: BulletID, Owner enum (Player/Enemy), OwnerID, X, Y, Speed, Direction
- [ ] T008 [P] [Foundation] Create `GameState.cs` in `AirplaneShooting/Entities/` with: Players list, Enemies list, Bullets list, WaveCount, WaveTimer, WaveInterval, SpawnsPerWave, IsGameOver, HostScore, ClientScore
- [ ] T009 [Foundation] Create `GameEngine.cs` with skeleton fields (Timer reference, panels reference) and empty Update() method

**Checkpoint**: Entity classes compile. GameEngine skeleton exists.

---

## Phase 3: User Story 1 - 單人模式遊玩 (Priority: P1) 🎯 MVP

**Goal**: Complete single-player game: Main Menu → Game Panel → WASD + Space → enemy waves → scoring → 3 lives → Game Over.

**Independent Test**: Click "Single Player", move/shoot with keyboard, enemies spawn and can be destroyed, score increases, dying 3 times shows Game Over.

### Implementation for User Story 1 (P1)

- [ ] T010 [P] [US1] Implement MainForm panel switching logic: panelMainMenu Visible = true, others = false at startup; button singlePlayer click → switch to panelGame
- [ ] T011 [P] [US1] Implement main menu scrolling background (Timer-driven Y offset on panelMainMenu Paint event)
- [ ] T012 [P] [US1] Implement high score display on main menu (load from file, show on panelMainMenu)
- [ ] T013 [P] [US1] Implement player airplane rendering (DrawRectangle/filled shape) in panelGame Paint event
- [ ] T014 [P] [US1] Implement keyboard input handling (KeyDown/KeyUp) for WASD movement in MainForm
- [ ] T015 [P] [US1] Implement player shooting (Space key, 300ms cooldown timer) — spawns Bullet in GameEngine
- [ ] T016 [P] [US1] Implement bullet rendering and upward movement in GameEngine Update()
- [ ] T017 [US1] Implement wave spawning system: timer-based spawn of N enemies with slide-in animation (Entering → Fighting)
- [ ] T018 [US1] Implement enemy movement downward with dynamic speed scaling
- [ ] T019 [US1] Implement enemy HP system + bullet collision detection (bullet hits enemy → reduce HP → Exploding animation → Dead → add score)
- [ ] T020 [US1] Implement player-enemy collision (enemy touches player → lose 1 life, enemy removed)
- [ ] T021 [US1] Implement player bullet-enemy bullet collision (enemy bullets hit player → lose 1 life)
- [ ] T022 [US1] Implement enemy shooting behavior (3000+ score, random enemy fires toward player)
- [ ] T023 [US1] Implement 3-life system with Game Over state (IsGameOver = true, stop spawning, show Game Over text)
- [ ] T024 [US1] Implement explosion animation (short timer-based rectangle scaling effect on Exploding enemies)
- [ ] T025 [US1] Implement dynamic difficulty: wave interval shortening, enemy speed increase, spawn count formula
- [ ] T026 [US1] Implement enemy type mixing ratio based on score
- [ ] T027 [US1] Implement high score save/load (plain text file read/write on Game Over and startup)
- [ ] T028 [US1] Wire GameEngine.Update() to a single System.Windows.Forms.Timer (interval ~16ms) → calls panelGame.Invalidate()
- [ ] T029 [US1] Implement panelGame Paint event to call GameEngine rendering methods (e.Graphics)

**Checkpoint**: Single-player game fully playable — Main Menu → Game → scoring → lives → Game Over → high score persists.

---

## Phase 4: User Story 2 - 雙人連線房間設定 (Priority: P2)

**Goal**: Room Setting Panel with Host/Client role selection, IP display/input, UDP handshake.

**Independent Test**: Select Host → IP shown; select Client → IP input field. On two LAN PCs, Host starts listener, Client connects → both jump to game.

- [ ] T030 [US2] Implement Host/Client RadioButton toggle UI on panelRoomSetting (show/hide IP/Port fields)
- [ ] T031 [US2] Implement Host mode UI: display local IP (Dns.GetHostEntry), Port NumericUpDown or TextBox
- [ ] T032 [US2] Implement Client mode UI: Host IP address TextBox, Port TextBox
- [ ] T033 [P] [US2] Create `NetworkManager.cs` with UdpClient initialization and Start/Stop methods
- [ ] T034 [US2] Implement Host game state serialization: GameState → byte[] (BinaryWriter per contract/udp-protocol.md)
- [ ] T035 [US2] Implement Client game state deserialization: byte[] → GameState (BinaryReader per contract/udp-protocol.md)
- [ ] T036 [US2] Implement Client input serialization: key states → byte[] (INPUT message 0x04)
- [ ] T037 [US2] Implement Host input deserialization: byte[] → key flags
- [ ] T038 [US2] Implement two-phase UDP handshake: Host listens → Client sends JOIN_REQ (0x01) → Host replies JOIN_ACCEPT (0x02)
- [ ] T039 [US2] Implement Host async receive loop (ReceiveAsync) with cross-thread Invoke for UI/game state updates
- [ ] T040 [US2] Implement Client async receive loop (ReceiveAsync) with cross-thread Invoke
- [ ] T041 [US2] Wire Submit button: on Host → start listening, switch to panelGame; on Client → send JOIN_REQ, on JOIN_ACCEPT → switch to panelGame

**Checkpoint**: Two PCs can connect via LAN. Both transition to game Panel after handshake.

---

## Phase 5: User Story 3 - 雙人合作遊玩 (Priority: P3)

**Goal**: Two-player co-op: Host runs GameEngine authoritatively, Client sends input and renders received GameState.

**Independent Test**: Host + Client connected. Both see same enemies. Either player can shoot/destroy enemies. Score syncs. Life syncs. Both show Game Over.

- [ ] T042 [US3] Modify GameEngine to support 2 players (PlayerID=0 for Host, PlayerID=1 for Client)
- [ ] T043 [US3] Implement Host authoritative loop: each timer tick → run Update() → serialize GameState → UDP broadcast to Client
- [ ] T044 [US3] Implement Client render loop: receive GameState → update local entities → Invalidate() panelGame (render only, no game logic)
- [ ] T045 [US3] Implement Client input send: each timer tick → pack key flags → send INPUT message to Host
- [ ] T046 [US3] Implement Host receiving Client input: unpack INPUT → update Player[1] movement/shooting in GameEngine
- [ ] T047 [US3] Handle network disconnection: timeout detection (2s), show "Connection Lost" on affected side
- [ ] T048 [US3] Sync Game Over state across network: Host detects game over → include in GAME_STATE → Client renders it

**Checkpoint**: Two-player co-op works over LAN. Both screens stay in sync. Host authoritative.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Edge case handling, stability, performance tuning.

- [ ] T049 [P] Handle invalid IP/Port input in Room Setting (show error message, don't crash)
- [ ] T050 [P] Handle connection timeout when no Host is listening (Client shows "Connection failed" message)
- [ ] T051 Handle MAX_SCORE edge case (10000+): ensure all difficulty caps function correctly
- [ ] T052 Verify stable 50-60 FPS under peak enemy load (7 enemies + bullets)
- [ ] T053 Run quickstart.md validation scenarios to verify all 9 scenarios pass

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies — can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion — BLOCKS all user stories
- **US1 - Single Player (Phase 3)**: Depends on Foundational — no other story dependencies
- **US2 - Room Setup (Phase 4)**: Depends on Foundational — independent of US1
- **US3 - Co-op (Phase 5)**: Depends on Foundational + US1 + US2
- **Polish (Phase 6)**: Depends on all desired stories complete

### Within Each User Story

- Models before services — entity classes before GameEngine, NetworkManager
- Core implementation before integration — spawning/collision before rendering polish
- Story complete before moving to next priority

### Parallel Opportunities

- All [P] tasks in Phase 1 can run in parallel
- T005-T008 (entity classes) can run in parallel
- T010-T016 and T033 (NetworkManager) can run in parallel across US1 and US2
- T030-T032 (Room UI) independent of game engine work

---

## Implementation Strategy

### MVP First (US1 Only)

1. Complete Phase 1: Setup → WinForms project + Panels
2. Complete Phase 2: Foundational → Entities + GameEngine skeleton
3. Complete Phase 3: User Story 1 → Full single-player game
4. **STOP and VALIDATE**: Test single-player gameplay end-to-end

### Incremental Delivery

1. Setup + Foundational → Foundation ready
2. Add US1 (Single Player) → Test independently → MVP done!
3. Add US2 (Room Setup) → Test independently → Multiplayer connection works
4. Add US3 (Co-op) → Test independently → Full game complete
5. Polish → Final stability
