# Implementation Plan: 單人模式視窗縮窄

**Branch**: `003-single-player-narrow-window` | **Date**: 2026-06-07 | **Spec**: specs/003-single-player-narrow-window/spec.md

**Input**: Feature specification from `specs/003-single-player-narrow-window/spec.md`

## Summary

單人模式視窗從 1024px 動態縮窄為 640px，減少飛機橫向跑動範圍，返回選單時恢復原寬度。提取所有硬編碼的 1024px 為命名常數，集中管理遊戲邏輯寬度。雙人模式維持 1024px 不變。

## Technical Context

**Language/Version**: C# with .NET Framework 4.7.2 (Windows Forms)

**Primary Dependencies**: System.Windows.Forms, System.Drawing (GDI+)

**Storage**: N/A — 不涉及資料持久化

**Testing**: 手動測試 — 確認視窗寬度變化與遊戲邏輯正確

**Target Platform**: Windows desktop (x86/x64)

**Project Type**: Desktop game application (WinForms)

**Performance Goals**: 維持 60 FPS，縮窄視窗不影響幀率

**Constraints**:
- GDI+ 渲染 only (e.Graphics)
- 單一 Form，場景切換透過 Panel Visible 控制
- 不變更 NetworkManager 或資料模型
- 僅修改 `GameEngine.cs` 與 `MainForm.cs`

**Scale/Scope**: 單螢幕，寬度動態切換 1024 ↔ 640

## Constitution Check

| Gate | Source | Compliance |
|------|--------|------------|
| C# + WinForms (.NET Framework) | Constitution I | ✅ 沿用現有專案 |
| Single Form + Panel switching | Constitution I | ✅ 不新增 Form，僅動態調整 ClientSize |
| GDI+ rendering (e.Graphics) | Constitution II | ✅ 所有繪圖透過 e.Graphics |
| No WinForms Control movement | Constitution II | ✅ 僅改變 Form ClientSize，不移動控制項 |
| DoubleBuffered = true | Constitution II | ✅ 已啟用 |
| Single Timer game loop | Constitution II | ✅ 不變更遊戲迴圈 |

**All gates pass.** No violations requiring complexity justification.

## Project Structure

### Documentation (this feature)

```
specs/003-single-player-narrow-window/
├── spec.md              # Feature specification
├── plan.md              # This file
└── tasks.md             # Task breakdown (speckit.tasks 產出)
```

### Source Code (修改範圍)

```
AirplaneShooting/
├── GameEngine.cs        # 提取寬度常數、取代硬編碼 1024/768、新增動態寬度切換
└── MainForm.cs          # 場景切換時動態調整 ClientSize、選單星空用動態寬度
```

**Structure Decision**: 所有修改集中在 `GameEngine.cs`（遊戲邏輯寬度）與 `MainForm.cs`（視窗尺寸切換）。不新增檔案。

## Hardcoded Values Inventory

### GameEngine.cs — 所有硬編碼 1024 位置

| 行號 | 原始碼 | 改為 |
|------|--------|------|
| 68 | `rand.Next(1024), rand.Next(768)` | `CurrentGameWidth`, `CurrentGameHeight` |
| 78 | `X = 512 - PlayerWidth / 2` | `CurrentGameWidth / 2 - PlayerWidth / 2` |
| 123 | `X = 512 - PlayerWidth / 2 + 60` | `CurrentGameWidth / 2 - PlayerWidth / 2 + 60` |
| 173 | `ScrollOffset > 768` | `CurrentGameHeight` |
| 207 | `e.Y > 768` | `CurrentGameHeight` |
| 214 | `b.Y > 788` / `b.X > 1044` | `CurrentGameHeight + 20` / `CurrentGameWidth + 20` |
| 365 | `Math.Min(1024 - PlayerWidth, p.X)` | `CurrentGameWidth - PlayerWidth` |
| 366 | `Math.Min(768 - PlayerHeight, p.Y)` | `CurrentGameHeight - PlayerHeight` |
| 411 | `rand.Next(50, 1024 - 50)` | `CurrentGameWidth - 50` |
| 475 | `FillRectangle(bg, 0, 0, 1024, 768)` | `CurrentGameWidth, CurrentGameHeight` |
| 489 | `% 868 - 100` | `(CurrentGameHeight + 100) - 100` |
| 497 | `% 768` | `% CurrentGameHeight` |
| 504 | `% 768` | `% CurrentGameHeight` |
| 725 | `FillRectangle(hudBg, 0, 0, 1024, 70)` | `CurrentGameWidth` |
| 727 | `DrawLine(hudLine, 0, 70, 1024, 70)` | `CurrentGameWidth` |
| 772 | `1024 - waveSz.Width - 20` | `CurrentGameWidth - waveSz.Width - 20` |
| 774 | `1024 - waveSz.Width - 14` | `CurrentGameWidth - waveSz.Width - 14` |
| 786 | `1024 - 70` | `CurrentGameWidth - 70` |
| 796 | `(1024 - sz.Width) / 2` | `(CurrentGameWidth - sz.Width) / 2` |
| 807 | `(1024 - sz.Width) / 2` | `(CurrentGameWidth - sz.Width) / 2` |
| 814 | `1024 / 2 - 100` | `CurrentGameWidth / 2 - 100` |
| 815 | `1024 / 2 - 120` | `CurrentGameWidth / 2 - 120` |

### GameEngine.cs — 硬編碼 768 位置

| 行號 | 原始碼 | 改為 |
|------|--------|------|
| 68 | `rand.Next(768)` | `CurrentGameHeight` |
| 173 | `> 768` | `> CurrentGameHeight` |
| 207 | `> 768` | `> CurrentGameHeight` |
| 366 | `768 - PlayerHeight` | `CurrentGameHeight - PlayerHeight` |
| 475 | `1024, 768` | `CurrentGameWidth, CurrentGameHeight` |
| 489 | `(nebY[i] + ScrollOffset * 0.2f) % 868 - 100` | `(CurrentGameHeight + 100)` |
| 497 | `% 768` | `% CurrentGameHeight` |
| 504 | `% 768` | `% CurrentGameHeight` |
| 807 | `(768 - sz.Height) / 2` | `(CurrentGameHeight - sz.Height) / 2` |
| 814 | `768 / 2 + 40` | `CurrentGameHeight / 2 + 40` |
| 815 | `768 / 2 + 80` | `CurrentGameHeight / 2 + 80` |

### MainForm.cs — 硬編碼 1024/768 位置

| 行號 | 原始碼 | 改為 |
|------|--------|------|
| 54 | `new Point(312, 550)` | 維持不變（選單元件） |
| 79 | `starRand.Next(1024), starRand.Next(768)` | `ClientSize.Width`, `ClientSize.Height` |
| 132-134 | `new Point(0, 768)`, `1024, 768` | `ClientSize.Height`, `ClientSize.Width, ClientSize.Height` |
| 136-137 | `starOffset > 768` | `> ClientSize.Height` |
| 142, 150 | `% 768` | `% ClientSize.Height` |

## Code Changes

### GameEngine.cs 修改

1. **新增常數與靜態屬性**（lines 38-39 附近）：
   - `public const int GameWidth = 1024;`
   - `public const int GameHeight = 768;`
   - `public const int SinglePlayerWidth = 640;`
   - `public static int CurrentGameWidth { get; private set; } = GameWidth;`
   - `public static int CurrentGameHeight => GameHeight;`
   - `public static void SetGameWidth(int width) { CurrentGameWidth = width; }`

2. **GenerateStars 方法**（line 68）：
   - `pts[i] = new Point(rand.Next(CurrentGameWidth), rand.Next(CurrentGameHeight));`

3. **Start 方法**（line 78）：
   - `X = CurrentGameWidth / 2 - PlayerWidth / 2`

4. **AddClientPlayer 方法**（line 123）：
   - `X = CurrentGameWidth / 2 - PlayerWidth / 2 + 60`

5. **Update 方法**（lines 173, 207, 214）：
   - `ScrollOffset > CurrentGameHeight`
   - `e.Y > CurrentGameHeight`
   - `b.Y > CurrentGameHeight + 20` / `b.X > CurrentGameWidth + 20`

6. **ProcessPlayerInput 方法**（lines 365-366）：
   - `CurrentGameWidth - PlayerWidth`
   - `CurrentGameHeight - PlayerHeight`

7. **SpawnWave 方法**（line 411）：
   - `rand.Next(50, CurrentGameWidth - 50)`

8. **Render 方法**（所有繪圖座標）：
   - 背景 `FillRectangle(bg, 0, 0, CurrentGameWidth, CurrentGameHeight)`
   - 星雲邊界、星星模數
   - HUD 背景、分隔線、波數指示器、FPS 位置
   - GAME OVER 文字、分數、ESC 提示居中

### MainForm.cs 修改

1. **GenerateStars 方法**（line 79）：
   - `starRand.Next(this.ClientSize.Width), starRand.Next(this.ClientSize.Height)`

2. **OnMainMenuPaint**（lines 132-150）：
   - 使用 `this.ClientSize.Width` / `this.ClientSize.Height` 取代硬編碼

3. **BtnSinglePlayer_Click**（line 205）：
   - 新增 `this.ClientSize = new Size(GameEngine.SinglePlayerWidth, GameEngine.GameHeight);`
   - 新增 `GameEngine.SetGameWidth(GameEngine.SinglePlayerWidth);`

4. **ESC 回選單**（lines 164-176）：
   - 在 `SwitchToPanel(panelMainMenu)` 前新增：
   - `this.ClientSize = new Size(GameEngine.GameWidth, GameEngine.GameHeight);`
   - `GameEngine.SetGameWidth(GameEngine.GameWidth);`

5. **BtnBack_Click**（line 373）：
   - 同上，恢復寬度

## Complexity Tracking

No violations. Complexity Tracking section not applicable.

## Phase 0: Research

### Unknowns Identified

| Unknown | Context | Resolution |
|---------|---------|------------|
| FormBorderStyle 對程式化 resize 的影響 | FixedSingle 是否允許 ClientSize 變更 | 已確認：FixedSingle 允許程式化設定 ClientSize |

### Resolved Decisions

- `FormBorderStyle.FixedSingle` 不影響 `this.ClientSize = new Size(...)` 程式化設定
- `Dock = DockStyle.Fill` 的 Panel 在 Form ClientSize 變更時自動縮放
- 主選單按鈕位置（絕對座標）在視窗變窄時仍顯示正常（因為選單只在 1024px 顯示）

## Phase 1: Design & Contracts

無資料模型或網路協定變更。所有修改限於 `GameEngine.cs` 與 `MainForm.cs`。

### 狀態切換流程

```
主選單 (1024px)
  ├── 點擊 Single Player → ClientSize=640x768, SetGameWidth(640) → 遊戲
  ├── 點擊 Host Game → 維持 1024x768, SetGameWidth(1024) → 等待客戶端 → 遊戲
  └── 點擊 Connect → 維持 1024x768 → 房間設定 → 連線 → 遊戲 (Client 模式)

遊戲中 ESC → 停止遊戲 → ClientSize=1024x768, SetGameWidth(1024) → 主選單
```

### Quickstart Validation

1. 啟動遊戲，確認視窗為 1024x768
2. 點擊「Single Player」→ 視窗縮窄為 640x768，遊戲開始
3. 按 A/D 移動，確認飛機無法越過左右邊界
4. 按 ESC → 視窗恢復為 1024x768，返回選單
5. 點擊「Two Player」→ Host Game → 確認視窗維持 1024x768
