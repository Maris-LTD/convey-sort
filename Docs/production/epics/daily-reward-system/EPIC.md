# Epic: Tính năng Daily Reward (Điểm danh hàng ngày)

> **Layer**: Feature
> **GDD**: none yet
> **Code area**: `Assets/Modules/DailyBonus/`, `Assets/Modules/GameFlow/`
> **Status**: Ready
> **Stories**: Not yet created — run `game-tasks daily-reward-system`

## Overview

Hệ thống điểm danh nhận thưởng hàng ngày (Daily Reward): chu kỳ 7 ngày với quà tặng coin và booster tăng dần, cơ chế lưu trữ DateTime kiểm tra thời gian qua ngày, tự động hiển thị popup Daily Reward khi người chơi đăng nhập lần đầu trong ngày.

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | Tái cấu trúc module DailyBonus cũ thành hệ thống Daily Reward độc lập, lưu trữ PlayerPrefs/JSON | LOW |

## Requirements

| ID | Requirement | ADR coverage |
|----|-------------|--------------|
| AC-1 | Chu kỳ 7 ngày điểm danh với danh sách phần thưởng rõ ràng (coin, booster AddSlot/RemoveColor) | n/a |
| AC-2 | Logic DateTime kiểm tra chính xác trạng thái qua ngày (chưa nhận, đã nhận hôm nay, reset chu kỳ sau 7 ngày) | n/a |
| AC-3 | Popup UI Daily Reward đẹp mắt, nút Claim nhận thưởng cộng trực tiếp vào inventory của người chơi | n/a |

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- Logic nhận thưởng và lưu trữ đạt kiểm thử tự động EditMode test.
- `unity-harness all` passes.

## Next Step

Run `game-tasks daily-reward-system` to break this epic into implementable stories.

