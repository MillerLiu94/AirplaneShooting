# Requirements Checklist: 美術優化 (Visual Art Improvement)

**Purpose**: Verify all visual requirements from spec.md are met
**Created**: 2026-06-07
**Feature**: specs/002-art-improvement/spec.md

## Player Airplane (US1)

- [ ] FR-001: Player drawn with FillPolygon (triangle fuselage), not FillRectangle
- [ ] FR-002: Engine flame animation visible at aircraft tail
- [ ] FR-003: Muzzle flash appears briefly on shoot
- [ ] P1 color = `#00FF88` (fluorescent green)
- [ ] P2 color = `#00D4FF` (fluorescent cyan)

## Enemy Shapes (US2)

- [ ] FR-004: Scout = diamond (4-point FillPolygon)
- [ ] FR-005: Fighter = hexagon (6-point FillPolygon)
- [ ] FR-006: Tank = octagon (8-point FillPolygon)
- [ ] Scout color = `#FF3366`
- [ ] Fighter color = `#CC44FF`
- [ ] Tank color = `#8800AA`
- [ ] FR-007: HP bar has 1px white border, color changes by ratio (green/yellow/red)

## Bullets & Explosions (US3)

- [ ] FR-008: Player bullet = elongated ellipse + outer glow
- [ ] FR-009: Enemy bullet = filled circle + outer glow
- [ ] Player bullet color = `#00FFCC`
- [ ] Enemy bullet color = `#FF4477`
- [ ] FR-010: Explosion has 3+ layers (white core, orange mid, red outer)

## Background & HUD (US3)

- [ ] FR-011: Two star layers with parallax (large fast, small slow)
- [ ] FR-012: HUD has semi-transparent dark navy panel (`#0C122A` + α=170)
- [ ] HUD shows score, lives (as icons), wave, FPS

## 60-30-10 UI配色 (Phase 5)

- [ ] 60% 主色 `#0A0A22` 套用於所有背景面板
- [ ] 30% 次要色 `#0F1429` + α=170 套用於 HUD 面板與按鈕背景
- [ ] 10% 強調色 `#00D4FF` 套用於標題、邊框、分隔線、分數、波數
- [ ] 輔助強調 `#00FF88` 套用於高分數值
- [ ] 文字色 `#C0C8D8` 套用於一般標籤
- [ ] 遊戲物體配色保留不變

## Constitution Constraints

- [ ] FR-013: All drawing via e.Graphics only
- [ ] No external images or sprite files used
- [ ] DoubleBuffered Panel remains enabled
- [ ] GameEngine.Update() logic unchanged
