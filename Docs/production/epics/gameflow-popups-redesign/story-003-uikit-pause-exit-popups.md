# Story 003: Nối UIKit Pause & Confirm Exit Popups (Settings & Confirm Exit)

> **Epic**: Thiết kế lại UI Các Popup Game Flow
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-24
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/gameflow-popups-redesign/EPIC.md`, `Docs/design/gdd/game-concept.md`, Penpot `Screens/Screen - Settings Popup`, `Screens/Screen - Confirm Exit`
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
- Code: `Assets/Modules/GameFlow/Scripts/Popups/Result/InGameSetting/` (`InGameSettingsPopup.cs`, `SettingsControlSet.cs`), `Assets/Modules/GameFlow/Scripts/Popups/Result/QuitPopup/QuitPopup.cs`
- Test: Play mode screenshot verification
- Data: N/A
- Scene / prefab: `Assets/Modules/GameFlow/Resources/GameFlow/Popups/InGameSettings.prefab`, `Assets/Modules/GameFlow/Resources/GameFlow/Popups/QuitPopup.prefab`, `Assets/0 Projects/UIKit/Prefabs/Popups/Popup_Base_Styled.prefab`, `Assets/0 Projects/UIKit/Prefabs/Controls/Control_Setting_Row.prefab`, `Assets/0 Projects/UIKit/Prefabs/Controls/Control_Toggle.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Primary_Green.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Danger_Red.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Secondary_Gray.prefab`

## Acceptance Criteria

*From `Docs/production/epics/gameflow-popups-redesign/EPIC.md`, scoped to this story:*

- [x] `InGameSettings.prefab` dùng `Popup_Base_Styled.prefab`, các dòng cài đặt âm thanh/nhạc/rung dùng `Control_Setting_Row.prefab` + `Control_Toggle.prefab`, nút `Continue`/`Resume` và `Home`/`Quit` dùng nút UIKit chuẩn khớp Penpot `Screen - Settings Popup`.
- [x] `QuitPopup.prefab` dùng `Popup_Base_Styled.prefab`, nút xác nhận thoát (`Button_Danger_Red.prefab`) và hủy bỏ (`Button_Primary_Green.prefab` / `Button_Secondary_Gray.prefab`) khớp Penpot `Screen - Confirm Exit`, đảm bảo thoát về Home an toàn và không kích hoạt Interstitial `ResumeLevel`.
- [x] Cả 2 popup mở từ nút Settings Ingame, đóng/mở mượt và hiển thị cân đối trên `1080×2340`, `1080×1920`, `1536×2048` trong Play Mode.

## Implementation Notes

Tận dụng cấu trúc `SettingToggle` đã hỗ trợ `onState`/`offState` từ `outgame-ui-redesign` nếu phù hợp cho `SettingsControlSet`. Giữ nguyên quy tắc không gọi Interstitial `ResumeLevel` khi đóng Pause Popup (theo `ads-flow-and-placements`).

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- `Settings.prefab` Outgame (đã xử lý ở `outgame-ui-redesign` Story 003).
- Story 004: `MoreLives.prefab`, `AdsConfirmPopup.prefab`, `RewardPopup.prefab`.

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: a screenshot of each screen touched, `Docs/production/qa/evidence/story-003-uikit-pause-exit-popups/01-ingame-settings.png`, `02-confirm-exit.png`

**Evidence**: [x] Verified in Play Mode on `1080×2340`, `1080×1920`, `1536×2048` (`01-ingame-settings.png`, `02-confirm-exit.png`); rules & compile PASS, `Games.Modules.GameFlow.Tests` 19/19 PASS.

## Dependencies

- Depends on: Story 001
- Unlocks: None
