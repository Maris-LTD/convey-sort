# Story 004: Nối UIKit Lives, Booster & Watch Ad Coins Popups

> **Epic**: Thiết kế lại UI Các Popup Game Flow
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-24
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/gameflow-popups-redesign/EPIC.md`, `Docs/design/gdd/game-concept.md`, Penpot `Screens/Screen - Lives Popup`, `Screens/Screen - Out of Lives`, `Screens/Screen - Booster Popup`, `Screens/Screen - Watch Ad Coins`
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
- Code: `Assets/Modules/GameFlow/Scripts/Popups/Result/MoreLives/MoreLivesPopup.cs`, `Assets/Modules/GameFlow/Scripts/Popups/Result/AdsConfirmPopup/AdsConfirmPopup.cs`, `Assets/Modules/GameFlow/Scripts/Popups/Common/Reward/RewardPopup.cs`
- Test: Play mode screenshot verification
- Data: N/A
- Scene / prefab: `Assets/Modules/GameFlow/Resources/GameFlow/Popups/MoreLives.prefab`, `Assets/Modules/GameFlow/Resources/GameFlow/Popups/AdsConfirmPopup.prefab`, `Assets/Modules/GameFlow/Resources/GameFlow/Popups/RewardPopup.prefab`, `Assets/0 Projects/UIKit/Prefabs/Popups/Popup_Base_Styled.prefab`, `Assets/0 Projects/UIKit/Prefabs/HUD/HUD_Lives.prefab`, `Assets/0 Projects/UIKit/Prefabs/HUD/HUD_Resource_Coin.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Ad_CTA.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Primary_Yellow.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Primary_Blue.prefab`

## Acceptance Criteria

*From `Docs/production/epics/gameflow-popups-redesign/EPIC.md`, scoped to this story:*

- [x] `MoreLives.prefab` dùng `Popup_Base_Styled.prefab`, `HUD_Lives.prefab`, nút mua mạng bằng coin và nút xem ad hồi mạng (`Button_Ad_CTA.prefab`) khớp Penpot `Screen - Lives Popup` & `Screen - Out of Lives`.
- [x] `AdsConfirmPopup.prefab` và `RewardPopup.prefab` dùng `Popup_Base_Styled.prefab`, `HUD_Resource_Coin.prefab` và các nút CTA UIKit (`Button_Ad_CTA.prefab`, `Button_Primary_Yellow.prefab` / `Button_Primary_Blue.prefab`) khớp Penpot `Screen - Booster Popup` & `Screen - Watch Ad Coins`.
- [x] Toàn bộ 3 popup mở/đóng đúng luồng, không lỗi console và hiển thị cân đối trên `1080×2340`, `1080×1920`, `1536×2048` trong Play Mode.

## Implementation Notes

Giữ liên kết nested prefab UIKit và bảo toàn callback nhận thưởng ad / trừ coin của `MoreLivesPopup`, `AdsConfirmPopup`, `RewardPopup`. Kiểm tra Floating Ad Chest trên Home (nếu mở `RewardPopup` / `AdsConfirmPopup`) hoạt động trơn tru.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- `DailyRewardPopup.prefab` & `DailyTasksPopup.prefab` (đã xử lý ở `outgame-ui-redesign` Story 005).

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: a screenshot of each screen touched, `Docs/production/qa/evidence/story-004-uikit-lives-booster-ad-popups/01-more-lives.png`, `02-booster-ad-popup.png`

**Evidence**: [x] Verified in Play Mode on `1080×2340`, `1080×1920`, `1536×2048` (`01-more-lives.png`, `02-booster-ad-popup.png`, `02-ads-confirm.png`); rules & compile PASS, `Games.Modules.GameFlow.Tests` 19/19 PASS.

## Dependencies

- Depends on: Story 001
- Unlocks: None
