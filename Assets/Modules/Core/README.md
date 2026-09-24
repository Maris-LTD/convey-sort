# Core

Cài: import `Module.Core.unitypackage`, nội dung nằm ở `Assets/Modules/Core/`.

## Cần có trước khi import
- `com.electron.eject` (git electron-game-kit, `?path=com.electron.eject`)
- `com.unity.ugui`
- DOTween (đã chạy DOTween Setup để sinh asmdef `DOTween.Modules`)
- `com.cysharp.unitask`
- TextMeshPro (trong `com.unity.ugui`)

## Game phải đăng ký (Eject) trước khi module chạy
Các interface trong `Services/`, `Ui/` và `Economy/` mà module dùng: `IUiTheme`, `IModuleSaveStore`, `IModulePrefs`, `IModuleUiRegistry`, `IGamePopup`, `IGameAudio`, `IUiFeedback`, `IVfxSpawnService`, `IAvatarProvider`, `IIapStore`, `IRewardItemFactory`, `IRewardIconProvider`, `IRewardPresenter`, `IRewardFly`, `IGameHaptic`, `IGameToast`, `IFeedbackSettings`, `IGameAds`, `IShopEntry`, `INotificationPermission`, `IPurchaseRestorer`, `IGameContextService`, `IGameRewardCache`… (xem `ServiceRegister` của BallSort làm mẫu). Thiếu interface nào thì chỗ dùng nó báo NullReference khi chạy.

## Có sẵn trong Core
- Nút: `MyButton` (âm click qua `IUiFeedback`), `ButtonAnimator` (rung qua `IUiFeedback`), prefab `GreenButton`, `BlueButton`.
- Phần thưởng: `RewardItemUI` + prefab `RewardItem` + `RewardItemSizeData`.
- Slot/trang: `UiSlot`, `HomeEntryStepSlot`, `PageInputGate`, `PageSwipeGate`, `SafeArea`, `ThemedText`, `TMPArchText`, `SfxPlay`, `FXSpawner`, `HoldOnResourceItem`, `HoldToBoardButton` (giữ nút để làm mờ popup cha; tự tìm CanvasGroup của `PopupBase` gần nhất nếu chưa gán).

## Đổi art theo game
Art mặc định (bản BallSort) nằm trong `Art/`, prefab trong `Prefabs/` và `Resources/`; sửa thẳng tại chỗ. `Art/Common` và `Prefabs/Common` là phần mang từ game sang.
Font chữ không đi kèm: text gắn `ThemedText` lấy font và style từ `UiThemeConfig` của game lúc chạy; text còn lại trỏ tới font của BallSort, ở game mới sẽ rơi về font mặc định của TextMeshPro cho tới khi gán font của game.
Khi cần nhận bản sửa lỗi: import lại gói nhưng chỉ tích các file `.cs`, để không đè art đã sửa.
