# Tasks: 單人模式視窗縮窄

**Input**: Design documents from `specs/003-single-player-narrow-window/`

**Prerequisites**: plan.md (required), spec.md (required for user stories)

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2)
- Include exact file paths in descriptions

---

## Phase 1: Foundational — 提取寬度常數

**Purpose**: 在 GameEngine 中新增寬度常數與動態切換機制

- [ ] T001 在 `GameEngine.cs` 新增 `GameWidth`、`GameHeight`、`SinglePlayerWidth` 常數與 `CurrentGameWidth` 靜態屬性及 `SetGameWidth()` 方法
- [ ] T002 [P] 在 `GameEngine.cs:GenerateStars()` 使用 `CurrentGameWidth/CurrentGameHeight` 取代硬編碼 1024/768
- [ ] T003 [P] 在 `GameEngine.cs:Start()` / `AddClientPlayer()` 使用 `CurrentGameWidth / 2` 取代 `512`
- [ ] T004 [P] 在 `GameEngine.cs:Update()` 使用 `CurrentGameHeight` 取代 ScrollOffset/Enemy 邊界硬編碼

---

## Phase 2: 遊戲邏輯寬度動態化

**Purpose**: 取代 `GameEngine.cs` 中所有剩餘的硬編碼寬高

- [ ] T005 [P] [US1] 在 `GameEngine.cs:ProcessPlayerInput()` 使用 `CurrentGameWidth/CurrentGameHeight` 取代邊界夾持
- [ ] T006 [P] [US1] 在 `GameEngine.cs:SpawnWave()` 使用 `CurrentGameWidth` 取代敵人生成範圍
- [ ] T007 [P] [US1] 在 `GameEngine.cs:Render()` 背景繪圖與星雲使用動態寬高
- [ ] T008 [P] [US1] 在 `GameEngine.cs:Render()` HUD 繪圖（背景、分隔線、波數、FPS）使用 `CurrentGameWidth`
- [ ] T009 [P] [US1] 在 `GameEngine.cs:Render()` GAME OVER / Connection Lost 文字使用 `CurrentGameWidth/CurrentGameHeight` 居中

---

## Phase 3: 視窗動態切換（US1 - 單人模式縮窄）

**Goal**: 點擊 Single Player 時自動縮窄視窗，返回選單時恢復

**Independent Test**: 點擊 Single Player → 視窗變 640x768；ESC 回選單 → 恢復 1024x768

- [ ] T010 [US1] 在 `MainForm.cs:BtnSinglePlayer_Click()` 中設定 `ClientSize = (640, 768)` 並呼叫 `GameEngine.SetGameWidth(640)`
- [ ] T011 [US1] 在 `MainForm.cs` ESC 回選單邏輯中恢復 `ClientSize = (1024, 768)` 與 `GameEngine.SetGameWidth(1024)`
- [ ] T012 [US1] 在 `MainForm.cs:BtnBack_Click()` 中恢復視窗寬度
- [ ] T013 [P] [US1] 在 `MainForm.cs:GenerateStars()` 與 `OnMainMenuPaint()` 使用 `ClientSize.Width/Height` 取代 1024/768

---

## Phase 4: 雙人模式不受影響（US2）

**Goal**: Host Game / Connect to Game 維持 1024px

**Independent Test**: 點擊 Host Game 後視窗維持 1024px

- [ ] T014 [US2] 確保 `MainForm.cs:OnNetClientJoined()` 中維持寬度不變（Host 模式已為 1024）
- [ ] T015 [US2] 確保 `MainForm.cs:OnNetJoinAccepted()` 中維持寬度不變（Client 模式已為 1024）

---

## Phase 5: 驗證與除錯

**Purpose**: 確保所有邊界案例正確

- [ ] T016 啟動遊戲，手動驗證所有場景：單人遊戲（640px）→ ESC 回選單（1024px）→ Host Game（1024px）
- [ ] T017 驗證單人模式中敵機生成範圍、玩家邊界、HUD 位置、GAME OVER 文字全部正確顯示

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Foundational)**: 必須先完成，所有後續階段依賴 T001
- **Phase 2 (GameEngine 動態化)**: 依賴 Phase 1，所有 US1 任務可並行（不同行數）
- **Phase 3 (US1)**: 依賴 Phase 2
- **Phase 4 (US2)**: 依賴 Phase 1，無需等待 US1
- **Phase 5 (驗證)**: 依賴所有階段完成

### Parallel Opportunities

- Phase 1 的 T002-T004 可在 T001 後並行
- Phase 2 的 T005-T009 可全部並行（不同方法）
