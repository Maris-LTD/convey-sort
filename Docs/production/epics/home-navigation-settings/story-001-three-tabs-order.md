# Story 001: Cập nhật thứ tự 3 tab Home (Leaderboard -> Home -> Settings) và logic Gate

> **Epic**: Cấu hình Navigation Home 3 Tabs & Trang Settings
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 1 ngày
> **Last Updated**: 2026-11-05
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: Yêu cầu người dùng 2026-11-04 (Home 3 tab: Leaderboard -> Home -> Settings)
**Requirement**: AC-1, AC-2 của EPIC `home-navigation-settings`

**ADR Governing Implementation**: N/A
**ADR Decision Summary**: Cập nhật `PageIds` thêm `Settings`, cấu hình `HomeTabsGate` chỉ bật đúng 3 tab: `Leaderboard`, `Home`, `Settings`. Hỗ trợ thứ tự hiển thị từ trái sang phải: Leaderboard (trái), Home (giữa), Settings (phải).

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW

**Unity hints**:
- Code: `Assets/Modules/GameFlow/Scripts/Home/PageIds.cs`, `Assets/Modules/GameFlow/Scripts/HomeTabsGate.cs`, `Assets/Modules/GameFlow/Scripts/Home/PageManager.cs`, `Assets/Modules/GameFlow/Scripts/Home/BottomTabButton.cs`
- Test: `Assets/Modules/GameFlow/Tests/Editor/HomeTabsGateTests.cs`

## Acceptance Criteria

- [x] `PageIds.Settings` được định nghĩa chuẩn trong `PageIds.cs`.
- [x] `HomeTabsGate` định nghĩa thứ tự 3 tab hiển thị: `Leaderboard` (trái) -> `Home` (giữa) -> `Settings` (phải).
- [x] `HomeTabsGate.IsTabEnabled` trả về `true` cho `Leaderboard`, `Home`, `Settings`; trả về `false` cho `Shop`, `Journey`, `Other`.
- [x] Unit test trong `HomeTabsGateTests.cs` xác thực danh sách enabled và thứ tự tab đạt 100% PASS (6/6 tests).
- [x] `unity-harness all` (rules, compile, tests: 424/424 total) và `smoke` đạt PASS 100% (0 errors).

## Out of Scope

- Thiết kế visual giao diện mới (thuộc Epic outgame-ui-leaderboard).
- Chi tiết các toggle trong trang Settings (thuộc Story 002).

## Test Evidence

**Story Type**: Logic
**Required evidence**: Unit test pass trong `unity-harness tests`.

**Evidence**:
- `unity-harness all`: PASS (rules 5 files, compile OK, 424 tests PASS bao gồm 10/10 Games.Modules.GameFlow.Tests).
- `unity-harness smoke`: PASS (target scene Play, 0 console errors, 0 missing scripts).
- User tự nghiệm thu trực tiếp trên Editor / Play mode theo thỏa thuận.

## Dependencies

- Depends on: None
- Unlocks: Story 002 (Settings Page integration)
