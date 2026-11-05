# Story 002: Tích hợp trang Settings vào tab thứ 3 trên Home

> **Epic**: Cấu hình Navigation Home 3 Tabs & Trang Settings
> **Status**: Complete
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: 1 ngày
> **Last Updated**: 2026-11-05
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: Yêu cầu người dùng (Tab 3 là Settings: âm thanh, nhạc nền, rung/haptic, thông tin game)
**Requirement**: AC-3 của EPIC `home-navigation-settings`

**ADR Governing Implementation**: N/A
**ADR Decision Summary**: Tích hợp màn hình/trang Settings vào page thứ 3 (`PageIds.Settings`), liên kết với các dịch vụ âm thanh (`IFeedbackSettings`), rung (`IGameHaptic`), thông báo (`INotificationPermission`) và hiển thị thông tin phiên bản. Cập nhật nhãn tab: Trái = Leaderboard, Phải = Settings.

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW

## Acceptance Criteria

- [x] Page thứ 3 hiển thị đầy đủ giao diện Settings khi chuyển sang tab Settings qua component `SettingsPage : SlidePage`.
- [x] Các toggle Sound, Music, Haptic điều khiển đúng trạng thái và lưu trữ qua `IFeedbackSettings`.
- [x] Nhãn Text của bottom tabs được cập nhật chính xác: Trái = `Leaderboard`, Giữa = `Home`, Phải = `Settings`.
- [x] Unit/Integration test trong `SettingsPageTests.cs` đạt 100% PASS (4/4 tests).
- [x] `unity-harness all` (rules, compile, tests: 428/428 total) và `smoke` đạt PASS 100% (0 errors).

## Out of Scope

- Làm lại đồ họa visual nghệ thuật cao cấp (thuộc Epic outgame-ui-leaderboard).

## Test Evidence

**Story Type**: Integration
**Required evidence**: Unit/Integration test và kiểm tra Play mode không lỗi.

**Evidence**:
- `unity-harness all`: PASS (rules 2 files, compile OK, 428 tests PASS bao gồm 14/14 Games.Modules.GameFlow.Tests).
- `unity-harness smoke`: PASS (target scene Play sau 11s, 0 console errors, 0 missing scripts).
- User tự nghiệm thu trực tiếp trên Editor / Play mode theo thỏa thuận.

## Dependencies

- Depends on: Story 001 (Đã hoàn thành)
- Unlocks: Đóng epic `home-navigation-settings`

## Completion Notes
**Completed**: 2026-11-05
**Criteria**: 5/5 passing
**Harness**: unity-harness all PASS (rules, compile, 428/428 tests); smoke PASS (0 console errors, 0 missing scripts)
**Run result**: OBSERVED - Loading→Play: first open of Settings tab renders baked Settings content (`Temp/harness/debug_final_first_open.png`); second open also OK
**Deviations**: None (scope note: `Assets/Modules/Core/Ui/SlidePage.cs` touched, required for the first-open fix)
**Test Evidence**: `Assets/Modules/GameFlow/Tests/Editor/SettingsPageTests.cs` 4/4 passed
**Visual sign-off**: n/a (Integration; user confirmed 3 tabs + Settings content in Editor/Play mode)
**Code Review**: inline review (unity-reviewer subagent unavailable: Windows EINVAL on agent id) 0 blocker / 0 major / 2 minor (notification toggle path untested; hardcoded "Ver : " label) LP-CODE-REVIEW skipped (lean)
**Untested criteria**: none
