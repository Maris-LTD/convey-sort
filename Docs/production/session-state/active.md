<!-- CHECKPOINT -->
Updated: 2026-11-10
Branch: develop
Current story: none
Current task: Hoàn thành trọn vẹn epic ads-flow-and-placements (5/5 stories Complete)
Next step: game-tasks Docs/production/epics/ingame-ui-redesign/EPIC.md
Blocked on: nothing
Files in progress: none
Run result: PASS (540/540 EditMode tests pass)
Open questions: none
<!-- /CHECKPOINT -->

## Session 2026-11-10
- Rà soát toàn bộ hệ thống Ads hiện có (Module Ads, placements, tần suất, remote config, call sites).
- Thống nhất các cải tiến:
  1. Loại bỏ Interstitial `ResumeLevel` khỏi Settings.
  2. Dời Interstitial `LoseLevel` từ `NoMovesPopup` sang khi người chơi Give Up tại `LosePopup` (tránh chèn trước Rewarded `PlayOnContinue`).
  3. Bổ sung Rewarded Ad x2 quà điểm danh trong `DailyRewardPopup`.
  4. Bổ sung nhiệm vụ xem ad nhận điểm hoạt động trong `DailyTasks`.
  5. Bổ sung tính năng Rương quà bay (Floating Ad Chest) trên màn hình chính (Home).
- Tạo thành công Epic `ads-flow-and-placements` với 5 stories sẵn sàng triển khai (Ready).
- Cập nhật chỉ mục `Docs/production/epics/index.md`.

## Session 2026-11-09
- Thống nhất phương án tinh gọn Leaderboard: 1 ScrollView duy nhất, 2 sub-tabs Nation/Global, phát hiện quốc gia theo `Application.systemLanguage`, điểm số tính bằng level đã hoàn thành, thanh trôi nổi Floating Player Row ở cạnh trên/dưới.
- Hoàn thành trọn vẹn 3/3 stories của epic `outgame-ui-leaderboard` qua `game-batch-dev`:
  - Story 001: [Logic & Service Leaderboard Tinh gọn](Docs/production/epics/outgame-ui-leaderboard/story-001-streamlined-leaderboard-logic.md) - Cung cấp service dữ liệu cho 2 tab Nation/Global, lưu mã cờ ISO, sinh bot phân tầng quanh level người chơi, bỏ delay và luồng quà cũ.
  - Story 002: [UI Leaderboard 1 ScrollView & 2 Sub-Tabs](Docs/production/epics/outgame-ui-leaderboard/story-002-single-scrollview-ui-two-tabs.md) - Layout 1 ScrollView hiển thị toàn bộ rank từ #1, huy hiệu Top 1-3, database 51 sprite cờ quốc gia, highlight dòng người chơi.
  - Story 003: [Floating Player Row](Docs/production/epics/outgame-ui-leaderboard/story-003-floating-player-row.md) - Thanh trôi nổi ghim ở Top/Bottom khi scroll ngoài viewport, tự ẩn khi visible, click tự cuộn mượt mà đưa người chơi vào giữa khung nhìn.
- Đã commit toàn bộ thay đổi vào git (commit `ba9b3e31` trên nhánh `develop`), `unity-harness all` PASS 100% (505/505 tests pass).
