# Story 002: Tích hợp trang Settings vào tab thứ 3 trên Home

> **Epic**: Cấu hình Navigation Home 3 Tabs & Trang Settings
> **Status**: Ready
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: 1 ngày
> **Last Updated**: 2026-11-05
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: Yêu cầu người dùng (Tab 3 là Settings: âm thanh, nhạc nền, rung/haptic)
**Requirement**: AC-3 của EPIC `home-navigation-settings`

**ADR Governing Implementation**: N/A
**ADR Decision Summary**: Tích hợp màn hình/trang Settings vào page thứ 3 (`PageIds.Settings`), liên kết với các dịch vụ âm thanh (`IGameAudio`), rung (`IGameHaptic`) và hiển thị thông tin phiên bản.

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW

## Acceptance Criteria

- [ ] Page thứ 3 hiển thị đầy đủ giao diện Settings khi chuyển sang tab Settings.
- [ ] Các toggle Sound, Music, Haptic điều khiển đúng trạng thái và lưu trữ vào save data/player prefs.
- [ ] Nút hoặc giao diện chuyển đổi giữa các tab hoạt động mượt mà.
- [ ] `unity-harness all` (rules, compile, tests) và `smoke` đạt PASS 100%.

## Out of Scope

- Làm lại đồ họa visual nghệ thuật cao cấp (thuộc Epic outgame-ui-leaderboard).

## Test Evidence

**Story Type**: Integration
**Required evidence**: Unit/Integration test và kiểm tra Play mode không lỗi.

## Dependencies

- Depends on: Story 001 (Đã hoàn thành)
- Unlocks: Đóng epic `home-navigation-settings`

