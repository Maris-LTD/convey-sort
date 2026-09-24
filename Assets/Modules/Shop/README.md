# Module Shop

Module gồm:
- Trang Shop (`ShopPage`).
- Popup `MiniShopPopup`.
- Gói bán trong màn thua (`LoseGameShop`), kèm pager và indicator.
- Thẻ gói `ShopItem`, cùng các behaviour: `RemoveAdsPackBehaviour`, `OneTimeBuyPackBehaviour`, `RevivePackBehaviour`.
- Offer hồi sinh (`ReviveOfferService` + `ReviveOfferCountdown`).

Nội dung nằm ở `Assets/Modules/Shop/`, cài bằng `Module.Shop.unitypackage`.

## Cần có trước khi import
- `com.electron.eject`, module **Core**, `com.unity.ugui`, TextMeshPro, DOTween (`DOTween.Modules`)
- Không phụ thuộc module nào khác. Mọi thao tác mua đi qua `IIapStore` (Core); module **Iap** là một bản cài sẵn của contract này, nhưng không bắt buộc.

## Game phải đăng ký (Eject)
Contract Core: `IIapStore`, `IGamePurchaseHistory` (`HasPurchased`, `HasPurchasedMatching`, `HighestPurchasePrice`, `TryGetLastPurchase`), `IGameUserData` (`Level`), `IGamePopup`, `IModuleUiRegistry`, `IUiAnalytics`.

Module cung cấp, game đăng ký trong composition root (BallSort: `ServiceRegister`, `ModuleInstaller`, `GameplayBoostrap`):
```csharp
EjectService<IShopEntry>.Register(new ShopEntry());
new ShopModule()
EjectService<IReviveOfferService>.Register(new ReviveOfferService());
```
- `new ShopEntry()` mở MiniShop.
- `new ShopModule()` nằm trong `ModuleInstaller`; khi cài nó tự lắp gói bán vào slot của popup thua.
- `ReviveOfferService` được đăng ký theo scope gameplay.

## Slot
Module lấp slot của module khác:
- `losepopup.offer`, `quitpopup.offer`: module lắp `Resources/Shop/Slots/LoseGameShop_*`. `LoseGameShop` cài `ILoseOfferContent` (Core).

Slot của module để game lấp (thiếu thì chỗ đó trống, không lỗi):
- `shop.coin_hud`: HUD coin ở đầu trang Shop. BallSort: `Resources/UI/Slots/ShopPageCoin`.
- `minishop.coin_hud`: HUD coin trong MiniShop. BallSort: `Resources/UI/Slots/MiniShopCoin`.

Hai prefab của BallSort ở trên là variant của `Prefabs/UI/Coin.prefab`, tắt `isOpenShop` và co giãn vừa slot.

## Dữ liệu gói
- `ShopItem` giữ `productId` trong prefab. Lúc `SetUp` nó lấy coin, booster, phút mạng, giá và `OneTime` từ `IIapStore.TryGetPack`. Nếu store không có gói đó thì giữ số liệu đã lưu trong prefab.
- Giá hiển thị lấy từ `IIapStore.TryGetLocalizedPrice`, không có thì hiện `giá$` theo config.
- `where` gửi cho analytics do container quyết định: `ShopPage` là `Shop`, `MiniShopPopup` là `MiniShop`, `LoseGameShop` là `OutOfMovesPopup`.

## Resources và prefab
- Popup: `Resources/Shop/Popups/MiniShop` (`[PopupPath("Shop/Popups/MiniShop")]`).
- Slot: `Resources/Shop/Slots/`. Không đổi tên hay dời file trong `Resources/Shop/`.
- `Prefabs/`: thẻ gói (`CoinPack`, `BundlePack` và các variant), `Shop.prefab` (trang Shop), `LoseGameShop.prefab`.
- Trang Shop nằm trong bố cục Home của game (BallSort: `Prefabs/OutGame/PageRoot.prefab` lồng `Shop.prefab`).

## Đổi art theo game
Art mặc định (bản BallSort) nằm trong `Art/Common`; sửa thẳng tại chỗ. Font lấy qua `ThemedText`/`UiThemeConfig` như các module khác.
Khi cần nhận bản sửa lỗi: import lại gói nhưng chỉ tích các file `.cs`, để không đè art đã sửa.
