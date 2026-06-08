# Feature Specification: 美術優化 (Visual Art Improvement)

**Feature Branch**: `002-art-improvement`

**Created**: 2026-06-07

**Status**: Draft

**Input**: User request: "我想要做整個遊戲的美術優化"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - 玩家飛機視覺升級 (Priority: P1)

玩家飛機從原本的純色方塊改為幾何三角戰機造型，並保留兩人模式中 P1/P2 的顏色區分。

**Why this priority**: 玩家飛機是玩家視線焦點，最先被注意到的視覺元素，優化效果最明顯。

**Independent Test**: 在單人模式中，玩家飛機顯示為三角形機身 + 機翼 + 引擎火焰，移動時火焰有動態效果。

**Acceptance Scenarios**:

1. **Given** 玩家進入遊戲，**When** 載入完成，**Then** 玩家飛機顯示為三角形機身（P1=螢光綠 `#00FF88`，P2=螢光青 `#00D4FF`）
2. **Given** 玩家持續按 W 向上移動，**When** 飛機移動中，**Then** 機尾引擎火焰呈現週期性動畫
3. **Given** 玩家按下空白鍵射擊，**When** 子彈發射，**Then** 機頭閃現短暫射擊火光

---

### User Story 2 - 敵機視覺升級 (Priority: P1)

三種敵機 Scout / Fighter / Tank 從單色方塊改為各自獨特的幾何形狀與配色。

**Why this priority**: 敵機是遊戲中最常出現的視覺元素，多樣化外型提升辨識度與視覺品質。

**Independent Test**: 在單人模式中，三種敵機以不同幾何形狀出現：Scout=菱形(紅紫)、Fighter=六邊形(紫)、Tank=八角形(深紫)。

**Acceptance Scenarios**:

1. **Given** 遊戲生成 Scout，**When** 出現於畫面，**Then** Scout 顯示為菱形（`#FF3366`）
2. **Given** 遊戲生成 Fighter，**When** 出現於畫面，**Then** Fighter 顯示為六邊形（`#CC44FF`）
3. **Given** 遊戲生成 Tank，**When** 出現於畫面，**Then** Tank 顯示為八角形（`#8800AA`）
4. **Given** 敵機血量 >1 且有 MaxHP，**When** 顯示於畫面，**Then** 敵機上方顯示美化過的血量條（內含漸層色 + 邊框）

---

### User Story 3 - 子彈與爆炸特效升級 (Priority: P2)

玩家子彈改為螢光雷射光束、敵方子彈改為能量球，爆炸從單一圓形改為多層粒子特效。

**Why this priority**: 子彈與爆炸是最頻繁的動態視覺回饋，直接影響打擊感。

**Independent Test**: 在單人模式中射擊敵機，觀察子彈外型與敵機爆炸時的粒子擴散效果。

**Acceptance Scenarios**:

1. **Given** 玩家按下空白鍵，**When** 子彈發射，**Then** 顯示為螢光雷射光束（長條橢圓 + 外圍光暈）
2. **Given** 敵方發射子彈（3000 分以上），**When** 子彈移動，**Then** 顯示為紅色能量球（圓形 + 外圍光暈）
3. **Given** 敵機被擊殺，**When** 血量歸零，**Then** 播放多層粒子爆炸特效（白→黃→橘→紅）

---

### User Story 4 - 背景與 HUD 升級 (Priority: P3)

遊戲背景加入雙層視差星空與星雲效果，HUD 改為更有遊戲風格的資訊面板。

**Why this priority**: 背景與 HUD 優化能大幅提升沉浸感，但對核心玩法無影響，優先級排在最後。

**Independent Test**: 在單人模式中移動飛機，觀察背景星空的視差效果與 HUD 顯示。

**Acceptance Scenarios**:

1. **Given** 玩家在遊戲中，**When** 飛機移動，**Then** 背景顯示雙層視差星空（大小星星不同速度）
2. **Given** 遊戲進行中，**When** 分數/生命/波數更新，**Then** HUD 以半透明背景面板 + 圖示呈現

---

### Edge Cases

- 所有 GDI+ 繪圖操作在 Paint 事件中進行，不影響遊戲 Timer 的 Update 效能
- 多層爆炸特效在短時間內生成多個敵人爆炸時不造成明顯掉幀
- 視差星空在長時間遊玩後不造成記憶體累積（無動態分配）

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: 玩家飛機 MUST 使用 `FillPolygon` 繪製三角形機身，取代現有 `FillRectangle`
- **FR-002**: 玩家飛機機尾 MUST 繪製引擎火焰動畫（大小週期性變化）
- **FR-003**: 玩家射擊時 MUST 在機頭顯示短暫射擊火光（2-3 frames）
- **FR-004**: Scout 敵機 MUST 使用 `FillPolygon` 繪製菱形（旋轉 45° 正方形）
- **FR-005**: Fighter 敵機 MUST 使用六邊形（`FillPolygon` 6 個頂點）
- **FR-006**: Tank 敵機 MUST 使用八角形（`FillPolygon` 8 個頂點）
- **FR-007**: 敵機血量條 MUST 包含 1px 白色邊框，顏色依 HP 比例變化（>60% 綠, 30-60% 黃, <30% 紅）
- **FR-008**: 玩家子彈 MUST 繪製為 2x16 長條橢圓 + 外圍半透明光暈
- **FR-009**: 敵方子彈 MUST 繪製為實心圓 + 外圍半透明光暈
- **FR-010**: 爆炸特效 MUST 包含至少三層：白色核心圓、橘色放大圓、紅色半透明擴散圓
- **FR-011**: 背景 MUST 包含兩層星空（大星星移動快、小星星移動慢）
- **FR-012**: HUD MUST 包含半透明黑色背景面板、分數/生命/波數資訊
- **FR-013**: 所有繪圖 MUST 在 `e.Graphics` 中完成，不引入外部圖片資源

### Key Entities

- **Player**: 外觀改為三角形幾何 + 引擎火焰，無資料結構變更
- **Enemy**: 外觀改為菱形/六邊形/八角形，無資料結構變更
- **Bullet**: 外觀改為雷射光束/能量球，無資料結構變更

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 所有繪圖變更僅修改 `GameEngine.cs` 的 `Render()` 方法與 `MainForm.cs` 的選單繪圖
- **SC-002**: 幀率維持在 50-60 FPS，美術優化不造成額外效能瓶頸
- **SC-003**: 敵機類型可從外型一眼辨識，不需依賴顏色
- **SC-004**: 爆炸特效持續時間不超過 0.3 秒，不影響遊戲節奏

## Assumptions

- 僅使用 GDI+ 基本繪圖 API（`FillPolygon`、`FillEllipse`、`DrawString`）
- 不引入任何外部圖片、精靈圖（Sprite）或字型檔案
- 不變更現有遊戲邏輯架構（GameState、GameEngine.Update 流程不變）
- 色彩使用 `Color.FromArgb` 定義，支援半透明度
