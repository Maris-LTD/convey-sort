# Module DailyBonus

Cài: import `Module.DailyBonus.unitypackage`, nội dung nằm ở `Assets/Modules/DailyBonus/`.

## Cần có trước khi import
- `com.electron.eject` (git electron-game-kit, `?path=com.electron.eject`)
- module **Core** (`Module.Core.unitypackage`)
- `com.unity.ugui`
- TextMeshPro (trong `com.unity.ugui`)
- DOTween (đã chạy DOTween Setup để sinh asmdef `DOTween.Modules`)
- Spine runtime (spine-unity + spine-csharp, trong `Assets/Spine`)
- ChocDino UIFX (+ UIFX-TMP)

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

## Cấu hình
`Data/DailyBonusConfig.asset` (`DailyBonusConfig`), được `HomeDailyBonus.prefab` tham chiếu qua `DailyBonusStep`: level mở, số ngày tối đa, ngưỡng hoạt động D0/D1+, pool quà 8 ô filler, và `rewardRules` (ngưỡng mạng/coin/booster, các mức coin, số phút mạng vô hạn, danh sách booster). `debugAlwaysShow`/`debugForceExceptionCase` chỉ có tác dụng trong Editor và bản development build.

## Đổi art theo game
Art mặc định (bản BallSort) nằm trong `Art/`, prefab trong `Prefabs/` và `Resources/`; sửa thẳng tại chỗ. `Art/Common` và `Prefabs/Common` là phần mang từ game sang.
Khi cần nhận bản sửa lỗi: import lại gói nhưng chỉ tích các file `.cs`, để không đè art đã sửa.
