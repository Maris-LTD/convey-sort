# Module Daily Reward

Khung setup cho hệ thống điểm danh hàng ngày (chu kỳ 7 ngày). Logic nhận thưởng và UI sẽ được triển khai tiếp.

## Cần có trước khi import
- `com.electron.eject` (git electron-game-kit, `?path=com.electron.eject`)
- module **Core** (`Module.Core.unitypackage`)
- `com.unity.ugui`
- TextMeshPro (trong `com.unity.ugui`)
- DOTween (đã chạy DOTween Setup để sinh asmdef `DOTween.Modules`)
- `com.cysharp.unitask`

## Bật module
Module đã được thêm vào `ModuleInstaller.cs`:

```csharp
new Games.Modules.DailyReward.DailyRewardModule(),
```

Tháo: xoá thư mục `Assets/Modules/DailyReward/`, compiler báo lỗi đúng dòng trên, xoá dòng đó.

## Cấu trúc
- `Scripts/DailyRewardModule.cs` — `ILiveOpsModule` + `IModuleSaveOwner`, id `dailyreward`.
- `Scripts/DailyRewardConfig.cs` — `ScriptableObject` cấu hình chu kỳ và danh sách quà (menu `Games/DailyReward/DailyRewardConfig`).
- `Scripts/Data/DailyRewardSaveData.cs` — dữ liệu lưu qua `IModuleSaveStore`.
- `Scripts/DailyRewardIds.cs` — `ModuleId` và `Source` dùng khi grant quà.
- `Tests/Editor/` — assembly EditMode test của module.

## Resources
Mọi đường dẫn `Resources.Load` / `[PopupPath]` của module đặt dưới `DailyReward/`. Chưa có prefab/popup trong bản setup này.

## Cấu hình
Tạo asset `DailyRewardConfig` trong `Data/` (hoặc thư mục Resources) và gán `cycleDays`, `startAtLevel`, `rewards` theo thiết kế. Phần tử thứ `i` trong `rewards` tương ứng ngày `i` của chu kỳ.
