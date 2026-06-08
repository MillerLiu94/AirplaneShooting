# Implementation Plan: 美術優化 (Visual Art Improvement)

**Branch**: `002-art-improvement` | **Date**: 2026-06-07 | **Spec**: specs/002-art-improvement/spec.md

**Input**: Feature specification from `specs/002-art-improvement/spec.md`

## Summary

全面升級遊戲視覺品質：玩家飛機從方塊改為三角形戰機 + 引擎火焰動畫；三種敵機使用菱形/六邊形/八角形區分外型；子彈改為雷射光束與能量球；爆炸升級為多層粒子特效；背景加入雙層視差星空；HUD 改為半透明資訊面板。僅使用 GDI+ (e.Graphics)，不引入外部圖片。

## Technical Context

**Language/Version**: C# with .NET Framework 4.7.2 (Windows Forms)

**Primary Dependencies**: System.Windows.Forms, System.Drawing (GDI+)

**Storage**: N/A — 美術優化不涉及資料持久化

**Testing**: 手動測試 — 視覺效果需肉眼確認

**Target Platform**: Windows desktop (x86/x64)

**Project Type**: Desktop game application (WinForms)

**Performance Goals**: 維持 50-60 FPS，優化後不低於優化前幀率

**Constraints**:
- GDI+ 渲染 only (e.Graphics) — 無外部圖片、精靈圖或字型
- DoubleBuffered Panel required（已啟用）
- 不變更 GameEngine.Update() 遊戲邏輯
- 僅修改 `GameEngine.cs Render()` 與 `MainForm.cs` 選單繪圖

**Scale/Scope**: 單螢幕 1024x768

## Constitution Check

*GATE: Must pass before Phase 0 research. Refer to .specify/constitution.md*

| Gate | Source | Compliance |
|------|--------|------------|
| C# + WinForms (.NET Framework) | Constitution I | ✅ 沿用現有專案 |
| Single Form + Panel switching | Constitution I | ✅ 不新增 Form |
| GDI+ rendering (e.Graphics) | Constitution II | ✅ 所有繪圖透過 e.Graphics |
| No WinForms Control movement | Constitution II | ✅ 僅使用 Paint 事件繪圖 |
| DoubleBuffered = true | Constitution II | ✅ 已啟用 |
| No external assets | Constitution II | ✅ 不使用外部圖片/字型 |

**All gates pass.**

## Project Structure

### Documentation (this feature)

```
specs/002-art-improvement/
├── spec.md              # Feature specification
├── plan.md              # This file
└── tasks.md             # Task breakdown
```

### Source Code (修改範圍)

```
AirplaneShooting/
├── GameEngine.cs        # Render() 方法全面改寫（玩家、敵機、子彈、爆炸、背景、HUD）
└── MainForm.cs          # OnMainMenuPaint 主選單背景強化
```

**Structure Decision**: 所有美術修改集中在 `GameEngine.cs` 的 `Render(Graphics g)` 方法，不影響遊戲邏輯層。主選單背景修改在 `MainForm.cs`。

## Complexity Tracking

No violations. Complexity Tracking section not applicable.

## Color Palette Reference

所有顏色使用 `Color.FromArgb(r, g, b)` 或 `Color.FromArgb(a, r, g, b)` 定義。

| Token | Hex | RGB | 用途 |
|-------|-----|-----|------|
| `P1_PRIMARY` | `#00FF88` | (0, 255, 136) | 玩家 1 機身 |
| `P1_GLOW` | `#00FF88` + α=80 | (0, 255, 136, 80) | 玩家 1 光暈 |
| `P2_PRIMARY` | `#00D4FF` | (0, 212, 255) | 玩家 2 機身 |
| `P2_GLOW` | `#00D4FF` + α=80 | (0, 212, 255, 80) | 玩家 2 光暈 |
| `SCOUT_COLOR` | `#FF3366` | (255, 51, 102) | Scout 敵機 |
| `FIGHTER_COLOR` | `#CC44FF` | (204, 68, 255) | Fighter 敵機 |
| `TANK_COLOR` | `#8800AA` | (136, 0, 170) | Tank 敵機 |
| `PLAYER_BULLET` | `#00FFCC` | (0, 255, 204) | 玩家雷射光束 |
| `ENEMY_BULLET` | `#FF4477` | (255, 68, 119) | 敵方能量球 |
| `EXPLOSION_WHITE` | `#FFFFFF` | (255, 255, 255) | 爆炸核心 |
| `EXPLOSION_ORANGE` | `#FF8800` | (255, 136, 0) | 爆炸中層 |
| `EXPLOSION_RED` | `#FF0000` + α=100 | (255, 0, 0, 100) | 爆炸外層 |
| `HUD_BG` | `#0C122A` + α=170 | (12, 18, 42, 170) | HUD 半透明面板 |
| `UI_60_BG` | `#0A0A22` | (10, 10, 34) | 60% 主色調 — 背景底色 |
| `UI_30_PANEL` | `#0F1429` + α=170 | (15, 20, 41, 170) | 30% 次要色 — 面板容器 |
| `UI_10_ACCENT` | `#00D4FF` | (0, 212, 255) | 10% 強調色 — 邊框／標題／重要數值 |
| `UI_ACCENT_GREEN` | `#00FF88` | (0, 255, 136) | 輔助強調 — 高分數值／P1 專屬 |
| `UI_TEXT` | `#C0C8D8` | (192, 200, 216) | 一般說明文字 |
| `HP_GREEN` | `#00FF88` | (0, 255, 136) | HP > 60% |
| `HP_YELLOW` | `#FFCC00` | (255, 204, 0) | HP 30-60% |
| `HP_RED` | `#FF3366` | (255, 51, 102) | HP < 30% |

## 60-30-10 UI 配色體系

遵循 60-30-10 設計原則統一 HUD 與選單 UI 色彩：

| 比例 | 角色 | 色碼 | 套用範圍 |
|------|------|------|----------|
| **60%** | 主色調 | `#0A0A22` (10, 10, 34) | 遊戲背景、選單背景、房間設定背景 |
| **30%** | 次要色 | `#0F1429` + α=170 (15, 20, 41) | HUD 面板背景、按鈕背景、輸入框背景 |
| **10%** | 強調色 | `#00D4FF` (0, 212, 255) | 標題文字、邊框、分隔線、分數數值、波數、連接提示 |

輔助色：`#00FF88` (0, 255, 136) 用於高分數值
文字色：`#C0C8D8` (192, 200, 216) 用於一般標籤說明文字

### 動線圖（受影響元件）

```
┌──────────────────────────────────────────────────────┐
│  [60%] 背景 #0A0A22                                   │
│  ┌────────────────────────────────────────────────┐   │
│  │  [30%] HUD 面板 #0F1429 + α=170                │   │
│  │  ─── [10%] 分隔線 #00D4FF ─────────────────     │   │
│  │  ▲ P1  Score: 1234  ▼▼▼  [10%]  WAVE 5         │   │
│  │  [10%] 圖示/數值 #00D4FF     [10%] 波數 #00D4FF  │   │
│  └────────────────────────────────────────────────┘   │
│                                                       │
│           [遊戲空間 — 物體保留原有配色]                  │
│                                                       │
│  ┌─────────────── 選單 ──────────────────────────┐    │
│  │  [10%] Airplane Shooting  #00D4FF              │    │
│  │  ┌──────────────────────────────────────┐      │    │
│  │  │ [30%] 按鈕 #0F1429 + [10%] 邊框      │      │    │
│  │  │        Single Player   [10%] 邊框     │      │    │
│  │  └──────────────────────────────────────┘      │    │
│  │        High Score: [輔助] 1000 #00FF88          │    │
│  └─────────────────────────────────────────────┘    │
└──────────────────────────────────────────────────────┘
```

### 遊戲物體保留色（不納入 60-30-10 體系）

- P1 機身 `#00FF88`、P2 機身 `#00D4FF` — 保留作為玩家識別
- Scout `#FF3366`、Fighter `#CC44FF`、Tank `#8800AA` — 保留作為敵機類型辨識
- 玩家子彈 `#00FFCC`、敵方子彈 `#FF4477` — 保留
- 爆炸特效白/橘/紅 — 保留

## Phase 0: Research

### Unknowns Identified

| Unknown | Context | Resolution |
|---------|---------|------------|
| GDI+ Polygon 繪圖效能 | FillPolygon 比 FillRectangle 耗資源 | 已確認：少量頂點(3-8)差異可忽略 |
| 半透明繪圖效能 | Color.FromArgb 搭配 FillEllipse | 在雙層 Buffered Panel 上無效能問題 |
| 視差星空記憶體 | 兩組 Point[] 陣列 | 靜態陣列，無動態分配 |

### Resolved Decisions

- **玩家飛機形狀**: 5 頂點多邊形（機首 + 左右翼尖 + 左右翼根），尾部加引擎火焰三角形
- **Scout 形狀**: 4 頂點菱形
- **Fighter 形狀**: 6 頂點六邊形（上 2 中 2 下 2）
- **Tank 形狀**: 8 頂點八角形
- **爆炸特效**: 3 層圓形疊加，使用 `ExplodeTimer` 控制半徑與透明度
- **視差背景**: 兩組星星陣列（大星 N=40, 小星 N=80），速度比 2:1

## Phase 1: Design & Contracts

美術優化不涉及資料模型或網路協定變更，無 data-model.md 或 contracts 需求。

### Player Airplane Design

```
     ● (機首, 尖端)
    / \
   /   \    ← 機身 (FillPolygon, 5 頂點)
  /     \
 ●───────● (翼尖)
 │   □   │  ← 駕駛艙 (FillRectangle, 淺色半透明)
 ●───────● (翼根)
    │
   ║║     ← 引擎火焰 (週期性閃爍三角形)
```

### Enemy Shape Vertex Layout

```text
Scout (菱形):     Fighter (六邊形):      Tank (八角形):
     ▲                ▲                      ▲
   ◄ ● ►            ◄╲ ╱►                  ◄ ╲ ╱ ►
     ▼              ◄──●──►               ◄───●───►
                      ╲ ╱ ╲ ╱              ╲ ╱ ╲ ╱
                       ▼   ▼                ▼   ▼
```

### Quickstart Validation

See `specs/001-airplane-shooting-game/quickstart.md` — 沿用相同驗證流程，以視覺確認取代。
