<!-- CHECKPOINT -->
Updated: 2026-11-09
Branch: develop
Current story: none
Current task: Hoàn thành trọn vẹn cả 3/3 stories của epic outgame-ui-leaderboard qua game-batch-dev
Next step: Chọn epic tiếp theo (ingame-ui-redesign hoặc gameflow-popups-redesign)
Blocked on: nothing
Files in progress: none
Run result: PASS rules, compile, tests (505/505 EditMode tests pass; Games.Modules.Leaderboard.Tests 15/15)
Open questions: none
<!-- /CHECKPOINT -->

## Session 2026-11-09
- Thống nhất mục tiêu và thiết kế tinh gọn cho Epic `outgame-ui-leaderboard`:
  - 1 ScrollView duy nhất hiển thị thứ hạng, không tách riêng vùng Top 1-2-3.
  - 2 sub-tabs: Nation (quốc gia của người chơi) & Global (toàn cầu).
  - Tự động nhận diện quốc gia theo ngôn ngữ hệ điều hành (`Application.systemLanguage`).
  - Điểm số xếp hạng tính trực tiếp theo số Level đã vượt qua (`levels completed`).
  - Dòng trôi nổi Floating Player Row ở cạnh trên/dưới khi người chơi cuộn ra ngoài viewport, tự ẩn khi người chơi visible.
  - Loại bỏ hoàn toàn các luồng cũ không cần thiết (quà tặng mùa/tuần, season intro, popup tìm đối thủ).
- Triển khai và đóng trọn vẹn 3/3 stories qua `game-batch-dev` trên nhánh `develop`:
  - Story 001: [Logic & Service Leaderboard Tinh gọn (Nation & Global)](Docs/production/epics/outgame-ui-leaderboard/story-001-streamlined-leaderboard-logic.md) - Service 2 tab, lưu mã quốc gia ISO, tính điểm theo level hoàn thành, sinh bot tự nhiên.
  - Story 002: [UI Leaderboard 1 ScrollView & 2 Sub-Tabs Nation/Global](Docs/production/epics/outgame-ui-leaderboard/story-002-single-scrollview-ui-two-tabs.md) - Prefab tái cấu trúc 1 ScrollView duy nhất, 2 nút tab, huy hiệu top #1-#3, database 51 sprite cờ quốc gia, highlight dòng người chơi.
  - Story 003: [Floating Player Row (Top/Bottom Sticky Indicator)](Docs/production/epics/outgame-ui-leaderboard/story-003-floating-player-row.md) - Thanh trôi nổi ghim ở Top/Bottom khi scroll ngoài viewport, tự ẩn khi hiển thị, click auto-scroll mượt mà về vị trí người chơi.
- `unity-harness all`: PASS rules (25 files), PASS compile, PASS 505/505 tests toàn dự án.
