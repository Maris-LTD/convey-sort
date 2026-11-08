# Story 002: Task Tracker cập nhật tiến độ từ Gameplay Events & nhận thưởng nhiệm vụ/rương

> **Epic**: Tính năng Daily Tasks (Nhiệm vụ hàng ngày)
> **Status**: Complete
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: 1–2 ngày
> **Last Updated**: 2026-11-08
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` + `Docs/production/epics/daily-tasks-system/EPIC.md`
**Requirement**: AC-2 (hệ thống Task Tracker tự động cập nhật tiến độ khi người chơi hoàn thành hành động tương ứng và nhận thưởng nhiệm vụ/rương của EPIC.md)

**ADR Governing Implementation**: N/A — epic chưa có ADR nào
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: none

**Engine**: Unity 6000.3.11f1 | **Risk**: HIGH
**Engine Notes**: none (`IEventBus`, `IRewardGranter`, `IModuleSaveStore` đã có trong `Games.Core`)

**Unity hints**:
- Code: `Assets/Modules/DailyTasks/Scripts/` và relay event trong `Assets/0 Projects/Scripts/Adapter/GameEventRelay.cs` (nếu cần bridge event từ `BallSort.Gameplay.Events` sang `Games.Core.Events`)
- Test: `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksTrackerAndClaimTests.cs` (asmdef `Games.Modules.DailyTasks.Tests`)
- Data: `DailyTasksConfig` (`tasks`, `chestMilestones`)
- Scene / prefab: none

## Acceptance Criteria

*Từ AC-2 của EPIC.md, phạm vi story này:*

- [x] Task Tracker lắng nghe các hành động gameplay tương ứng (vượt level `WinLevels`, dùng booster `UseBoosters`, phân loại bóng/hoàn thành ống `SortBalls`), tự động cộng tiến độ cho các nhiệm vụ cùng loại trong ngày (clamp ở `targetProgress`) và persist vào `IModuleSaveStore`.
- [x] Khi nhiệm vụ đạt đủ `targetProgress`, `TryClaimTask(taskIndex)` cộng điểm năng động (`activityPoints`) của nhiệm vụ đó, mark claimed + save TRƯỚC khi gọi `IRewardGranter.GrantAll(rewards, DailyTasksIds.Source)` đúng 1 lần; gọi claim lần 2 hoặc khi chưa đủ tiến độ trả `false` và không grant trùng.
- [x] Khi tổng điểm năng động trong ngày đạt ngưỡng của mốc rương (`chestMilestone.requiredPoints`), `TryClaimChest(chestIndex)` mark claimed + save TRƯỚC khi gọi `IRewardGranter.GrantAll` đúng 1 lần; bọc `try/catch` khi grant để không văng exception lên UI.
- [x] `DailyTasksTrackerAndClaimTests` chạy và pass trong `unity-harness all`.

## Implementation Notes

Vì `Games.Modules.DailyTasks` chỉ tham chiếu `Games.Core` (không tham chiếu `Assembly-CSharp`), các sự kiện từ gameplay (`BoosterConsumedEvent`, `HolderCompletedEvent` hoặc `MoverArrivedInHolderEvent`) nếu chưa có trong `Games.Core.Events` thì định nghĩa event nhẹ trong `Games.Core.Events` và forward từ `GameEventRelay.cs` (hoặc sub trực tiếp `LevelCompletedEvent` vốn đã có trong `Games.Core.Events`).

Trong `TryClaimTask` và `TryClaimChest`: luôn `Load()` lại từ `IModuleSaveStore`, kiểm tra qua ngày (`EnsureCurrentDay()`), cập nhật trạng thái claimed + cộng điểm năng động + `Save()` trước khi gọi `_granter?.GrantAll(...)` bên trong khối `try/catch` (theo đúng mẫu an toàn của `DailyRewardController.TryClaim`).

Tuân thủ harness rules: file ≤ 250 dòng, không comment, không `Debug.Log`.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 001: Cấu hình nhiệm vụ và logic reset qua ngày lịch local.
- Story 003: Popup UI danh sách nhiệm vụ và thanh tiến độ rương thưởng.
- Story 004: Nút Daily Tasks trên Home và mount vào `ModuleInstaller`.

## QA Test Cases

*N/A — no qa-lead specs at this review mode (lean); implement against the Acceptance Criteria above.*

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksTrackerAndClaimTests.cs`, passing in `unity-harness tests`

**Evidence**: [x] `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksTrackerAndClaimTests.cs` (6 tests pass, toàn bộ `Games.Modules.DailyTasks.Tests` 11/11 pass trong `unity-harness all`).

## Dependencies

- Depends on: Story 001 must be Complete
- Unlocks: Story 003, Story 004
