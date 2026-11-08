---
name: current-work
description: Ball-sort status 2026-11-08 — đã hoàn thành epic daily-tasks-system (4/4 stories, 20/20 EditMode tests pass) trên nhánh develop
metadata:
  type: project
---

Status 2026-11-08: **Epic `daily-tasks-system` đã COMPLETE (4/4 stories)** trên nhánh `develop`.
- Story 001: Danh sách nhiệm vụ hàng ngày, trạng thái điểm năng động & tự động reset qua ngày (`DailyTasksConfig`, `IDailyTasksController`, `DailyTasksController`, `DailyTasksCycleTests`).
- Story 002: Task Tracker cập nhật tiến độ từ Gameplay Events & nhận thưởng nhiệm vụ/rương (`DailyTasksTracker`, `DailyTasksRewardClaimer`, `BoosterUsedEvent`, `BallSortedEvent`, `DailyTasksTrackerAndClaimTests`).
- Story 003: Popup UI Daily Tasks & thanh tiến độ rương thưởng ngày (`DailyTasksPopup`, `DailyTaskItemView`, `DailyChestMilestoneView`, `DailyTasksPopup.prefab`, `DailyTasksConfig.asset`, `DailyTasksPopupTests`).
- Story 004: Nút Daily Tasks trên Home — mở khóa theo level & tích hợp `ModuleInstaller` (`DailyTasksButton`, `DailyTasksButton.prefab`, `DailyTasksModule`, `DailyTasksButtonAndModuleTests`).
- `unity-harness all`: PASS (20/20 tests trong `Games.Modules.DailyTasks.Tests`, tổng 490/490 EditMode tests pass).

Nền tảng: dự án đã di trú sang **WebGL** và gỡ SDK bên thứ ba, nền harness đã init, ProjectVersion chốt 6000.3.11f1. Compile sạch, Editor ready.

Studio pipeline:
- Epic `game-flow-simplification` đã COMPLETE (4/4 stories).
- Epic `level-content-integrity` đã COMPLETE (2/2 stories: sửa bug Lv304 + 9/9 unit tests pass).
- Epic `home-navigation-settings` đã COMPLETE (2/2 stories).
- Epic `booster-streamlining` đã COMPLETE (3/3 stories).
- Epic `daily-reward-system` đã COMPLETE (5/5 stories).
- **Epic `daily-tasks-system` đã COMPLETE (4/4 stories)**.

Các Epic tiếp theo theo lộ trình:
1. `outgame-ui-leaderboard`: Thiết kế lại UI Outgame, logic leaderboard.
2. `ingame-ui-redesign`: Thiết kế lại UI Ingame.
3. `gameflow-popups-redesign`: Thiết kế lại UI các popup flow games.

User preferences:
- Project language: vi.
- QA & Verification: User tự nghiệm thu trực tiếp trên Editor / Play mode; miễn chụp ảnh evidence; agent chỉ báo cáo kết quả cuối cùng và danh sách thay đổi.
