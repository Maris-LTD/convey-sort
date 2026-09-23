# Module WelcomeBack

Cài: import `Module.WelcomeBack.unitypackage`, nội dung nằm ở `Assets/Modules/WelcomeBack/`.

## Cần có trước khi import
- `com.electron.eject` (git electron-game-kit, `?path=com.electron.eject`)
- `com.games.core` (Games.Core)

## Bật module
Thêm vào danh sách trong `ModuleInstaller.cs` của game:

```csharp
new Games.Modules.WelcomeBack.WelcomeBackModule(),
```

Tháo: xoá thư mục `Assets/Modules/WelcomeBack/`, compiler báo lỗi đúng dòng trên, xoá dòng đó.

## Slot game phải có
Đặt `UiSlot` (hoặc `HomeEntryStepSlot` cho `home.entry.*`) với các id sau; thiếu slot thì phần UI đó không hiện, không lỗi:
- `home.entry.welcomeback`

## Đổi art theo game
Sửa thẳng sprite trong `Art/` hoặc prefab trong `Prefabs/`, `Resources/`. Font và style chữ lấy từ `UiThemeConfig` của game, icon tiền tệ/booster lấy từ `IRewardIconProvider` của game.
Khi cần nhận bản sửa lỗi của module: import lại gói nhưng chỉ tích chọn các file `.cs`, để không đè art đã sửa.
