# Feature Specification: 提升玩家射速

**Feature Branch**: `005-faster-fire-rate`

**Created**: 2026-06-07

**Status**: Draft

**Input**: User request: "我希望射速可以更快"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - 提升玩家射速 (Priority: P1)

當前玩家射擊間隔為 300ms，射擊手感偏慢，希望提升射速讓遊戲節奏更緊湊。

**Why this priority**: 直接影響核心操作手感，射速提升讓玩家在面對大量敵機時更有應對能力。

**Independent Test**: 進入單人模式按住空白鍵連續射擊，確認子彈發射頻率明顯高於原本。

**Acceptance Scenarios**:

1. **Given** 玩家在遊戲中按住空白鍵，**When** 持續按壓，**Then** 子彈發射間隔從 300ms 縮短為指定值，射速顯著提升
2. **Given** 射速提升後，**When** 快速點放空白鍵，**Then** 每次點擊仍正確對應一次射擊，無誤觸或多發

---

### Edge Cases

- 射速提升不影響敵方子彈發射頻率（僅修改玩家射速）
- 射速提升不影響子彈速度、傷害等遊戲機制
- 極高射速下不影響遊戲幀率或效能

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: 系統 MUST 將 `ShootCooldownTime` 常數從 `0.3f` 降低至目標值，縮短玩家射擊間隔

### Key Entities

- **GameEngine.cs**: 僅修改 `ShootCooldownTime` 常數定義（第 55 行）

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 玩家每秒發射子彈數從約 3.3 發提升至目標值
- **SC-002**: 射擊手感明顯變快，遊戲節奏更緊湊

## Assumptions

- 僅修改 `GameEngine.cs` 第 55 行的一行常數值
- 不變更敵方子彈、碰撞邏輯或其他遊戲機制
