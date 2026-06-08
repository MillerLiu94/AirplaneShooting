# Implementation Plan: 提升玩家射速

**Branch**: `005-faster-fire-rate` | **Date**: 2026-06-07 | **Spec**: specs/005-faster-fire-rate/spec.md

**Input**: Feature specification from `specs/005-faster-fire-rate/spec.md`

## Summary

將 `GameEngine.cs` 中的 `ShootCooldownTime` 常數從 `0.3f` 降低，提升玩家射擊頻率。

## Technical Context

**Language/Version**: C# with .NET Framework 4.7.2 (Windows Forms)

**Primary Dependencies**: N/A

**Storage**: N/A

**Testing**: 手動測試 — 進入遊戲按住空白鍵確認射速提升

**Target Platform**: Windows desktop (x86/x64)

**Project Type**: Desktop game application (WinForms)

**Constraints**:
- 僅修改 `GameEngine.cs` 單一檔案、單一行

**Scale/Scope**: 一行常數值變更

## Constitution Check

| Gate | Source | Compliance |
|------|--------|------------|
| No data model changes | Constitution I | ✅ 不變更任何資料模型 |

**All gates pass.**

## Hardcoded Values Inventory

| 行號 | 原始碼 | 改為 |
|------|--------|------|
| 55 | `private const float ShootCooldownTime = 0.3f` | `private const float ShootCooldownTime = 0.15f` |

## Code Changes

### GameEngine.cs 修改

1. **常數定義**（line 55）：
   - `private const float ShootCooldownTime = 0.3f` →
   - `private const float ShootCooldownTime = 0.15f`（待確認最終數值）

## Complexity Tracking

No violations. Complexity Tracking section not applicable.

## Phase 0: Research

無未知項目。

## Phase 1: Design & Contracts

無資料模型或網路協定變更。一處常數修改。

### Quickstart Validation

1. 啟動遊戲，選擇 Single Player
2. 按住空白鍵連續射擊，確認射速明顯提升
