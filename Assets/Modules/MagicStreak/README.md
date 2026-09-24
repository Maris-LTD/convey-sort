# Module MagicStreak

Cài: import `Module.MagicStreak.unitypackage`, nội dung nằm ở `Assets/Modules/MagicStreak/`.

## Cần có trước khi import
- `com.electron.eject` (git electron-game-kit, `?path=com.electron.eject`)
- module **Core** (`Module.Core.unitypackage`)
- `com.unity.ugui`
- TextMeshPro (trong `com.unity.ugui`)
- DOTween (đã chạy DOTween Setup để sinh asmdef `DOTween.Modules`)
- `com.unity.render-pipelines.universal`
- DOTween Pro
- `com.coffee.ui-particle`
- ChocDino UIFX (+ UIFX-TMP)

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

## Cấu hình
`Resources/MagicStreak/MagicStreakConfig.asset` (`MagicStreakConfig`): level mở event (`triggerLevel`), thời lượng event (`eventDurationHours`), hệ số nhân theo chuỗi thắng (`streakMultipliers`, độ dài mảng = chuỗi tối đa) và bảng mốc thưởng (`milestones`: điểm cần + danh sách quà). Editor và bản build dùng chung một bảng. Thiếu asset thì module chạy với bảng rỗng.

## Đổi art theo game
Art mặc định (bản BallSort) nằm trong `Art/`, prefab trong `Prefabs/` và `Resources/`; sửa thẳng tại chỗ. `Art/Common` và `Prefabs/Common` là phần mang từ game sang.
Khi cần nhận bản sửa lỗi: import lại gói nhưng chỉ tích các file `.cs`, để không đè art đã sửa.

## Tham chiếu hỏng có sẵn từ BallSort
- `Assets/Assets/Sprite/store-icon-coin-5.asset`
