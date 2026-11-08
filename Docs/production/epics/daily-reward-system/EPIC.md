# Epic: Tính năng Daily Reward (Điểm danh hàng ngày)

> **Layer**: Feature
> **GDD**: none yet
> **Code area**: `Assets/Modules/DailyReward/`, `Assets/Modules/GameFlow/`
> **Status**: Complete
> **Stories**: 5 — see table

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

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | Chu kỳ 7 ngày & trạng thái theo ngày lịch | Logic | Complete | N/A |
| 002 | Claim trao quà qua IRewardGranter & chống nhận trùng | Integration | Complete | N/A |
| 003 | Popup 7 ngày với 3 trạng thái locked / claimable / claimed | UI | Complete | N/A |
| 004 | Nút Daily Reward trên Home — mở khóa theo level & mở popup | UI | Complete | N/A |
| 005 | Tự động hiện popup lần đầu vào Home trong ngày | Integration | Complete | N/A |

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- Logic nhận thưởng và lưu trữ đạt kiểm thử tự động EditMode test.
- `unity-harness all` passes.

## Next Step

All stories in `daily-reward-system` are Complete. Proceed to the next epic (`daily-tasks-system` or `outgame-ui-leaderboard`).
