<!-- CHECKPOINT -->
Updated: 2026-11-08
Branch: develop
Current story: none
Current task: Hoàn tất 4/4 stories của epic daily-tasks-system và bổ sung DailyTasksDebugOverlay
Next step: game-tasks Docs/production/epics/outgame-ui-leaderboard/EPIC.md
Blocked on: nothing
Files in progress: none
Run result: PASS rules, compile, tests (490/490 EditMode tests pass; Games.Modules.DailyTasks.Tests 20/20)
Open questions: none
<!-- /CHECKPOINT -->

## Session 2026-11-08
- Hoàn tất 5/5 stories của epic `daily-reward-system` (nhánh `feature/daily-reward`), đã merge fast-forward vào nhánh `develop`.
- Triển khai và đóng trọn vẹn 4/4 stories của epic `daily-tasks-system` qua `game-batch-dev` trên nhánh `develop`:
  - Story 001: Module `DailyTasks`, `DailyTasksConfig`, `DailyTasksController`, trạng thái Task / Chest, tự động reset theo ngày lịch local mới và chống lùi đồng hồ.
  - Story 002: Task Tracker lắng nghe gameplay events (`LevelCompletedEvent` -> WinLevels, `BoosterUsedEvent` -> UseBoosters, `BallSortedEvent` -> SortBalls) qua `GameEventRelay`, cập nhật tiến độ, logic nhận thưởng `TryClaimTask` và `TryClaimChest` an toàn, chống duplicate claim.
  - Story 003: UI `DailyTasksPopup` (`PopupBase`, `[PopupPath("DailyTasks/DailyTasksPopup")]`), `DailyTaskItemView`, `DailyChestMilestoneView`, prefab `Resources/DailyTasks/DailyTasksPopup.prefab` và `DailyTasksConfig.asset`.
  - Story 004: `DailyTasksButton` gắn vào slot `home.left_rail`, mở khóa theo level, notification badge khi có quà claimable, chống mở trùng popup, đăng ký `DailyTasksModule` trong `ModuleInstaller`.
- Bổ sung GUI debug panel `DailyTasksDebugOverlay` + `DailyTasksDebugActions` (nút `TASKS` ở góc trên bên trái) phục vụ test tương tác, cheat tiến độ, giả lập qua ngày trực tiếp trong Play mode.
- `unity-harness all`: PASS (20/20 tests `Games.Modules.DailyTasks.Tests`, tổng cộng 490/490 EditMode tests pass).
