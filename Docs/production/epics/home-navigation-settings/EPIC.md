# Epic: Cấu hình Navigation Home 3 Tabs & Trang Settings

> **Layer**: Feature
> **GDD**: none yet
> **Code area**: `Assets/Modules/GameFlow/`, `Assets/Scenes/Home.unity`
> **Status**: Complete
> **Stories**: 2 complete — see table

## Overview

Thiết lập thanh điều hướng bottom tab bar trên màn hình Home với đúng 3 tab theo thứ tự từ trái sang phải: Leaderboard → Home (Play) → Settings. Trang Settings hiển thị các tùy chọn âm thanh, nhạc nền, rung/haptic, và thông tin game.

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | Đổi thứ tự tab thành Leaderboard, Home, Settings qua HomeTabsGate và tích hợp SettingsPage | LOW |

## Requirements

| ID | Requirement | ADR coverage |
|----|-------------|--------------|
| AC-1 | Bottom tab bar hiển thị đúng 3 tab: Leaderboard (trái), Home (giữa), Settings (phải) | n/a |
| AC-2 | Điều hướng chọn tab mượt mà, swipe hoặc click tab chuyển đúng trang | n/a |
| AC-3 | Tab Settings mở được trang cấu hình âm thanh, nhạc nền, haptic | n/a |

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- 3 tab hoạt động đúng thứ tự, không lỗi console.
- `unity-harness all` passes.

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | [Cập nhật thứ tự 3 tab Home (Leaderboard -> Home -> Settings) và logic Gate](story-001-three-tabs-order.md) | Logic | Complete | N/A |
| 002 | [Tích hợp trang Settings vào tab thứ 3 trên Home](story-002-settings-page-integration.md) | Integration | Complete | N/A |

## Next Step

Epic hoàn thành. Chuyển sang Epic tiếp theo: `booster-streamlining` (Tắt booster undo và shuffle).
