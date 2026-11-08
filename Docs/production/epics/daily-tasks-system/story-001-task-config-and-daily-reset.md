# Story 001: Danh sách nhiệm vụ hàng ngày, trạng thái điểm năng động & tự động reset qua ngày

> **Epic**: Tính năng Daily Tasks (Nhiệm vụ hàng ngày)
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 1–2 ngày
> **Last Updated**: 2026-11-08
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` + `Docs/production/epics/daily-tasks-system/EPIC.md`
**Requirement**: AC-1 và AC-4 (danh sách 3-5 nhiệm vụ hàng ngày phong phú, tự động reset danh sách nhiệm vụ và tiến độ sang ngày mới của EPIC.md)

**ADR Governing Implementation**: N/A — epic chưa có ADR nào
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: none

**Engine**: Unity 6000.3.11f1 | **Risk**: HIGH
**Engine Notes**: none (chỉ dùng DateTime, PlayerPrefs/JSON qua `IModuleSaveStore`)

**Unity hints**:
- Code: `Assets/Modules/DailyTasks/Scripts/` (`Games.Modules.DailyTasks`)
- Test: `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksCycleTests.cs` (asmdef `Games.Modules.DailyTasks.Tests`)
- Data: `DailyTasksConfig` ScriptableObject (`startAtLevel`, `tasks`, `chestMilestones`)
- Scene / prefab: none

## Acceptance Criteria

*Từ AC-1 và AC-4 của EPIC.md, phạm vi story này:*

- [x] Cấu hình `DailyTasksConfig` chứa danh sách 3–5 nhiệm vụ hàng ngày (mỗi nhiệm vụ có `taskId`, `taskType` như `WinLevels`, `UseBoosters`, `SortBalls`, `targetProgress`, `activityPoints`, `reward`) và danh sách các mốc rương quà ngày (`chestMilestones` theo ngưỡng điểm năng động).
- [x] Khởi tạo và đọc trạng thái nhiệm vụ hàng ngày (`Locked`/`InProgress`, `Claimable`, `Claimed`) và trạng thái các rương năng động (`Locked`, `Claimable`, `Claimed`) từ `IModuleSaveStore`.
- [x] Tự động reset toàn bộ tiến độ nhiệm vụ, trạng thái nhận thưởng nhiệm vụ, điểm năng động tích lũy và trạng thái rương về 0 khi bước sang ngày lịch local mới (`DateTime.UtcNow.ToLocalTime().Date`).
- [x] Chống lùi đồng hồ hệ thống: khi giờ máy lùi về trước `lastResetUtcTicks`, giữ nguyên tiến độ và trạng thái đã nhận trong ngày, không reset hay mở lại phần thưởng đã claim.
- [x] `DailyTasksCycleTests` chạy và pass trong `unity-harness all` (assembly `Games.Modules.DailyTasks.Tests` được khai báo trong `testAssemblies` của `.unity-harness/config.json`).

## Implementation Notes

Tạo module mới `Assets/Modules/DailyTasks/` với asmdef `Games.Modules.DailyTasks` (tham chiếu `Games.Core`, `Electron.Eject`, `UnityEngine.UI`, `Unity.TextMeshPro`, `DOTween.Modules`, `UniTask`) và test asmdef `Games.Modules.DailyTasks.Tests` tương tự `Games.Modules.DailyReward`.

Thiết kế `IDailyTasksController` / `DailyTasksController` là class C# thuần (inject `DailyTasksConfig`, `IModuleSaveStore`, `Func<DateTime> nowUtc`, `IRewardGranter`). Ngày lịch tính theo giờ LOCAL của máy (`DateTime.SpecifyKind(_nowUtc(), DateTimeKind.Utc).ToLocalTime().Date`). Mỗi thao tác đọc/ghi kiểm tra `EnsureCurrentDay()` để tự động reset `DailyTasksSaveData` nếu qua ngày lịch local mới.

Ghi chú kỹ thuật bắt buộc: thêm `Games.Modules.DailyTasks.Tests` vào `testAssemblies` trong `.unity-harness/config.json`. Tuân thủ harness rules: file ≤ 250 dòng, không comment, không `Debug.Log`.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 002: Lắng nghe Gameplay Events tự động tăng tiến độ và trao quà qua `IRewardGranter`.
- Story 003: Popup UI danh sách nhiệm vụ và thanh tiến độ rương thưởng.
- Story 004: Nút Daily Tasks trên Home và đăng ký `DailyTasksModule` vào `ModuleInstaller`.

## QA Test Cases

*N/A — no qa-lead specs at this review mode (lean); implement against the Acceptance Criteria above.*

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksCycleTests.cs`, passing in `unity-harness tests`

**Evidence**: [x] `DailyTasksCycleTests` (5/5 tests passed in `unity-harness tests` / `unity-harness all`)
- `NewPlayer_InitializesToday_TasksInProgressOrLocked_ChestsLocked` (Passed)
- `ReadStates_FromSaveStore_ReflectsClaimableAndClaimed` (Passed)
- `NextLocalDay_AutomaticallyResetsProgressPointsAndChests` (Passed)
- `ClockMovedBackwards_RetainsProgressAndClaimedStates` (Passed)
- `SameLocalDay_DifferentHours_DoesNotReset` (Passed)

## Dependencies

- Depends on: None
- Unlocks: Story 002, Story 003, Story 004
