# Story 002: Nối UIKit Lose & Continue Popups (Screen - Lose Game & Final)

> **Epic**: Thiết kế lại UI Các Popup Game Flow
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-24
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/gameflow-popups-redesign/EPIC.md`, `Docs/design/gdd/game-concept.md`, Penpot `Screens/Screen - Lose Game`, `Screens/Screen - Lose Game Final`
**Requirement**: `AC-2`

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
- Code: `Assets/Modules/GameFlow/Scripts/Popups/Result/NoMovesPopup/`, `Assets/Modules/GameFlow/Scripts/Popups/Result/LosePopup/`, `Assets/Modules/GameFlow/Scripts/Popups/Result/ConfirmFailPopup/`, `Assets/Modules/GameFlow/Scripts/Popups/Result/RetryPopup/`
- Test: Play mode screenshot verification
- Data: N/A
- Scene / prefab: `Assets/Modules/GameFlow/Resources/GameFlow/Popups/NoMovesPopup.prefab`, `Assets/Modules/GameFlow/Resources/GameFlow/Popups/LosePopup.prefab`, `Assets/Modules/GameFlow/Resources/GameFlow/Popups/ConfirmFailPopup.prefab`, `Assets/Modules/GameFlow/Resources/GameFlow/Popups/RetryPopup.prefab`, `Assets/0 Projects/UIKit/Prefabs/Popups/Popup_Base_Styled.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Ad_CTA.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Primary_Green.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Danger_Red.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Secondary_Gray.prefab`

## Acceptance Criteria

*From `Docs/production/epics/gameflow-popups-redesign/EPIC.md`, scoped to this story:*

- [x] `NoMovesPopup.prefab` / `LosePopup.prefab` dùng `Popup_Base_Styled.prefab`, hiển thị rõ ràng 2 lựa chọn hồi sinh/thêm lượt bằng ad (`Button_Ad_CTA.prefab`) hoặc coin (`Button_Primary_Green.prefab`) và nút bỏ cuộc (`Button_Danger_Red.prefab` / `Button_Secondary_Gray.prefab`) khớp Penpot `Screen - Lose Game`.
- [x] `ConfirmFailPopup.prefab` và `RetryPopup.prefab` dùng `Popup_Base_Styled.prefab` cùng bộ nút UIKit chuẩn khớp Penpot `Screen - Lose Game Final`, giữ nguyên luồng Interstitial `LoseLevel` khi Give Up (đã chốt ở `ads-flow-and-placements`).
- [x] Các popup mở/đóng đúng animation, không chồng chéo và hiển thị cân đối trên `1080×2340`, `1080×1920`, `1536×2048` trong Play Mode.

## Implementation Notes

Bảo toàn toàn bộ luồng Ads đã tối ưu ở `ads-flow-and-placements` (không chèn Interstitial trước Rewarded `PlayOnContinue` tại `NoMovesPopup`, chỉ kích hoạt Interstitial `LoseLevel` khi người chơi Give Up tại `LosePopup`).

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 003: `InGameSettings.prefab` & `QuitPopup.prefab`.
- Story 004: `MoreLives.prefab`, `AdsConfirmPopup.prefab`, `RewardPopup.prefab`.

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: a screenshot of each screen touched, `Docs/production/qa/evidence/story-002-uikit-lose-continue-popups/01-lose-continue.png`, `02-lose-final.png`

**Evidence**: [x] Verified on `1080×2340` (`01-lose-continue.png`, `02-lose-final.png`); `Games.Modules.GameFlow.Tests` 19/19 PASS, `Games.Modules.Ads.Tests` 38/38 PASS, rules & compile PASS.

## Dependencies

- Depends on: Story 001
- Unlocks: None
