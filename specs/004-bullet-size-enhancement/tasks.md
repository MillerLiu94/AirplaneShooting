# Tasks: 子彈視覺尺寸放大

**Input**: Design documents from `specs/004-bullet-size-enhancement/`

**Prerequisites**: plan.md (required), spec.md (required for user stories)

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1)
- Include exact file paths in descriptions

---

## Phase 1: 玩家子彈放大

**Purpose**: 放大玩家射擊的雷射光束視覺尺寸

- [ ] T001 [P] [US1] 在 `GameEngine.cs:Render()` 中將玩家子彈光暈 `FillEllipse` 尺寸從 `10×22` 改為 `16×34`，偏移從 `-3,-3` 改為 `-5,-5`
- [ ] T002 [P] [US1] 在 `GameEngine.cs:Render()` 中將玩家子彈核心 `FillEllipse` 尺寸從 `6×16` 改為 `10×24`，偏移從 `-1,0` 改為 `-2,-1`

---

## Phase 2: 敵方子彈放大

**Purpose**: 放大敵方射擊的能量球視覺尺寸

- [ ] T003 [P] [US1] 在 `GameEngine.cs:Render()` 中將敵方子彈光暈 `FillEllipse` 尺寸從 `12×12` 改為 `20×20`，偏移從 `-4,-4` 改為 `-7,-7`
- [ ] T004 [P] [US1] 在 `GameEngine.cs:Render()` 中將敵方子彈核心 `FillEllipse` 尺寸從 `8×8` 改為 `14×14`，偏移從 `-1,-1` 改為 `-3,-3`

---

## Phase 3: 驗證

**Purpose**: 確保子彈放大後視覺正確、中心不偏離

- [ ] T005 啟動遊戲，手動驗證玩家子彈視覺放大且中心合理
- [ ] T006 啟動遊戲，手動驗證敵方子彈視覺放大且中心合理
- [ ] T007 確認碰撞判定不受影響，子彈命中判定與放大前一致

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1**: 可獨立完成
- **Phase 2**: 可獨立完成，與 Phase 1 無依賴
- **Phase 3**: 依賴 Phase 1 與 Phase 2

### Parallel Opportunities

- Phase 1 的 T001-T002 可並行（同一方法不同行）
- Phase 2 的 T003-T004 可並行（同一方法不同行）
- Phase 1 與 Phase 2 可並行（無依賴關係）
