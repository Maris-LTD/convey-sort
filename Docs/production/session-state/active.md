<!-- CHECKPOINT -->
Updated: 2026-11-18
Branch: develop
Current story: none
Current task: Hoàn thành trọn vẹn epic ingame-ui-redesign (3/3 stories Complete) + toàn bộ Penpot UIKit Component Prefabs (Sections 1-5)
Next step: game-tasks Docs/production/epics/gameflow-popups-redesign/EPIC.md
Blocked on: nothing
Files in progress: Assets/0 Projects/Prefabs/InGame/InGameCanvas.prefab, Assets/0 Projects/Prefabs/UI/Booster/BoosterButton.prefab, Assets/0 Projects/Scripts/Gameplay/Booster/BoosterButtonView.cs
Run result: PASS (539/539 EditMode tests pass)
Open questions: none
<!-- /CHECKPOINT -->

## Session 2026-11-18
- Chuẩn hóa toàn bộ 5 sections từ trang **Components** của Penpot thành **UIKit Prefabs** trong `Assets/0 Projects/UIKit/Prefabs/` (`Buttons/`, `HUD/`, `Popups/`, `Controls/`, `Cards/`), kèm `LilitaOne-Regular` SDF + Material Presets outline/shadow và các liên kết nested prefab (`Button_Icon_Plus`, `Control_Toggle`, `HUD_Avatar_Frame`, `Level_Node`, `Progress_Loading_Bar`, v.v.).
- Tạo mới epic `outgame-ui-redesign` và cập nhật phạm vi UIKit cho `ingame-ui-redesign` & `gameflow-popups-redesign`.
- Hoàn thành 3/3 stories của epic `ingame-ui-redesign` qua `game-batch-dev`:
  - Story 001: Nối `Button_Icon_Settings.prefab` & Level Pill (`ListFrame04_Demo_f_Blue/Yellow`, `LilitaOne-Regular SDF`) vào `InGameCanvas.prefab`.
  - Story 002: Nối UIKit `Booster_Button` (`180×180`, nested `Button_Icon_Plus.prefab`, `Label_Badge02`, `Button_SkillBtn_Blue/Dark`) vào `BoosterButton.prefab` & `BoosterButtonView.cs`.
  - Story 003: Kiểm tra & xác nhận `SafeArea/Top/Bottom` trong `InGameCanvas.prefab` trên 3 độ phân giải (`1080×2340`, `1080×1920`, `1536×2048`), `unity-harness all` PASS (539/539).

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
