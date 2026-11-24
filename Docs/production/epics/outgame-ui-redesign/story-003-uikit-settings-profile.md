# Story 003: Nối UIKit Screen - Settings & Profile

> **Epic**: Thiết kế lại UI Outgame & LiveOps theo Penpot UIKit
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-24
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/outgame-ui-redesign/EPIC.md`, `Docs/design/gdd/game-concept.md`, Penpot `Screens/Screen - Settings`, `Screens/Screen - Profile`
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
- Code: `Assets/Modules/GameFlow/Scripts/` (popup Settings, Info, EditInfo)
- Test: Play mode screenshot verification
- Data: N/A
- Scene / prefab: `Assets/Modules/GameFlow/Resources/GameFlow/Popups/Settings.prefab`, `Assets/Modules/GameFlow/Resources/GameFlow/Popups/InfoPopup.prefab`, `Assets/Modules/GameFlow/Resources/GameFlow/Popups/EditInfoPopup.prefab`, `Assets/0 Projects/UIKit/Prefabs/Popups/Popup_Base_Styled.prefab`, `Assets/0 Projects/UIKit/Prefabs/Controls/Control_Setting_Row.prefab`, `Assets/0 Projects/UIKit/Prefabs/Controls/Control_Toggle.prefab`, `Assets/0 Projects/UIKit/Prefabs/HUD/HUD_Avatar_Frame.prefab`, `Assets/0 Projects/UIKit/Prefabs/Controls/Control_Input_Field.prefab`

## Acceptance Criteria

*From `Docs/production/epics/outgame-ui-redesign/EPIC.md`, scoped to this story:*

- [x] `Settings.prefab` dùng `Popup_Base_Styled.prefab` làm khung nền, các dòng tùy chọn (Sound, Music, Vibration/Haptic...) dùng `Control_Setting_Row.prefab` và `Control_Toggle.prefab`, giữ nguyên logic lưu trạng thái bật/tắt.
- [x] `InfoPopup.prefab` / `EditInfoPopup.prefab` dùng `Popup_Base_Styled.prefab`, `HUD_Avatar_Frame.prefab` và `Control_Input_Field.prefab`, cho phép đổi tên/avatar người chơi bình thường.
- [x] Cả `Screen - Settings` và `Screen - Profile` hiển thị khớp Penpot, không tràn chữ hay lỗi anchor trên `1080×2340`, `1080×1920`, `1536×2048` trong Play Mode.

## Implementation Notes

Giữ liên kết nested prefab UIKit và mapping đầy đủ các serialized field của script popup trong `Assets/Modules/GameFlow/`. Không làm hỏng nút đóng (`Button_Icon_Close`) và luồng mở `EditInfoPopup` từ `InfoPopup` hoặc Home HUD.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- `InGameSettings.prefab` (thuộc epic `gameflow-popups-redesign`).
- Story 004: Màn hình Leaderboard.

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: a screenshot of each screen touched, `Docs/production/qa/evidence/story-003-uikit-settings-profile/01-settings.png`, `02-profile.png`

**Evidence**: [x] Verified in Play Mode (`01-settings.png`, `02-profile.png`, `03-edit-profile.png`); `unity-harness all`: rules PASS, compile PASS, `Games.Modules.GameFlow.Tests` 19/19 PASS (4 pre-existing failures in `Assembly-CSharp-Editor` `RemainingBoostersIntegrationTests`).

## Dependencies

- Depends on: Story 002
- Unlocks: None
