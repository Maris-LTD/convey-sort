---
name: current-work
description: Ball-sort status 2026-11-09 — đã hoàn thành epic outgame-ui-leaderboard (3/3 stories, 505/505 EditMode tests pass) trên nhánh develop
metadata:
  type: project
---

Status 2026-11-09: **Epic `outgame-ui-leaderboard` đã COMPLETE (3/3 stories)** trên nhánh `develop` (commit `ba9b3e31`).
- Story 001: Logic & Service Leaderboard tinh gọn (2 sub-tabs Nation/Global, mã quốc gia ISO từ `SystemLanguage`, tính điểm theo level hoàn thành, bỏ quà tặng mùa và delay).
- Story 002: UI Leaderboard 1 ScrollView duy nhất, 2 sub-tabs Nation/Global, database 51 sprite cờ quốc gia, huy hiệu top 1-3, highlight người chơi.
- Story 003: Floating Player Row tự động ghim ở Top/Bottom khi scroll ngoài viewport, tự ẩn khi visible, click tự cuộn mượt mà về vị trí người chơi.
- `unity-harness all`: PASS (15/15 tests trong `Games.Modules.Leaderboard.Tests`, tổng 505/505 EditMode tests pass, rules PASS 25 files).

Nền tảng: dự án đã di trú sang **WebGL** và gỡ SDK bên thứ ba, nền harness đã init, ProjectVersion chốt 6000.3.11f1. Compile sạch, Editor ready.

Studio pipeline:
- Epic `game-flow-simplification` đã COMPLETE (4/4 stories).
- Epic `level-content-integrity` đã COMPLETE (2/2 stories: sửa bug Lv304 + 9/9 unit tests pass).
- Epic `home-navigation-settings` đã COMPLETE (2/2 stories).
- Epic `booster-streamlining` đã COMPLETE (3/3 stories).
- Epic `daily-reward-system` đã COMPLETE (5/5 stories).
- Epic `daily-tasks-system` đã COMPLETE (4/4 stories).
- **Epic `outgame-ui-leaderboard` đã COMPLETE (3/3 stories)**.

Các Epic tiếp theo theo lộ trình:
1. `ingame-ui-redesign`: Thiết kế lại UI Ingame (nút Pause, Booster, Header level).
2. `gameflow-popups-redesign`: Thiết kế lại UI các popup Win/Lose/Pause.

User preferences:
- Project language: vi.
- QA & Verification: User tự nghiệm thu trực tiếp trên Editor / Play mode; miễn chụp ảnh evidence; agent chỉ báo cáo kết quả cuối cùng và danh sách thay đổi.
