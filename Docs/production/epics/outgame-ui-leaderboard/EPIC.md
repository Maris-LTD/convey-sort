# Epic: Thiết kế lại UI Outgame & Logic Leaderboard

> **Layer**: Presentation
> **GDD**: none yet
> **Code area**: `Assets/Modules/GameFlow/`, `Assets/Modules/Leaderboard/`, `Assets/0 Projects/Scenes/Home.unity`
> **Status**: Ready
> **Stories**: Not yet created — run `game-tasks outgame-ui-leaderboard`

## Overview

Thiết kế lại giao diện Outgame hiện đại, tinh gọn (Header, nút Play chính, hiển thị coin/life) và thiết kế lại tab Leaderboard (giao diện bảng xếp hạng, item xếp hạng, rank người chơi, avatar mock, logic offline/local).

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | Cải tiến visual Home + Leaderboard, logic local cache ranking | LOW |

## Requirements

| ID | Requirement | ADR coverage |
|----|-------------|--------------|
| AC-1 | UI Home/Outgame mới đồng bộ phong cách đồ họa, bố cục gọn gàng, nút Play nổi bật | n/a |
| AC-2 | UI Leaderboard mới: danh sách rank rõ ràng, hiển thị top người chơi và thứ hạng của bản thân | n/a |
| AC-3 | Logic leaderboard offline hoạt động mượt mà, không phụ thuộc network backend | n/a |

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- UI Outgame & Leaderboard hiển thị đúng thiết kế, tương tác mượt mà.
- `unity-harness all` passes.

## Next Step

Run `game-tasks outgame-ui-leaderboard` to break this epic into implementable stories.

