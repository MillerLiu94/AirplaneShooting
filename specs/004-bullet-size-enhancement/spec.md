# Feature Specification: 子彈視覺尺寸放大

**Feature Branch**: `004-bullet-size-enhancement`

**Created**: 2026-06-07

**Status**: Draft

**Input**: User request: "子彈變大原本的子彈太小"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - 子彈視覺尺寸放大 (Priority: P1)

玩家在遊戲中發射的子彈與敵方子彈視覺尺寸太小，難以辨識彈道與位置，需放大以提升可讀性。

**Why this priority**: 直接影響遊戲操作體驗，子彈太小會讓玩家難以判斷射擊方向與閃避時機。

**Independent Test**: 進入單人模式射擊，確認玩家子彈（雷射光束）與敵方子彈（能量球）視覺尺寸明顯大於原本。

**Acceptance Scenarios**:

1. **Given** 玩家在遊戲中按下空白鍵射擊，**When** 子彈發射，**Then** 玩家子彈（雷射光束）視覺尺寸放大約 1.5 倍，核心 6×16 → 10×24，光暈 10×22 → 16×34
2. **Given** 敵機向玩家射擊，**When** 敵方子彈生成，**Then** 敵方子彈（能量球）視覺尺寸放大約 1.6 倍，核心 8×8 → 14×14，光暈 12×12 → 20×20
3. **Given** 子彈視覺尺寸放大，**When** 渲染繪圖，**Then** 子彈中心位置保持不變，不因放大而偏移

---

### Edge Cases

- 子彈放大後不影響碰撞判定（維持 point-in-rectangle），遊戲平衡不變
- 子彈放大後不影響子彈速度、生成間隔等遊戲機制
- 子彈放大後不超出畫面邊界導致繪圖異常

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: 系統 MUST 將玩家子彈核心 FillEllipse 尺寸從 6×16 改為 10×24，並調整渲染偏移使中心不變
- **FR-002**: 系統 MUST 將玩家子彈光暈 FillEllipse 尺寸從 10×22 改為 16×34，並調整渲染偏移使中心不變
- **FR-003**: 系統 MUST 將敵方子彈核心 FillEllipse 尺寸從 8×8 改為 14×14，並調整渲染偏移使中心不變
- **FR-004**: 系統 MUST 將敵方子彈光暈 FillEllipse 尺寸從 12×12 改為 20×20，並調整渲染偏移使中心不變
- **FR-005**: 系統 MUST 維持碰撞檢測邏輯不變（子彈視為點座標進行 point-in-rectangle 判定）

### Key Entities

- **GameEngine.Render**: 僅修改 `GameEngine.cs` 中 `Render` 方法的子彈繪圖部分（4 處 FillEllipse 參數），不變更資料模型或邏輯

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 玩家子彈核心可視面積增加約 2.5 倍（96 → 240 px²），光暈面積增加約 2.2 倍（220 → 544 px²）
- **SC-002**: 敵方子彈核心可視面積增加約 3 倍（64 → 196 px²），光暈面積增加約 2.8 倍（144 → 400 px²）
- **SC-003**: 子彈渲染中心點偏移量不超過 ±1px，確保視覺定位準確

## Assumptions

- 僅修改 `GameEngine.cs` 的 `Render` 方法，不涉及 Bullet 類別、碰撞邏輯或其他檔案
- 子彈碰撞維持 point-in-rectangle，不增加碰撞體積以免影響平衡
- 子彈速度、生成間隔等遊戲機制參數不變
