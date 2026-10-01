# Module Iap

Lớp mua hàng trong app, tách khỏi SDK store. Nội dung nằm ở `Assets/Modules/Iap/`, cài bằng `Module.Iap.unitypackage`.
- `Games.Modules.Iap`: luật mua, giá, popup Processing/Failed.
- `Backends/UnityPurchasing`: backend Unity IAP 5.
- `Backends/Amobear`: backend `Amobear.Core.dll`.

Không dùng backend nào thì xoá thư mục backend đó.

## Cần có trước khi import
- `com.electron.eject`, module **Core**, UniTask, TextMeshPro
- Backend Unity IAP: `com.unity.purchasing` 5.x (asmdef `Unity.Purchasing`)
- Backend Amobear: `Amobear.Core.dll` (Auto Reference) + `com.unity.purchasing`
- Không phụ thuộc module nào khác. Popup thành công dùng `IRewardPresenter` (Core).

## Cách dùng
Module cung cấp `IapStore`. Class này cài hai contract Core:
- `IIapStore`: Shop, Monetization… dùng để lấy gói, lấy giá, mua, báo offer đã hiện.
- `IPurchaseRestorer`: nút Restore dùng.

Game dựng module trong composition root (BallSort: `IapComposition`):
```csharp
var store = new IapStore(new UnityIapBackend(), catalog, fulfillment, observer);
EjectService<IIapStore>.Register(store);
EjectService<IPurchaseRestorer>.Register(store);
store.Start();
```
**Đổi backend:** thay `new UnityIapBackend()` bằng `new AmobearIapBackend(where => ...)`. Tham số là hàm đổi `PurchaseWhere` thành chuỗi `pos` mà Amobear dùng để tracking. Nếu viết backend mới, chỉ cần cài `IIapBackend`.

## Port game phải cài
- `IIapCatalog`: danh sách product id, `IapPackInfo` (coin/booster/phút mạng/giá/`OneTime`), reward của gói, `Version` + `Changed` khi config đổi. Module có sẵn bản cài `RemoteIapCatalog` (xem mục Catalog), game chỉ tự viết khi catalog không đến từ remote config.
- `IIapFulfillment.Grant(productId, rewards, receipt, reason)`: trả thưởng và ghi lịch sử mua. `reason` gồm:
  - `Purchase`: mua trong phiên.
  - `Replay`: giao dịch cũ phát lại lúc mở app.
  - `Restore`: chỉ trả quyền vĩnh viễn.
  - `OwnedSync`: chỉ ghi lịch sử, không có reward.
- `IIapPurchaseObserver` (có thể null): tracking offer đã hiện, mua, thất bại; `PurchaseConfirmed` để verify doanh thu.
- Core cần có sẵn: `IGamePopup`, `IRewardPresenter`, `IGamePurchaseHistory`, `IUiAnalytics`.

## Catalog
`new RemoteIapCatalog(remoteKey, defaultEncoded)` đọc chuỗi gói từ remote config qua `IGameRemoteConfig` (Core), rơi về `defaultEncoded` khi remote trống hoặc chưa có. Nạp lại khi `IGameRemoteConfig.Generation` đổi, báo `Changed` theo `IGameRemoteConfig.Fetched`.
Định dạng (`IapBundleCodec`): chuỗi Gzip + Base64 (`GzipStringHelper` của Core), giải ra các gói ngăn bằng `|`, mỗi gói `productId-giá-oneTime-coin-booster-mạng`: `giá` là USD (dấu chấm), `oneTime` là 0/1, `coin` tính theo nghìn, `booster` là số lượng mỗi loại Booster1..4, `mạng` tính theo giờ; 2 trường cuối có thể bỏ.
Reward của gói (`IapBundle.Rewards`): product id chứa `remove_ads` được thêm `RemoveAds`, rồi coin, 4 booster, phút mạng vô hạn.
BallSort: `IapComposition` truyền key `SHOP` và chuỗi mặc định.

## Luật mua (nằm trong module, backend nào cũng như nhau)
- Luôn confirm đơn lạ (không có trong catalog). Nếu không, iOS phát lại mãi và chặn các lượt mua sau bằng `DuplicateTransaction`.
- Đơn thuộc lượt bấm mua trong phiên thì hiện popup "Purchase Success!". Đơn phát lại thì trả thưởng im lặng.
- Restore chỉ trả reward `RemoveAds`, và chỉ ghi quyền cho gói `OneTime`. Coin/booster của gói một lần không được nhận lại.
- Gói `OneTime` được đăng ký với store là NonConsumable.
- Popup Processing tự tắt sau 60s. Người dùng tự huỷ thanh toán thì không hiện popup lỗi.

## Resources
Popup nằm ở `Resources/Iap/Popups/` (`[PopupPath("Iap/Popups/...")]`). Không đổi tên hay dời file.

## Lưu ý backend Amobear
- Mọi hàm của DLL đều bị chặn bởi `AmobearLicense.IsLicensed`. Trên Editor chưa có license, DLL log "Verify Game Fail" và không mua được.
- DLL tự confirm và tự chống trùng giao dịch. Backend chỉ báo "sẵn sàng" khi store trả về giá thật.
- DLL không phân biệt được đơn chưa finish với quyền đã sở hữu. Vì vậy callback của gói `OneTime` ngoài lượt mua chỉ được ghi quyền (không trả coin), để cài lại máy không farm được.
