---
name: current-work
description: Ball-sort status 2026-11-06 — Epic booster-streamlining COMPLETE, chuẩn bị outgame-ui-leaderboard
metadata:
  type: project
---

Status 2026-11-06: dự án đã di trú sang **WebGL** và gỡ SDK bên thứ ba, nền harness đã init, ProjectVersion chốt 6000.3.11f1. Compile sạch, Editor ready.

Studio pipeline:
- Epic `game-flow-simplification` đã COMPLETE (4/4 stories).
- Epic `level-content-integrity` đã COMPLETE (2/2 stories: sửa bug Lv304 + 9/9 unit tests pass).
- Epic `home-navigation-settings` đã COMPLETE (2/2 stories).
- **Epic `booster-streamlining` đã COMPLETE (3/3 stories)**:
  - Story 001: Thêm `BoosterAvailability` chỉ bật `AddSlot` & `RemoveColor`, chặn sớm `Undo`/`Shuffle` trong `BoosterManager` và `DefaultBoosterInventory`, kèm `BoosterAvailabilityTests`.
  - Story 002: Ẩn hoàn toàn nút `Undo`/`Shuffle` trên thanh booster (`BoosterButtonContainer`, `SetBoosterButton`, `InGameCanvas.prefab`), trả `Found = false` cho `GetBoosterButtonRectRequest` của booster đã tắt, tắt tutorial `Undo`/`Shuffle` ở Lv4 & Lv8 (`TutorialDatabase`, `ClickBoosterButtonStep`, `TutorialData.asset`), kèm `BoosterBarTwoButtonsTests`.
  - Story 003: Xác thực end-to-end luồng mở khóa (Lv15/Lv18), mua bằng coin/rewarded ad mock và sử dụng `AddSlot` & `RemoveColor`, kèm `RemainingBoostersIntegrationTests`.
  - `unity-harness all` và `unity-harness smoke`: PASS.

Các Epic tiếp theo theo lộ trình:
1. `outgame-ui-leaderboard`: Thiết kế lại UI Outgame, logic leaderboard.
2. `ingame-ui-redesign`: Thiết kế lại UI Ingame.
3. `gameflow-popups-redesign`: Thiết kế lại UI các popup flow games.
4. `daily-reward-system`: Tính năng daily reward (điểm danh hàng ngày).
5. `daily-tasks-system`: Tính năng daily tasks (nhiệm vụ hàng ngày).

User preferences:
- Project language: vi.
- QA & Verification: User tự nghiệm thu trực tiếp trên Editor / Play mode; miễn chụp ảnh evidence; agent chỉ báo cáo kết quả cuối cùng và danh sách thay đổi.
