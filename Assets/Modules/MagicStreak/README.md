# Module MagicStreak

Cài: import `Module.MagicStreak.unitypackage`, nội dung nằm ở `Assets/Modules/MagicStreak/`.

## Cần có trước khi import
- `com.electron.eject` (git electron-game-kit, `?path=com.electron.eject`)
- `com.games.core` (Games.Core)
- `com.unity.ugui`
- TextMeshPro (trong `com.unity.ugui`)
- DOTween (đã chạy DOTween Setup để sinh asmdef `DOTween.Modules`)
- ChocDino UIFX + UIFX-TMP
- DOTween Pro (DOTweenAnimation)

## Bật module
Thêm vào danh sách trong `ModuleInstaller.cs` của game:

```csharp
new Games.Modules.MagicStreak.MagicStreakModule(),
```

Tháo: xoá thư mục `Assets/Modules/MagicStreak/`, compiler báo lỗi đúng dòng trên, xoá dòng đó.

## Slot game phải có
Đặt `UiSlot` (hoặc `HomeEntryStepSlot` cho `home.entry.*`) với các id sau; thiếu slot thì phần UI đó không hiện, không lỗi:
- `holdon.crown`
- `home.entry.magicstreak`
- `home.entry.magicstreak_fly`
- `home.top_bar`
- `losepopup.streak`
- `winpopup.extra`
- `winpopup.legacy_extra`

## Resources
Mọi đường dẫn `Resources.Load` / `[PopupPath]` của module bắt đầu bằng `MagicStreak/`. Không đổi tên hay dời file trong `Resources/MagicStreak/`.

## Đổi art theo game
Sửa thẳng sprite trong `Art/` hoặc prefab trong `Prefabs/`, `Resources/`. Font và style chữ lấy từ `UiThemeConfig` của game, icon tiền tệ/booster lấy từ `IRewardIconProvider` của game.
Vài Image còn trỏ sprite nằm ngoài module (thư mục art của BallSort); ở game mới các ô đó sẽ trống, gán art của game vào.
Khi cần nhận bản sửa lỗi của module: import lại gói nhưng chỉ tích chọn các file `.cs`, để không đè art đã sửa.

## Còn phụ thuộc code/prefab của BallSort
Prefab của module vẫn gắn các thứ sau từ project BallSort. Game mới phải có chúng (cùng GUID) hoặc thay thế, nếu không sẽ thành Missing Script / Missing Prefab:
- script `ButtonAnimator`
- script `MyButton`
- script `TMPArchText`
- script `SafeArea`
- script `FXSpawner`
- script `HoldOnResourceItem`
- prefab `Assets/Prefabs/Buttons/GreenButton.prefab`
- prefab `Assets/Art/VFX/prefab/Ball-sort/UI-Reward Claim UI.prefab`
