# Story 003: Kiểm tra Bố cục Ingame Đa Độ Phân Giải & Vùng Ống Nghiệm 3D

> **Epic**: Thiết kế lại UI Ingame
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-18
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/ingame-ui-redesign/EPIC.md`, `Docs/design/gdd/game-concept.md`, Penpot `Screens/Screen - Ingame`
**Requirement**: `AC-3`

**ADR Governing Implementation**: N/A — chưa có ADR cho Presentation UI
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none (no control manifest)
- Guardrails: none (no control manifest)

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/0 Projects/Scripts/Gameplay/InGameUI/InGameUIManager.cs`
- Test: Play mode multi-resolution screenshot verification
- Data: N/A
- Scene / prefab: `Assets/0 Projects/Prefabs/InGame/InGameCanvas.prefab`, `Assets/0 Projects/Scenes/Play.unity`

## Acceptance Criteria

*From `Docs/production/epics/ingame-ui-redesign/EPIC.md`, scoped to this story:*

- [x] Kiểm tra `InGameCanvas` trong Play Mode trên 3 độ phân giải: `1080×2340` (tall phone), `1080×1920` (16:9), và `1536×2048` (tablet).
- [x] Top bar (`Level Pill`, `SettingButton`) và Bottom bar (`BoosterButton`s) không đè/che khuất bất kỳ ống nghiệm 3D hay đường ray băng chuyền nào trong vùng chơi.
- [x] `unity-harness all` pass và lưu đủ 3 ảnh chụp chứng minh vào `Docs/production/qa/evidence/story-003-ingame-multi-res-layout/`.

## Implementation Notes

Điều chỉnh `SafeArea`, anchor/offset của `Top` và `Bottom` trong `InGameCanvas.prefab` nếu phát hiện tràn hoặc che khuất ống nghiệm ở `1080×1920` hoặc `1536×2048`.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 001 & Story 002: Nối từng cụm Top bar và Booster bar.

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: a screenshot of each screen touched, `Docs/production/qa/evidence/story-003-ingame-multi-res-layout/01-1080x2340.png`, `02-1080x1920.png`, `03-1536x2048.png`

**Evidence**: [x] [01-1080x2340.png](../../qa/evidence/story-003-ingame-multi-res-layout/01-1080x2340.png), [02-1080x1920.png](../../qa/evidence/story-003-ingame-multi-res-layout/02-1080x1920.png), [03-1536x2048.png](../../qa/evidence/story-003-ingame-multi-res-layout/03-1536x2048.png)

## Dependencies

- Depends on: Story 002 must be Complete
- Unlocks: None
