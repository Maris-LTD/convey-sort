# Epic: Tính năng Daily Tasks (Nhiệm vụ hàng ngày)

> **Layer**: Feature
> **GDD**: none yet
> **Code area**: `Assets/Modules/DailyTasks/` (hoặc `Assets/Modules/GameFlow/Tasks/`)
> **Status**: Complete
> **Stories**: 4 — see table

## Overview

Hệ thống nhiệm vụ hàng ngày (Daily Tasks): sinh danh sách các nhiệm vụ ngắn hàng ngày (ví dụ: Vượt X level, dùng booster Y lần, phân loại Z bóng), theo dõi tiến độ hoàn thành, tích lũy điểm năng động để mở các rương quà ngày, tự động reset sau mỗi 24h.

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | Kiến trúc Task tracker lắng nghe Gameplay Events, lưu trữ tiến độ local | LOW |

## Requirements

| ID | Requirement | ADR coverage |
|----|-------------|--------------|
| AC-1 | Danh sách 3-5 nhiệm vụ hàng ngày phong phú, dễ hiểu | n/a |
| AC-2 | Hệ thống Task Tracker tự động cập nhật tiến độ khi người chơi hoàn thành hành động tương ứng | n/a |
| AC-3 | UI Danh sách nhiệm vụ và thanh tiến độ rương thưởng tích hợp gọn gàng tại Home hoặc Popup | n/a |
| AC-4 | Tự động reset danh sách nhiệm vụ và tiến độ sang ngày mới | n/a |

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | Danh sách nhiệm vụ hàng ngày, trạng thái điểm năng động & tự động reset qua ngày | Logic | Complete | N/A |
| 002 | Task Tracker cập nhật tiến độ từ Gameplay Events & nhận thưởng nhiệm vụ/rương | Integration | Complete | N/A |
| 003 | Popup UI Daily Tasks & thanh tiến độ rương thưởng ngày | UI | Complete | N/A |
| 004 | Nút Daily Tasks trên Home, mở khóa theo level & tích hợp ModuleInstaller | UI | Complete | N/A |

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- Logic task tracking và reward claim có EditMode tests.
- `unity-harness all` passes.

## Next Step

All 4 stories in `daily-tasks-system` are Complete. Proceed to the next epic (`outgame-ui-leaderboard`, `ingame-ui-redesign`, or `gameflow-popups-redesign`).

