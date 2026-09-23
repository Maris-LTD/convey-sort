# Module Monetization

Cài: import `Module.Monetization.unitypackage`, nội dung nằm ở `Assets/Modules/Monetization/`.

## Cần có trước khi import
- `com.electron.eject` (git electron-game-kit, `?path=com.electron.eject`)
- `com.games.core` (Games.Core)
- `com.unity.ugui`
- `com.cysharp.unitask`
- ChocDino UIFX (ShineFilter)

## Bật module
Thêm vào danh sách trong `ModuleInstaller.cs` của game:

```csharp
new Games.Modules.Monetization.MonetizationModule(),
```

Tháo: xoá thư mục `Assets/Modules/Monetization/`, compiler báo lỗi đúng dòng trên, xoá dòng đó.

## Slot game phải có
Đặt `UiSlot` (hoặc `HomeEntryStepSlot` cho `home.entry.*`) với các id sau; thiếu slot thì phần UI đó không hiện, không lỗi:
- `home.entry.offers`
- `home.offer_rail`

## Resources
Mọi đường dẫn `Resources.Load` / `[PopupPath]` của module bắt đầu bằng `Monetization/`. Không đổi tên hay dời file trong `Resources/Monetization/`.

## Đổi art theo game
Sửa thẳng sprite trong `Art/` hoặc prefab trong `Prefabs/`, `Resources/`. Font và style chữ lấy từ `UiThemeConfig` của game, icon tiền tệ/booster lấy từ `IRewardIconProvider` của game.
Vài Image còn trỏ sprite nằm ngoài module (thư mục art của BallSort); ở game mới các ô đó sẽ trống, gán art của game vào.
Khi cần nhận bản sửa lỗi của module: import lại gói nhưng chỉ tích chọn các file `.cs`, để không đè art đã sửa.

## Còn phụ thuộc code/prefab của BallSort
Prefab của module vẫn gắn các thứ sau từ project BallSort. Game mới phải có chúng (cùng GUID) hoặc thay thế, nếu không sẽ thành Missing Script / Missing Prefab:
- script `ButtonAnimator`
- script `MyButton`
- script `TMPArchText`
- script `SfxPlay`
- script `ShopItem`
- prefab `Assets/Prefabs/Shop/Starter Pack.prefab`
- prefab `Assets/Prefabs/Shop/NoAdsPack Variant.prefab`
- prefab `Assets/Prefabs/Shop/NoAdsBundle Variant.prefab`
- prefab `Assets/Resources/UI/Popups/Notify.prefab`
