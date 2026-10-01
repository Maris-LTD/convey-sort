# Module WelcomeBack

Cài: import `Module.WelcomeBack.unitypackage`, nội dung nằm ở `Assets/Modules/WelcomeBack/`.

## Cần có trước khi import
- `com.electron.eject` (git electron-game-kit, `?path=com.electron.eject`)
- module **Core** (`Module.Core.unitypackage`)

## Bật module
Thêm vào danh sách trong `ModuleInstaller.cs` của game:

```csharp
new Games.Modules.WelcomeBack.WelcomeBackModule(),
```

Tháo: xoá thư mục `Assets/Modules/WelcomeBack/`, compiler báo lỗi đúng dòng trên, xoá dòng đó.

## Slot game phải có
Đặt `UiSlot` (hoặc `HomeEntryStepSlot` cho `home.entry.*`) với các id sau; thiếu slot thì phần UI đó không hiện, không lỗi:
- `home.entry.welcomeback`

## Cấu hình
`Resources/WelcomeBack/WelcomeBackConfig.asset` (`WelcomeBackConfigTable`): tiêu đề popup thưởng và danh sách tier (khoảng giờ offline, giới hạn nhận trọn đời/theo tháng, coin, phút mạng, booster 1–4). Thiếu asset thì không tier nào khớp và module không phát thưởng.

## Đổi art theo game
Art mặc định (bản BallSort) nằm trong `Art/`, prefab trong `Prefabs/` và `Resources/`; sửa thẳng tại chỗ. `Art/Common` và `Prefabs/Common` là phần mang từ game sang.
Khi cần nhận bản sửa lỗi: import lại gói nhưng chỉ tích các file `.cs`, để không đè art đã sửa.
