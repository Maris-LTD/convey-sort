# Story 001: Nối UIKit Victory Popup (Screen - Win Game)

> **Epic**: Thiết kế lại UI Các Popup Game Flow
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-24
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/gameflow-popups-redesign/EPIC.md`, `Docs/design/gdd/game-concept.md`, Penpot `Screens/Screen - Win Game`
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
- Code: `Assets/Modules/GameFlow/Scripts/Popups/Result/WinPopup/` (`WinPopup.cs`, `NewWinPopup.cs`, `NewFeatureBar.cs`), `Assets/Modules/GameFlow/Scripts/Popups/Common/NewFeaturePopup/NewFeaturePopup.cs`
- Test: Play mode screenshot verification
- Data: N/A
- Scene / prefab: `Assets/Modules/GameFlow/Resources/GameFlow/Popups/WinPopup.prefab`, `Assets/Modules/GameFlow/Resources/GameFlow/Popups/NewWinPopup.prefab`, `Assets/Modules/GameFlow/Resources/GameFlow/Popups/NewFeaturePopup.prefab`, `Assets/0 Projects/UIKit/Prefabs/Popups/Popup_Base_Styled.prefab`, `Assets/0 Projects/UIKit/Prefabs/Controls/Progress_Feature_Bar.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Primary_Green.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Ad_CTA.prefab`, `Assets/0 Projects/UIKit/Prefabs/HUD/HUD_Resource_Coin.prefab`

## Acceptance Criteria

*From `Docs/production/epics/gameflow-popups-redesign/EPIC.md`, scoped to this story:*

- [x] `WinPopup.prefab` / `NewWinPopup.prefab` dùng `Popup_Base_Styled.prefab` làm khung nền, hiển thị tiêu đề chúc mừng, phần thưởng sao/coin (`HUD_Resource_Coin.prefab`), nút `Next Level` (`Button_Primary_Green.prefab`) và nút nhân thưởng ad (`Button_Ad_CTA.prefab`) khớp Penpot `Screen - Win Game`.
- [x] Thanh tiến trình mở khóa tính năng mới trong `NewWinPopup.prefab` / `NewFeaturePopup.prefab` dùng nested prefab `Progress_Feature_Bar.prefab`, cập nhật đúng phần trăm và animation tăng tiến độ.
- [x] Bấm `Next Level` chuyển sang màn tiếp theo mượt mà, không chặn luồng game hay lỗi console trên `1080×2340`, `1080×1920`, `1536×2048` trong Play Mode.

## Implementation Notes

Giữ liên kết nested prefab UIKit cho các component gắn vào `WinPopup.prefab` và `NewWinPopup.prefab`. Đảm bảo các serialized field của `WinPopup.cs`, `NewWinPopup.cs`, `NewFeatureBar.cs` được gán lại đầy đủ để hiệu ứng coin/sao và `AdsGroupDetector` chạy đúng.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 002: Các popup Lose / NoMoves / Continue / Retry.
- Story 003: Pause (`InGameSettings`) & Confirm Exit (`QuitPopup`).

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: a screenshot of each screen touched, `Docs/production/qa/evidence/story-001-uikit-victory-popup/01-win-popup.png`

**Evidence**: [x] Verified in Play Mode on `1080×2340`, `1080×1920`, `1536×2048` (`01-win-popup.png`); `Games.Modules.GameFlow.Tests` 19/19 PASS.

## Dependencies

- Depends on: None
- Unlocks: Story 002, Story 003, Story 004
