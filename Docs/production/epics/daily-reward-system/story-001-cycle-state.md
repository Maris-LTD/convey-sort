# Story 001: Chu kỳ 7 ngày & trạng thái theo ngày lịch

> **Epic**: Tính năng Daily Reward (Điểm danh hàng ngày)
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 1–2 ngày
> **Last Updated**: 2026-11-08
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` + `Docs/production/epics/daily-reward-system/EPIC.md`
**Requirement**: AC-2 (logic DateTime kiểm tra trạng thái qua ngày của EPIC.md)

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
- Code: `Assets/Modules/DailyReward/Scripts/`
- Test: `Assets/Modules/DailyReward/Tests/Editor/DailyRewardCycleTests.cs` (asmdef `Games.Modules.DailyReward.Tests`)
- Data: `DailyRewardConfig` ScriptableObject (`cycleDays`, `startAtLevel`, `rewards`)
- Scene / prefab: none

## Acceptance Criteria

*Từ AC-2 của EPIC.md, phạm vi story này:*

- [x] Người chơi mới (chưa có save): ngày 1 của chu kỳ claimable, ngày 2–7 locked.
- [x] Sau khi claim, trong cùng ngày lịch local: trạng thái hôm nay là claimed, claim trả `false` và `claimedDays` không tăng.
- [x] Sang ngày lịch local kế tiếp: ngày kế tiếp claimable; sau 7/7 ngày đã nhận, lần claim kế reset chu kỳ về ngày 1 (`claimedDays` về 0, `cycleStartUtcTicks` mới).
- [x] Đồng hồ máy lùi về trước `lastClaimUtcTicks`: coi như đã nhận hôm nay, không mở lại ngày đã claim.
- [x] `DailyRewardCycleTests` chạy và pass trong `unity-harness all` (assembly `Games.Modules.DailyReward.Tests` có trong `testAssemblies`).

## Implementation Notes

Mở rộng `IDailyRewardController` / `DailyRewardController` thành logic thuần (không MonoBehaviour): `GetCycleDays()`, `GetStartAtLevel()`, `GetCurrentDayIndex()` (0..`cycleDays-1`), `GetDayState(dayIndex)` trả locked / claimable / claimed, `CanClaimToday()`, `TryClaim()`.

`DailyRewardSaveData` hiện có `claimedDays`, `lastClaimUtcTicks`, `cycleStartUtcTicks`: dùng chúng, không đổi shape nếu không cần. Ngày lịch tính theo giờ LOCAL của máy (`DateTime.UtcNow.ToLocalTime().Date`) — không dùng `DaysSinceInstall`/`DateTime.UtcNow.Date`, vì mốc UTC đổi ngày lúc 07:00 GMT+7 gây nhận 2 lần trong một ngày (bài học từ `DailyBonusSaveData.HasClaimedToday`).

Claim phải đọc lại save từ `IModuleSaveStore` trước khi quyết định (nguồn chân lý), không tin state trong RAM. Ghi chú kỹ thuật bắt buộc: thêm `Games.Modules.DailyReward.Tests` vào `testAssemblies` trong `.unity-harness/config.json`, nếu không EditMode test của module sẽ không được `unity-harness all` chạy. Tuân thủ harness rules: file ≤ 250 dòng, không comment, không `Debug.Log`.

## Out of Scope

*Story khác lo, không làm ở đây:*

- Story 002: grant quà qua `IRewardGranter`, mark-trước-khi-grant, chống nhận trùng lần 2.
- Story 003: popup UI 7 ngày.
- Story 004: nút Daily Reward trên Home và mở khóa theo level.
- Story 005: tự động hiện popup khi vào Home.

## QA Test Cases

*N/A — no qa-lead specs at this review mode (lean); implement against the Acceptance Criteria above.*

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `Assets/Modules/DailyReward/Tests/Editor/DailyRewardCycleTests.cs`, passing in `unity-harness tests`

**Evidence**: [x] `Assets/Modules/DailyReward/Tests/Editor/DailyRewardCycleTests.cs` (5/5 EditMode tests pass in `unity-harness all`)

## Dependencies

- Depends on: None
- Unlocks: Story 002, Story 003, Story 004, Story 005
