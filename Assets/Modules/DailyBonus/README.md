# Module DailyBonus

Cài: import `Module.DailyBonus.unitypackage`, nội dung nằm ở `Assets/Modules/DailyBonus/`.

## Cần có trước khi import
- `com.electron.eject` (git electron-game-kit, `?path=com.electron.eject`)
- `com.games.core` (Games.Core)
- `com.unity.ugui`
- TextMeshPro (trong `com.unity.ugui`)
- DOTween (đã chạy DOTween Setup để sinh asmdef `DOTween.Modules`)
- Spine runtime (spine-unity + spine-csharp)
- ChocDino UIFX + UIFX-TMP

## Bật module
Thêm vào danh sách trong `ModuleInstaller.cs` của game:

```csharp
new Games.Modules.DailyBonus.DailyBonusModule(),
```

Tháo: xoá thư mục `Assets/Modules/DailyBonus/`, compiler báo lỗi đúng dòng trên, xoá dòng đó.

## Slot game phải có
Đặt `UiSlot` (hoặc `HomeEntryStepSlot` cho `home.entry.*`) với các id sau; thiếu slot thì phần UI đó không hiện, không lỗi:
- `home.entry.dailybonus`
- `home.modules`

## Resources
Mọi đường dẫn `Resources.Load` / `[PopupPath]` của module bắt đầu bằng `DailyBonus/`. Không đổi tên hay dời file trong `Resources/DailyBonus/`.

## Đổi art theo game
Sửa thẳng sprite trong `Art/` hoặc prefab trong `Prefabs/`, `Resources/`. Font và style chữ lấy từ `UiThemeConfig` của game, icon tiền tệ/booster lấy từ `IRewardIconProvider` của game.
Khi cần nhận bản sửa lỗi của module: import lại gói nhưng chỉ tích chọn các file `.cs`, để không đè art đã sửa.

## Còn phụ thuộc code/prefab của BallSort
Prefab của module vẫn gắn các thứ sau từ project BallSort. Game mới phải có chúng (cùng GUID) hoặc thay thế, nếu không sẽ thành Missing Script / Missing Prefab:
- script `ButtonAnimator`
- script `MyButton`
- script `TMPArchText`
- prefab `Assets/Prefabs/ItemReward/RewardItem.prefab`
