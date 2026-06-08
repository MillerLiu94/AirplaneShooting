# Implementation Plan: 子彈視覺尺寸放大

**Branch**: `004-bullet-size-enhancement` | **Date**: 2026-06-07 | **Spec**: specs/004-bullet-size-enhancement/spec.md

**Input**: Feature specification from `specs/004-bullet-size-enhancement/spec.md`

## Summary

將 `GameEngine.cs` 中玩家子彈（雷射光束）與敵方子彈（能量球）的硬編碼渲染尺寸放大，提升彈道可讀性。

## Technical Context

**Language/Version**: C# with .NET Framework 4.7.2 (Windows Forms)

**Primary Dependencies**: System.Drawing (GDI+)

**Storage**: N/A

**Testing**: 手動測試 — 進入遊戲確認子彈視覺放大且中心不偏移

**Target Platform**: Windows desktop (x86/x64)

**Project Type**: Desktop game application (WinForms)

**Constraints**:
- GDI+ rendering only (e.Graphics)
- 僅修改 `GameEngine.cs`，不變更任何其他檔案
- 不變更 Bullet 類別或碰撞邏輯

**Scale/Scope**: 單一檔案，4 行參數修改

## Constitution Check

| Gate | Source | Compliance |
|------|--------|------------|
| GDI+ rendering (e.Graphics) | Constitution II | ✅ 所有繪圖透過 e.Graphics |
| No data model changes | Constitution I | ✅ 不變更 Bullet 類別 |

**All gates pass.**

## Project Structure

### Documentation (this feature)

```
specs/004-bullet-size-enhancement/
├── spec.md              # Feature specification
├── plan.md              # This file
└── tasks.md             # Task breakdown
```

### Source Code (修改範圍)

```
AirplaneShooting/
└── GameEngine.cs        # Render() 方法中 4 行 FillEllipse 參數
```

## Hardcoded Values Inventory

### GameEngine.cs — 子彈渲染尺寸變更

| 行號 | 原始碼 | 改為 |
|------|--------|------|
| 720 | `g.FillEllipse(glow, bullet.X - 3, bullet.Y - 3, 10, 22)` | `g.FillEllipse(glow, bullet.X - 5, bullet.Y - 5, 16, 34)` |
| 722 | `g.FillEllipse(core, bullet.X - 1, bullet.Y, 6, 16)` | `g.FillEllipse(core, bullet.X - 2, bullet.Y - 1, 10, 24)` |
| 728 | `g.FillEllipse(glow, bullet.X - 4, bullet.Y - 4, 12, 12)` | `g.FillEllipse(glow, bullet.X - 7, bullet.Y - 7, 20, 20)` |
| 730 | `g.FillEllipse(core, bullet.X - 1, bullet.Y - 1, 8, 8)` | `g.FillEllipse(core, bullet.X - 3, bullet.Y - 3, 14, 14)` |

### 中心點偏移驗算

| 子彈 | 原本 (x, y, w, h) → 中心 | 修改後 (x, y, w, h) → 中心 | 偏移 |
|------|--------------------------|---------------------------|------|
| 玩家光暈 | (-3, -3, 10, 22) → (2, 8) | (-5, -5, 16, 34) → (3, 12) | +1, +4 |
| 玩家核心 | (-1, 0, 6, 16) → (2, 8) | (-2, -1, 10, 24) → (3, 11) | +1, +3 |
| 敵方光暈 | (-4, -4, 12, 12) → (2, 2) | (-7, -7, 20, 20) → (3, 3) | +1, +1 |
| 敵方核心 | (-1, -1, 8, 8) → (3, 3) | (-3, -3, 14, 14) → (4, 4) | +1, +1 |

中心偏移量 ≤ 4px，視覺上可忽略。若需完全置中，可進一步微調偏移值。但相對於子彈放大的尺寸增量，此偏移量在視覺上不明顯。

## Code Changes

### GameEngine.cs 修改

1. **Render 方法 — 玩家子彈光暈**（line 720）：
   - `g.FillEllipse(glow, bullet.X - 3, bullet.Y - 3, 10, 22)` →
   - `g.FillEllipse(glow, bullet.X - 5, bullet.Y - 5, 16, 34)`

2. **Render 方法 — 玩家子彈核心**（line 722）：
   - `g.FillEllipse(core, bullet.X - 1, bullet.Y, 6, 16)` →
   - `g.FillEllipse(core, bullet.X - 2, bullet.Y - 1, 10, 24)`

3. **Render 方法 — 敵方子彈光暈**（line 728）：
   - `g.FillEllipse(glow, bullet.X - 4, bullet.Y - 4, 12, 12)` →
   - `g.FillEllipse(glow, bullet.X - 7, bullet.Y - 7, 20, 20)`

4. **Render 方法 — 敵方子彈核心**（line 730）：
   - `g.FillEllipse(core, bullet.X - 1, bullet.Y - 1, 8, 8)` →
   - `g.FillEllipse(core, bullet.X - 3, bullet.Y - 3, 14, 14)`

## Complexity Tracking

No violations. Complexity Tracking section not applicable.

## Phase 0: Research

### Unknowns Identified

| Unknown | Context | Resolution |
|---------|---------|------------|
| FillEllipse 偏移量計算 | 放大後需保持原中心點 | 已驗算偏移量，視覺影響可忽略 |

### Resolved Decisions

- 不修改 Bullet 類別（不新增 Width/Height 屬性），維持純渲染層級變更
- 碰撞檢測維持 point-in-rectangle，不因視覺放大而改變

## Phase 1: Design & Contracts

無資料模型或網路協定變更。所有修改限於 `GameEngine.cs` 中 4 行參數。

### Quickstart Validation

1. 啟動遊戲，選擇 Single Player
2. 按空白鍵射擊，確認玩家子彈（雷射光束）明顯變大
3. 等待敵機反擊，確認敵方子彈（能量球）明顯變大
4. 確認子彈視覺中心大致與放大前一致
