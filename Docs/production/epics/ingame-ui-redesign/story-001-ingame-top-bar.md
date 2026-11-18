# Story 001: Nối UIKit Top Bar Ingame (Level Pill & Settings Button)

> **Epic**: Thiết kế lại UI Ingame
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-18
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/ingame-ui-redesign/EPIC.md`, `Docs/design/gdd/game-concept.md`, Penpot `Screens/Screen - Ingame`
**Requirement**: `AC-1`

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
- Test: Play mode screenshot verification
- Data: N/A
- Scene / prefab: `Assets/0 Projects/Prefabs/InGame/InGameCanvas.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Icon_Settings.prefab`

## Acceptance Criteria

*From `Docs/production/epics/ingame-ui-redesign/EPIC.md`, scoped to this story:*

- [x] `InGameCanvas/SafeArea/Main/Top/MainContent/SettingButton` sử dụng nested prefab `Button_Icon_Settings.prefab` (`120×120` hoặc `120×123`), giữ nguyên listener mở `InGameSettings` từ `InGameUIManager`.
- [x] Level Pill (`onLevelPanel` và `offLevelPanel/Normal`, `Hard`, `SuperHard`) dùng sprite 9-slice `ListFrame04_Demo_f_Blue` / `ListFrame04_Demo_f_Yellow` (`300×110`), căn góc trên trái theo Penpot `Screen - Ingame`, text dùng `LilitaOne-Regular SDF` + material outline (`#0F172A` hoặc `#0A2A5E`) hiển thị đúng `Lv. {level}`.
- [x] Ảnh chụp Play Mode ở `1080×2340` xác nhận Top Bar rõ ràng, không cắt chữ, nút Settings bấm mở được popup cài đặt.

## Implementation Notes

Nối trực tiếp `Button_Icon_Settings.prefab` vào slot `SettingButton` của `InGameCanvas.prefab` và gán lại `InGameUIManager.settingButton` + `levelText` references. Kiểm tra `UiLightViewGate` trên `MainContent` để cả `onLevelPanel` và `offLevelPanel` đồng nhất vị trí góc trên trái.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 002: Thanh booster ở `SafeArea/Bottom` và `BoosterButton.prefab`.
- Story 003: Kiểm tra đa độ phân giải `1080×1920`, `1536×2048` và vùng ống nghiệm 3D.

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: a screenshot of each screen touched, `Docs/production/qa/evidence/story-001-ingame-top-bar/01-ingame-top-bar.png`

**Evidence**: [x] [01-ingame-top-bar.png](../../qa/evidence/story-001-ingame-top-bar/01-ingame-top-bar.png)

## Dependencies

- Depends on: None
- Unlocks: Story 002
