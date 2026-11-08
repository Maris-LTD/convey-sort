---
name: current-work
description: Ball-sort status 2026-11-08 — đã hoàn thành epic daily-reward-system (5/5 stories, 19/19 EditMode tests pass) trên nhánh feature/daily-reward
metadata:
  type: project
---

Status 2026-11-08: **Epic `daily-reward-system` đã COMPLETE (5/5 stories)** trên nhánh `feature/daily-reward`.
- Story 001: Chu kỳ 7 ngày & trạng thái theo ngày lịch local (`IDailyRewardController`, `DailyRewardController`, `DailyRewardDayState`, `DailyRewardCycleTests`).
- Story 002: Claim trao quà qua `IRewardGranter` & chống nhận trùng, mark save trước khi grant, bọc `try/catch` (`DailyRewardClaimTests`).
- Story 003: Popup 7 ngày với 3 trạng thái `Locked` / `Claimable` / `Claimed` (`DailyRewardPopup`, `DailyRewardItem`, `DailyRewardPopup.prefab`, `DailyRewardConfig.asset`, `DailyRewardPopupTests`).
- Story 004: Nút Daily Reward trên Home — mở khóa theo `startAtLevel` & chống mở trùng popup, gắn vào `home.left_rail` (`DailyRewardButton`, `DailyRewardButton.prefab`, `DailyRewardButtonStateTests`).
- Story 005: Tự động hiện popup lần đầu vào Home trong ngày lịch local qua `DailyRewardStep` (`HomeEntryStepComponent` gắn vào `HomePage.prefab` sau `ReleaseInputStep`, `lastAutoShowUtcTicks` trong `DailyRewardSaveData`, `DailyRewardAutoShowTests`).
- `unity-harness all`: PASS (19/19 tests trong `Games.Modules.DailyReward.Tests`, tổng 469/469 EditMode tests pass).

Nền tảng: dự án đã di trú sang **WebGL** và gỡ SDK bên thứ ba, nền harness đã init, ProjectVersion chốt 6000.3.11f1. Compile sạch, Editor ready.

Studio pipeline:
- Epic `game-flow-simplification` đã COMPLETE (4/4 stories).
- Epic `level-content-integrity` đã COMPLETE (2/2 stories: sửa bug Lv304 + 9/9 unit tests pass).
- Epic `home-navigation-settings` đã COMPLETE (2/2 stories).
- Epic `booster-streamlining` đã COMPLETE (3/3 stories).
- **Epic `daily-reward-system` đã COMPLETE (5/5 stories)**.

Các Epic tiếp theo theo lộ trình:
1. `outgame-ui-leaderboard`: Thiết kế lại UI Outgame, logic leaderboard.
2. `ingame-ui-redesign`: Thiết kế lại UI Ingame.
3. `gameflow-popups-redesign`: Thiết kế lại UI các popup flow games.
4. `daily-tasks-system`: Tính năng daily tasks (nhiệm vụ hàng ngày).

User preferences:
- Project language: vi.
- QA & Verification: User tự nghiệm thu trực tiếp trên Editor / Play mode; miễn chụp ảnh evidence; agent chỉ báo cáo kết quả cuối cùng và danh sách thay đổi.
