<!-- CHECKPOINT -->
Updated: 2026-11-24
Branch: develop
Current story: none
Current task: Hoàn thành trọn vẹn epic gameflow-popups-redesign (4/4 stories Complete) nối Penpot UIKit vào toàn bộ popup luồng chơi cốt lõi (Win, Lose/Continue/Final, Pause/ConfirmExit, MoreLives/AdsConfirm/Reward)
Next step: game-tasks Docs/production/epics/webgl-build-budget/EPIC.md
Blocked on: nothing
Files in progress: Assets/Modules/GameFlow/Resources/GameFlow/Popups/NewWinPopup.prefab, Assets/Modules/GameFlow/Resources/GameFlow/Popups/NoMovesPopup.prefab, Assets/Modules/GameFlow/Resources/GameFlow/Popups/LosePopup.prefab, Assets/Modules/GameFlow/Resources/GameFlow/Popups/InGameSettings.prefab, Assets/Modules/GameFlow/Resources/GameFlow/Popups/QuitPopup.prefab, Assets/Modules/GameFlow/Resources/GameFlow/Popups/MoreLives.prefab, Assets/Modules/GameFlow/Resources/GameFlow/Popups/AdsConfirmPopup.prefab, Assets/Modules/GameFlow/Resources/GameFlow/Popups/RewardPopup.prefab
Run result: PASS (rules + compile PASS; Games.Modules.GameFlow.Tests 19/19, Ads.Tests 38/38 PASS; 4 pre-existing failures ở RemainingBoostersIntegrationTests)
Open questions: none
<!-- /CHECKPOINT -->

## Session 2026-11-24 (Part 2)
- Chia 4 story và hoàn thành trọn vẹn 4/4 stories của epic `gameflow-popups-redesign` qua `game-batch-dev` (đối chiếu Penpot & chụp ảnh Play Mode):
  - Story 001: Nối `Popup_Base_Styled`, `Progress_Feature_Bar`, `Button_Primary_Green`, `Button_Ad_CTA`, `HUD_Resource_Coin` vào `NewWinPopup.prefab`, `WinPopup.prefab`, `NewFeaturePopup.prefab` (+ `NewWinPopup.cs`, `WinPopup.cs`).
  - Story 002: Nối UIKit vào `NoMovesPopup.prefab`, `LosePopup.prefab`, `ConfirmFailPopup.prefab`, `RetryPopup.prefab`, `HoldOn.prefab` (giữ nguyên luồng `PlayOnContinue` & Interstitial `LoseLevel`).
  - Story 003: Nối `Popup_Base_Styled`, `Control_Setting_Row`, `Control_Toggle` và nút UIKit vào `InGameSettings.prefab`, `QuitPopup.prefab` (+ `QuitPopup.cs`, không gọi Interstitial `ResumeLevel`).
  - Story 004: Nối UIKit vào `MoreLives.prefab`, `AdsConfirmPopup.prefab`, `RewardPopup.prefab`.

## Session 2026-11-24
- Đồng bộ project memory (`.claude/memory/`) và commit sạch sẽ trên `develop` (`4b2f3d34`, `f841ed29`).
- Chia 5 story và hoàn thành trọn vẹn 5/5 stories của epic `outgame-ui-redesign` qua `game-batch-dev` (đối chiếu trực tiếp Penpot & chụp ảnh Play Mode):
  - Story 001: Nối `Progress_Loading_Bar.prefab` & `LilitaOne-Regular SDF` vào `LoadingPopup.prefab` (dùng bởi `Loading.unity`).
  - Story 002: Nối `HUD_Resource_Coin`, `HUD_Lives`, `Play_Button` (3 trạng thái), `Level_Chain`/`Level_Node`, `Nav_Bottom_Navbar` vào `HomePage.prefab`, `MainLevel.prefab`, `BottomMenu.prefab`, `OutGameManager.prefab` (+ `UILife.cs`, `LevelNode.cs`).
  - Story 003: Nối `Popup_Base_Styled`, `Control_Setting_Row`, `Control_Toggle`, `HUD_Avatar_Frame`, `Control_Input_Field` vào `Settings.prefab`, `InfoPopup.prefab`, `EditInfoPopup.prefab` (+ `SettingToggle.cs`).
  - Story 004: Nối `Leaderboard_Tab_Switch`, `Leaderboard_Rank_Row`, `Leaderboard_My_Row` vào `Leaderboard.prefab` & `leaderboardItem.prefab` (+ `LeaderboardPage.cs`, `LoopLeaderboard.cs`, `LeaderboardItem.cs`, `LeaderboardUiTests.cs`).
  - Story 005: Nối `Popup_Base_Styled`, `Card_Daily_Reward_Slot*`, `Card_Daily_Task_Row`, `Button_Ad_CTA`, `Progress_Feature_Bar` vào `DailyRewardPopup.prefab` & `DailyTasksPopup.prefab` (+ `DailyRewardItem.cs`, `DailyTaskItemView.cs`).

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
