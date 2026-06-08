# Tasks: 提升玩家射速

**Input**: Design documents from `specs/005-faster-fire-rate/`

**Prerequisites**: plan.md (required), spec.md (required for user stories)

---

## Phase 1: 修改射速常數

**Purpose**: 提升玩家射擊頻率

- [ ] T001 [US1] 在 `GameEngine.cs:55` 將 `ShootCooldownTime` 從 `0.3f` 改為目標值

---

## Phase 2: 驗證

- [ ] T002 啟動遊戲，手動驗證射速提升
- [ ] T003 確認敵方子彈射速不受影響

---

## Dependencies & Execution Order

- Phase 1 → Phase 2
