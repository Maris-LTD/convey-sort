# Epic: Cấu hình Navigation Home 3 Tabs & Trang Settings

> **Layer**: Feature
> **GDD**: none yet
> **Code area**: `Assets/Modules/GameFlow/`, `Assets/0 Projects/Scenes/Home.unity`
> **Status**: Ready
> **Stories**: Not yet created — run `game-tasks home-navigation-settings`

## Overview

Thiết lập thanh điều hướng bottom tab bar trên màn hình Home với đúng 3 tab theo thứ tự từ trái sang phải: Leaderboard → Home (Play) → Settings. Trang Settings hiển thị các tùy chọn âm thanh, nhạc nền, rung/haptic, và thông tin game.

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | Đổi thứ tự tab thành Leaderboard, Home, Settings qua HomeTabsGate | LOW |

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

## Next Step

Run `game-tasks home-navigation-settings` to break this epic into implementable stories.

