# Decision log

## 2026-11-03
- **Concept doc APPROVED** qua 5 review round độc lập (`Docs/design/gdd/reviews/game-concept-review-2026-11-03.md`); 5 pillars chốt.
- **Content = 303 level** (id 304–314 thiếu file): user chốt ghi nhận **BUG Lv304 + story sửa trong MVP** (hạ MaxBundledLevels hoặc thêm skip), không bù content.
- **Liveops**: TẮT TOÀN BỘ module cũ (WelcomeBack, MagicStreak, Journey, DailyBonus, Chest, BattlePass); liveops mới = Daily Tasks + Daily Reward + Leaderboard + booster mở khoá bằng rewarded ad/coin (tier sau, chặn bởi spike ad SDK web).
- **Sprint 0 (đơn giản hóa luồng)**: ẩn tab Shop/Journey/Other (giữ code, không xóa scene), giữ tab Leaderboard chạy mock placeholder; luồng Home→Play→in-game phẳng; booster giữ nguyên mốc level/giá hiện tại. Không đụng core loop, economy, 303 level.
- Automation=guided, rigor=standard, stage=concept (settings đã lưu `.unity-harness/config.json`).

## 2026-11-04
- **Verification & QA rule (User directive)**: User trực tiếp nghiệm thu trên Editor / Play mode. Miễn chụp file ảnh screenshot bằng chứng (evidence screenshots waived); agent chỉ cần báo cáo kết quả cuối cùng và danh sách thay đổi.
- **Story 002 CLOSED**: Ẩn tab Shop/Journey/Other trên Home, chỉ giữ Home + Leaderboard bằng `HomeTabsGate`, unit tests 9/9 passed, user đã kiểm tra thực tế.
- **Story 003 CLOSED**: Leaderboard placeholder offline — user kiểm tra thực tế xác nhận tab Leaderboard đã hoạt động bình thường, không crash, không cần viết thêm code.
- **Story 004 CLOSED & Epic Sprint 0 COMPLETE**: Regression luồng phẳng Home ↔ In-game + smoke. Dọn sạch missing prefab `AnalyticManager` trong `Loading.unity`, `unity-harness all` (414 tests PASS), `unity-harness smoke` PASS (0 errors). User xác nhận luồng game chạy ổn định. Hoàn thành 4/4 stories của Epic `game-flow-simplification`.
- **Epic level-content-integrity (Story 001 CLOSED)**: Đã sửa `LevelLoader.MaxBundledLevels = 303` (khớp với tài nguyên 1..303 thật), bổ sung cơ chế fallback Level 1 an toàn và bộ unit test `LevelLoaderTests.cs` (8/8 pass) quét toàn diện từ level 1 đến 1000. `unity-harness all` đạt 422 tests PASS, `smoke` PASS.
- **Epic level-content-integrity (Story 002 CLOSED & EPIC COMPLETE)**: Kiểm tra hồi quy Gameplay & Level 304+. Thêm assert cấu trúc holders cho Level 304 và 1000, 423/423 test PASS, `unity-harness smoke` PASS 0 errors. Toàn bộ 2/2 stories của Epic `level-content-integrity` đã hoàn thành.
- **Tạo 7 Epics mới theo yêu cầu user (2026-11-04)**:
  1. `home-navigation-settings`: Home 3 tab (Leaderboard -> Home -> Settings).
  2. `booster-streamlining`: Tắt Undo & Shuffle, giữ AddSlot & RemoveColor.
  3. `outgame-ui-leaderboard`: Redesign UI Outgame & Logic Leaderboard.
  4. `ingame-ui-redesign`: Redesign UI InGame.
  5. `gameflow-popups-redesign`: Redesign Popup Victory/Lose/Pause.
  6. `daily-reward-system`: Tính năng điểm danh hàng ngày 7 ngày.
  7. `daily-tasks-system`: Tính năng nhiệm vụ hàng ngày.

## 2026-11-08
- 2026-11-08 session: Hoàn thành Epic `daily-reward-system` (5/5 stories CLOSED, commit `37f1ef10`) — tính ngày theo giờ local (`ToLocalTime().Date`), mark save trước khi grant qua `IRewardGranter`, gắn `DailyRewardButton` vào `home.left_rail` và `DailyRewardStep` sau `ReleaseInputStep` trên `HomePage.prefab`, đạt 19/19 EditMode tests pass.
- 2026-11-08 session: Triển khai trực tiếp trên nhánh `develop` (theo chỉ thị user), phân rã và hoàn thành trọn vẹn 4/4 stories của Epic `daily-tasks-system` (commit `acf9331a`, `428d791b`, `9d3c03f2`) — kiến trúc Task Tracker lắng nghe `LevelCompletedEvent`, `BoosterUsedEvent`, `BallSortedEvent` bridge qua `GameEventRelay`, tự động reset theo ngày lịch local, popup uGUI kèm rương năng động, nút `DailyTasksButton` trên `home.left_rail`, và GUI debug panel `DailyTasksDebugOverlay` hỗ trợ test Play mode, đạt 20/20 EditMode tests (tổng 490/490 tests pass). Đã push `origin/develop`.

## 2026-11-09
- 2026-11-09 session: Tinh gọn mục tiêu epic `outgame-ui-leaderboard` theo chỉ đạo user — cấu trúc bảng xếp hạng chỉ gồm 1 ScrollView duy nhất hiển thị thứ hạng, không chia vùng Top 1-2-3 riêng; 2 sub-tabs Nation (quốc gia) và Global (toàn cầu); bỏ toàn bộ logic quà tặng mùa/tuần và popup chờ delay 1.2s.
- 2026-11-09 session: Tự động phát hiện quốc gia theo `Application.systemLanguage` (ví dụ tiếng Việt -> VN, tiếng Anh -> US) lưu mã ISO vào `LeaderboardSaveData`; điểm số tính bằng số Level đã vượt qua (`levels completed`); thanh trôi nổi Floating Player Row ở cạnh trên/dưới khi cuộn ra ngoài viewport và tự ẩn khi visible, click tự cuộn tới vị trí người chơi.
- 2026-11-09 session: Hoàn thành trọn vẹn cả 3/3 stories của epic `outgame-ui-leaderboard` qua `game-batch-dev` trên nhánh `develop`, đạt 15/15 tests `Games.Modules.Leaderboard.Tests` (tổng 505/505 tests toàn dự án PASS, rules PASS), commit `ba9b3e31`.
