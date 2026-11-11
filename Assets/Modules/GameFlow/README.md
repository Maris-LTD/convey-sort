# Module GameFlow

Khung app ngoài gameplay: hệ popup (`PopupManager`), Home (trang, tab, vuốt, chuỗi level, nút Play, chuỗi bước khi vào Home, chặn mất mạng), HUD (coin, mạng, avatar), popup kết quả màn chơi (Win/NewWin/NoMoves/Lose/ConfirmFail/Quit/Retry/MoreLives/InGameSettings/AdsConfirm), popup chung (Settings/Info/EditInfo/Rate/Notify/Warning/Loading/NewFeature/Reward/WeeklyReward/NoInternet) và hiệu ứng bay thưởng (RewardFly). Cài: import `Module.GameFlow.unitypackage`, nội dung nằm ở `Assets/Modules/GameFlow/`.

## Cần có trước khi import
- `com.electron.eject` (git electron-game-kit, `?path=com.electron.eject`)
- module **Core** (`Module.Core.unitypackage`)
- `com.unity.ugui`, TextMeshPro, Input System
- DOTween + DOTween Pro (asmdef `DOTween.Modules`, `DOTweenPro.Scripts`)
- Spine (`spine-csharp`, `spine-unity`)
- Google Play Review (`Google.Play.Common`, `Google.Play.Review`) — chỉ dùng trên Android
- Không phụ thuộc module nào khác. Âm thanh/rung/toast đi qua contract Core; module **Feedback** là một bản cài sẵn nhưng không bắt buộc.

## Game phải đăng ký (Eject)
Contract Core (`Games.Core.Services`): `IGameUserData`, `IGameCoinData`, `IGameLiveData`, `IGameAds`, `IGameAudio`, `IGameHaptic`, `IGameToast`, `IFeedbackSettings`, `IUiFeedback`, `IUiAnalytics`, `IGameRemoteConfig`, `IAvatarProvider`, `IPlayerActivityLog`, `IGamePurchaseHistory`, `IRemoveAdsGate`, `IRewardDisplayState`, `IRewardIconProvider`, `IGameRewardCache`, `IGameContextService`, `IShopEntry`, `INotificationPermission`, `IPurchaseRestorer`, `IModuleUiRegistry`.

Port riêng của module (`Games.Modules.GameFlow`), game cài:
- `ILevelSession`: level kế/chơi lại/về Home/hồi sinh, độ khó của level (`LevelDifficulty`: `GetDifficulty` cho level ĐANG chơi — popup thắng/thua; `PeekDifficulty` cho nút Play ở Home — chỉ xem trước, không được tính là đã vào level; `LevelsChanged` báo nội dung level vừa đổi giữa phiên để nút Play vẽ lại; `LevelsReady` = nội dung đã sẵn sàng để xem trước — chưa thì nút Play chờ rồi tự vẽ lại một lần), cờ tutorial, báo thua, và `NextContinueBonus` — số hiện trên nút hồi sinh của `NoMovesPopup` ("+N"), phải khớp đúng lượng game cộng ở lượt hồi sinh kế tiếp. BallSort: `LevelSessionAdapter` (3 lượt đầu +4, sau đó +2).
- `IGameplayHost`: phần gameplay mà luồng màn chơi cần — cổng tải level (`EnsureLevelReady`, `NotifyPlayerAt`), cờ build (`OutGameEnabled`), level test đang chờ (`HasPendingTestLevel`), mốc quick-spam (`QuickSpamLevel`), báo bắt đầu/thắng/thoát level (tracking, nhạc level) và `SubscribeLevelResults` để `InGameManager` nghe thắng/thua/chơi lại từ event gameplay của game. BallSort: `GameplayHostAdapter`.
- `ILevelTransition` (tuỳ chọn): hiệu ứng chuyển sang level kế ở các level quick-spam; gán component cài interface này vào `InGameManager.nextLevelTransition`, để trống thì vào thẳng level kế. BallSort: `LevelSlideController`.
- `ILoseOfferContent` (Core `Games.Core.Ui`, tuỳ chọn): component nằm trong slot `losepopup.offer`/`quitpopup.offer`, popup thua gọi `OnShown()` và nghe `OnRevivePurchased`. module **Shop**: `LoseGameShop`.

Module tự cung cấp: `ILevelFlowService` + `IGameContextService` (`PlaySceneController`), `IGameNavigationService` (`InGameManager`), `IGamePopup` (component `GamePopup` + `PopupManager` đặt cạnh `EjectScope` ở scene khởi động), `IRewardFly` (`EjectService<IRewardFly>.Register(new RewardFlyAdapter())` trong composition root). Scene có Home cần `RewardFlyBootstrap` + `RewardFlyAnimator`.

## Hằng số module tự giữ
- `GameFlowConfig`: đọc remote config qua `IGameRemoteConfig` với các key `WinCoin`, `HardMultiplier`, `SuperHardMultiplier`, `LevelTox2WinReward`, `CoinContinue`, `CoinRefillLives`, `LevelForcePlay`, `DefaultCoin`, `BlockNoInternet`, `AdsConfirmLevel` (level hiện `AdsConfirmPopup`, mặc định 15), `RemoveAdsProductKey` (chuỗi con của product id gói bỏ quảng cáo, mặc định `remove_ads`). Game đọc các giá trị này qua `GameFlowConfig`, không định nghĩa lại.
- `GameFlowAds`: tên placement quảng cáo gửi cho `IGameAds` (`Victory`, `PlayOnContinue`, `RefillLives`, `WinLevel`, `LoseLevel`, `TryLevelAgain`, `ResumeLevel`, `QuitLevel`).
- `GameFlowSfx`: id âm thanh (int) gửi cho `IGameAudio.PlaySfx`, đọc từ `Resources/GameFlow/GameFlowSfxConfig.asset` — mỗi game sửa asset này cho khớp bảng âm thanh của mình (field có `[SfxId]`). Thiếu asset thì dùng id mặc định của BallSort. Tiếng click nút đi qua `IUiFeedback.PlayClickSound`.
- `GameFlowAnalytics`: element id/source/sink gửi cho `IUiAnalytics` và `IGameCoinData`.
- Sự kiện Core: phát `PageOpenedEvent` mỗi lần mở trang Home.

## Slot
Slot nằm trong popup của module, game hoặc module khác lấp bằng `IModuleUiRegistry.Provide`; thiếu thì phần đó không hiện, không lỗi:
- `losepopup.offer`, `quitpopup.offer` — gói bán trong màn thua (module **Shop** tự lắp `Shop/Slots/LoseGameShop_*`)
- `ingamesettings.tools` — nút mở bảng test (BallSort: `Resources/UI/Slots/InGameSettingsTestButton`)
- `losepopup.streak`, `holdon.crown`, `winpopup.extra`, `winpopup.legacy_extra` — dành cho module live-ops

## Luồng màn chơi
`Scripts/Level`: `PlaySceneController` chuyển Home ↔ màn chơi và giữ cổng force-play (`GameFlowConfig.LevelForcePlay`); `InGameManager` bắt đầu/chơi lại/thoát level (chơi lại là lượt mới nên cũng qua cổng `EnsureLevelReady`), chọn chuỗi thắng (`WinSequenceController` thường hoặc quick-spam) và mở `NoMovesPopup` khi thua; `WinSequence/*` là các bước dựng chuỗi thắng trong prefab (delay, VFX + âm thanh `[SfxId]`, animation, UnityEvent, hiện popup thắng). Hai component này đặt trong scene/prefab của game (BallSort: `Play.unity`, `Prefabs/InGame/InGameManager.prefab`, `InGameCanvas.prefab`).

## Bố cục Home
Script Home/HUD nằm trong module, còn prefab bố cục Home là của game (BallSort: `Prefabs/OutGame/OutGameManager.prefab`, `HomePage.prefab`, `TabButton.prefab`, `LevelChain.prefab`, `Prefabs/UI/Avatar.prefab`). Khối HUD coin/mạng có sẵn trong module: `Prefabs/Common/Coin.prefab` (`UICoin`, anchor RewardFly id 1) và `Prefabs/Common/Life.prefab` (`UILife`, anchor RewardFly id 4). Id trang dùng `PageIds` (`Home`, `Shop`, `Leaderboard`, `Journey`).

## Resources
Mọi `[PopupPath]` của module bắt đầu bằng `GameFlow/Popups/`. Avatar nằm ở `Resources/GameFlow/Avatars/<id>.png` (tên file là id số), `AvatarDatabase` load cả thư mục; game bọc nó thành `IAvatarProvider` (BallSort: `AvatarProviderAdapter`). Không đổi tên hay dời file trong `Resources/GameFlow/`.
`RewardPopup` xếp các loại thưởng trong danh sách `secondRowItems` (prefab, mặc định `Booster1..4`) xuống hàng thứ hai.

## Đổi art theo game
Art mặc định (bản BallSort) nằm trong `Art/`, prefab trong `Prefabs/` và `Resources/`; sửa thẳng tại chỗ. `Art/Common` và `Prefabs/Common` là phần mang từ game sang. `Data/FeatureDatabase.asset` là danh sách tính năng mở theo level của BallSort.
Font chữ không đi kèm: text gắn `ThemedText` lấy font và style từ `UiThemeConfig` của game lúc chạy; text còn lại trỏ tới font của BallSort, ở game mới sẽ rơi về font mặc định của TextMeshPro cho tới khi gán font của game.
Khi cần nhận bản sửa lỗi: import lại gói nhưng chỉ tích các file `.cs`, để không đè art đã sửa.
