# Story 005: Nối UIKit Screen - Daily Reward & Daily Tasks Popups

> **Epic**: Thiết kế lại UI Outgame & LiveOps theo Penpot UIKit
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-24
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/outgame-ui-redesign/EPIC.md`, `Docs/design/gdd/game-concept.md`, Penpot `Screens/Screen - Daily Reward Popup`, `Screens/Screen - Daily Tasks Popup`
**Requirement**: `AC-5`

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
- Code: `Assets/Modules/DailyReward/Scripts/`, `Assets/Modules/DailyTasks/Scripts/`
- Test: Play mode screenshot verification
- Data: `Assets/Modules/DailyReward/Resources/DailyReward/DailyRewardConfig.asset`, `Assets/Modules/DailyTasks/Resources/DailyTasks/DailyTasksConfig.asset`
- Scene / prefab: `Assets/Modules/DailyReward/Resources/DailyReward/DailyRewardPopup.prefab`, `Assets/Modules/DailyReward/Resources/DailyReward/DailyRewardButton.prefab`, `Assets/Modules/DailyTasks/Resources/DailyTasks/DailyTasksPopup.prefab`, `Assets/Modules/DailyTasks/Resources/DailyTasks/DailyTasksButton.prefab`, `Assets/0 Projects/UIKit/Prefabs/Popups/Popup_Base_Styled.prefab`, `Assets/0 Projects/UIKit/Prefabs/Cards/Card_Daily_Reward_Slot.prefab`, `Assets/0 Projects/UIKit/Prefabs/Cards/Card_Daily_Reward_Slot_Day7.prefab`, `Assets/0 Projects/UIKit/Prefabs/Cards/Card_Daily_Task_Row.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Button_Ad_CTA.prefab`

## Acceptance Criteria

*From `Docs/production/epics/outgame-ui-redesign/EPIC.md`, scoped to this story:*

- [x] `DailyRewardPopup.prefab` dùng `Popup_Base_Styled.prefab`, 6 ô ngày 1–6 dùng `Card_Daily_Reward_Slot.prefab`, ô ngày 7 dùng `Card_Daily_Reward_Slot_Day7.prefab` và nút nhận thưởng x2 ad dùng `Button_Ad_CTA.prefab`, giữ nguyên trạng thái Claimed / Today / Locked.
- [x] `DailyTasksPopup.prefab` dùng `Popup_Base_Styled.prefab`, từng dòng nhiệm vụ dùng `Card_Daily_Task_Row.prefab` (kèm thanh tiến độ, nút Claim / xem ad) và hoạt động đúng với `DailyTasksConfig.asset`.
- [x] Cả 2 popup mở/đóng mượt từ nút ngoài Home và hiển thị khớp Penpot trên `1080×2340`, `1080×1920`, `1536×2048` trong Play Mode.

## Implementation Notes

Giữ nguyên liên kết nested prefab UIKit cho các card và nút `Button_Ad_CTA.prefab`. Kiểm tra kỹ phần thưởng x2 ad ở `DailyRewardPopup` và nhiệm vụ xem ad ở `DailyTasksPopup` (đã thêm ở epic `ads-flow-and-placements`) không bị mất tham chiếu khi thay layout.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Các popup trong luồng chơi cốt lõi (Win/Lose/Pause/Lives/Booster) thuộc epic `gameflow-popups-redesign`.

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: a screenshot of each screen touched, `Docs/production/qa/evidence/story-005-uikit-daily-liveops-popups/01-daily-reward.png`, `02-daily-tasks.png`

**Evidence**: [x] Verified in Play Mode (`01-daily-reward.png`, `02-daily-tasks.png`); `unity-harness all` PASS (539/539 EditMode tests pass, `Games.Modules.DailyReward.Tests` 28/28, `Games.Modules.DailyTasks.Tests` 24/24).

## Dependencies

- Depends on: Story 002
- Unlocks: None
