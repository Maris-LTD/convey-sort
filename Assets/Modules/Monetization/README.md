# Module Monetization

Cài: import `Module.Monetization.unitypackage`, nội dung nằm ở `Assets/Modules/Monetization/`.

## Cần có trước khi import
- `com.electron.eject` (git electron-game-kit, `?path=com.electron.eject`)
- module **Core** (`Module.Core.unitypackage`)
- `com.unity.ugui`
- `com.cysharp.unitask`
- TextMeshPro (trong `com.unity.ugui`)
- ChocDino UIFX (+ UIFX-TMP)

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
Art mặc định (bản BallSort) nằm trong `Art/`, prefab trong `Prefabs/` và `Resources/`; sửa thẳng tại chỗ. `Art/Common` và `Prefabs/Common` là phần mang từ game sang.
Font chữ không đi kèm: text gắn `ThemedText` lấy font và style từ `UiThemeConfig` của game lúc chạy; text còn lại trỏ tới font của BallSort, ở game mới sẽ rơi về font mặc định của TextMeshPro cho tới khi gán font của game.
Khi cần nhận bản sửa lỗi: import lại gói nhưng chỉ tích các file `.cs`, để không đè art đã sửa.
