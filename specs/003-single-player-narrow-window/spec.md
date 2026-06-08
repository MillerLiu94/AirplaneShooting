# Feature Specification: 單人模式視窗縮窄

**Feature Branch**: `003-single-player-narrow-window`

**Created**: 2026-06-07

**Status**: Draft

**Input**: User request: "單人模式可以讓視窗變窄 因為這樣跑動範圍太大了"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - 單人模式動態縮窄視窗 (Priority: P1)

玩家在單人模式中，視窗自動從原本的 1024px 縮窄為 640px，減少飛機橫向跑動範圍。

**Why this priority**: 核心遊戲體驗改善，單人模式不需寬螢幕範圍，縮窄後操作更集中舒適。

**Independent Test**: 點擊「Single Player」後視窗縮窄為 640px 寬，飛機左右移動範圍明顯變小。

**Acceptance Scenarios**:

1. **Given** 玩家在主選單，**When** 點擊「Single Player」按鈕，**Then** 視窗寬度從 1024px 變為 640px（高度維持 768px），遊戲開始
2. **Given** 玩家在單人遊戲中，**When** 按 A/D 移動飛機，**Then** 飛機移動範圍限制在 0~600px 之間（640 - 40）
3. **Given** 遊戲進行中，**When** 生成敵機，**Then** 敵機生成在 50~590px 範圍內（640 - 50）
4. **Given** 單人遊戲結束，**When** 按 ESC 返回主選單，**Then** 視窗寬度恢復為 1024px

---

### User Story 2 - 雙人模式不受影響 (Priority: P2)

雙人模式（主機/客戶端）維持原有 1024px 寬度，不受單人模式縮窄影響。

**Why this priority**: 雙人模式需要較寬視野容納兩架飛機，確保多人體驗不變。

**Independent Test**: 點擊「Host Game」後視窗維持 1024px 寬度。

**Acceptance Scenarios**:

1. **Given** 玩家在主選單，**When** 點擊「Host Game」按鈕，**Then** 視窗維持 1024px 寬度
2. **Given** 玩家在主選單，**When** 點擊「Connect to Game」按鈕，**Then** 視窗維持 1024px 寬度

---

### Edge Cases

- 單人模式進行中快速按 ESC 回選單，視窗恢復為 1024px
- 在單人模式中 game over 後，視窗仍維持 640px 直到返回選單
- 遊戲寬度變更時，星空背景、HUD、GAME OVER 文字等所有繪圖元素都正確適應新寬度

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: 系統 MUST 提取遊戲寬度為命名常數（`GameWidth = 1024`），取代所有硬編碼 1024
- **FR-002**: 系統 MUST 定義單人模式寬度常數（`SinglePlayerWidth = 640`）
- **FR-003**: 系統 MUST 提供 `SetGameWidth(int width)` 方法動態切換遊戲寬度
- **FR-004**: 單人模式啟動時 MUST 自動將視窗寬度設為 640px
- **FR-005**: 返回主選單時 MUST 自動將視窗寬度恢復為 1024px
- **FR-006**: 雙人模式（Host/Connect）啟動時 MUST 維持視窗寬度 1024px
- **FR-007**: 所有遊戲邊界判斷（玩家移動夾持、敵人生成範圍、子彈移除）MUST 使用動態寬度而非硬編碼
- **FR-008**: 所有繪圖渲染（背景、HUD、遊戲結束文字）MUST 使用動態寬度居中

### Key Entities

- **GameEngine**: 新增 `CurrentGameWidth` 靜態屬性與 `SetGameWidth()` 方法，集中管理遊戲邏輯寬度
- **MainForm**: 在場景切換時動態調整 `ClientSize`，遊戲 Panel 使用 `Dock.Fill` 自動適應

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 單人模式視窗寬度為 640px，高度維持 768px
- **SC-002**: 所有硬編碼 1024 寬度被常數取代，數值集中管理
- **SC-003**: 雙人模式視窗維持 1024px，不受單人模式影響
- **SC-004**: 所有遊戲邏輯與渲染在兩種寬度下正常運作，不發生元素錯位或裁切

## Assumptions

- 僅修改 `GameEngine.cs` 與 `MainForm.cs`，不涉及 `NetworkManager.cs` 或資料模型
- 視窗高度 768px 維持不變
- 遊戲 Panel 使用 `Dock = DockStyle.Fill`，表單 `ClientSize` 變更時自動縮放
