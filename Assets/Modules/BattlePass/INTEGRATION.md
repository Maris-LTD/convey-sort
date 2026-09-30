# Tích hợp module BattlePass sang dự án khác

Tài liệu này dành cho người mang `Assets/Modules/BattlePass` sang một game khác. `README.md` là bản tra cứu nhanh (API, state, config). File này là **quy trình từng bước** và liệt kê những thứ **nằm ngoài module** mà game đích phải tự có.

> **Game đích chưa có hệ module (không có `Games.Core`, `GameFlow`)?** Đọc §9 trước. Core luôn phải mang theo, còn GameFlow thì thay bằng vài adapter tự viết.

---

## 0. Checklist nhanh

- [ ] Có đủ package/plugin ở §1.
- [ ] Đã import module Core, rồi mới import BattlePass (§2). Game chưa có hệ module thì làm thêm §9.
- [ ] Đã xử lý các tham chiếu art chéo module (§2.3).
- [ ] Đã thêm 1 dòng vào `ModuleInstaller` (§3.1).
- [ ] Đã đăng ký đủ service mà module `[Inject]` (§3.2).
- [ ] Game publish `LevelStartedEvent` và `LevelCompletedEvent` có `Difficulty` (§3.3).
- [ ] IAP: product `battle_pass_premium` có trong catalog và fulfillment gọi handler registry (§3.4).
- [ ] Perks: game hỗ trợ trần mạng động và profile vàng, hoặc cài bản rỗng (§3.5).
- [ ] UI: đặt 4 slot (§4.1), tạo reward fly cho key (§4.2), hiển thị khung vàng (§4.3).
- [ ] Remote config: tạo 5 key (§5).
- [ ] Smoke test qua overlay debug `BP` (§7).

---

## 1. Phụ thuộc

| Loại | Tên | Ghi chú |
|---|---|---|
| Package | `com.electron.eject` | DI + `EjectService<T>`. Git electron-game-kit, `?path=com.electron.eject`. |
| Package | uGUI, TextMeshPro | asmdef tham chiếu `UnityEngine.UI`, `Unity.TextMeshPro`. |
| Plugin | UniTask | Core cần (BattlePass không dùng trực tiếp). |
| Plugin | DOTween (có asmdef `DOTween.Modules`) | Tween popup, vòng progress, fly key. Phải bấm *Create ASMDEF* trong DOTween Utility Panel để có `DOTween.Modules`. |
| Plugin | ChocDino UIFX + UIFX-TMP | Chỉ dùng trong prefab (`ShineFilter` ở nút Home, filter tiêu đề ở `BattlePassInfoPopup`). Thiếu thì hiện Missing Script, không lỗi compile. Có thể xoá các component đó. |
| Package | `com.unity.test-framework` | Chỉ để chạy test EditMode ở `Tests/Editor`. Không cần thì xoá thư mục `Tests`. |
| Module | **Core** (`Games.Core`) | **Bắt buộc, luôn mang theo**, kể cả khi game đích chưa có hệ module (§9.1). Chứa mọi contract (`IGameUserData`, `IIapStore`, `UiSlot`, `RewardFlyTarget`, `GreenButton.prefab`…). Bản thân Core phụ thuộc Eject, DOTween, UniTask, TMP. |
| Module | GameFlow | **Không bắt buộc**: không dòng code nào của BattlePass tham chiếu GameFlow. GameFlow chỉ đang cung cấp `IGamePopup`, `IRewardFly` và slot `holdon.crown` (trong `GameFlow/Prefabs/Common/HoldOn.prefab`). Không có GameFlow thì tự viết thay (§9.4). |
| Module | Iap | Cung cấp `IIapStore`. Có thể thay bằng implementation riêng của game. |
| Module | Shop | Không bắt buộc. Chỉ cần nếu muốn bán gói premium trong Shop/MiniShop (§4.4). |

---

## 2. Import

### 2.1 Xuất gói từ dự án nguồn
Chuột phải thư mục `Assets/Modules/BattlePass` → **Export Module Unity Package** (hoặc menu `MNV/Modules/Export All Unity Packages`) → `Builds/ModulePackages/Module.BattlePass.unitypackage`.

### 2.2 Thứ tự import ở dự án đích
plugin (Eject, DOTween, UIFX) → `Module.Core` → các module khác (GameFlow, Iap, Shop…) → `Module.BattlePass`.

### 2.3 Tham chiếu art nằm ngoài module (bắt buộc xử lý)
Một số prefab vẫn mượn asset của module khác và của game. Sang dự án không có các asset này thì sẽ mất sprite hoặc mất controller:

| Asset bị mượn | Dùng ở |
|---|---|
| `Modules/MagicStreak/Art/Shared/{lock-ic, t1, t2, mui-ten, mui-ten2, pass-lv}.png`, `MagicStreak/Art/MagicStreak/tick-ic.png`, `MagicStreak/Art/Common/life-ic2.png` | `ItemReward`, `BattlePassInfoPopup` |
| `Modules/MagicStreak/Prefabs/Common/UI-Reward Claim UI.prefab` | `BattlePassButton` |
| `Modules/Monetization/Art/Common/StarterPackButton.controller` | `BattlePassButton` (Animator) |
| `Modules/Journey/Art/Common/active.png` | `BattlePassButton` (badge) |
| `Modules/GameFlow/Art/Common/life-ic.png` | `BattlePassPremiumPopup` |
| `0 Projects/Sprites/General/{coin, life-ic1, addSlot, undo, shuffle, removeColor}.png` | `ItemReward` (icon quà theo `ItemType`) |
| `Assets/Assets/Texture2D/progress-bar-filler-green.png` | `Art/Shader/RoundSlider.mat` |
| Font `0 Projects/Fonts/FREDOKAONE-REGULAR SDF` + các material outline | mọi prefab (cố ý để lỏng, xem §6) |

Cách xử lý, chọn 1 trong 2:
1. **Trước khi xuất gói (khuyên dùng):** ở dự án nguồn chạy `python docs/tools/localize.py BattlePass --apply` (tool chỉ có trên máy dev vì `docs/` bị gitignore; chạy không `--apply` để xem kế hoạch trước) để copy/move các asset trên vào `BattlePass/Art/Common` và `Prefabs/Common` (giữ hoặc sinh GUID mới), rồi mới xuất gói.
2. **Sau khi import:** mở từng prefab và gán lại sprite hoặc controller bằng art của game đích.

Kiểm tra nhanh sau khi import: tìm `Missing` trong các prefab ở `Resources/BattlePass/` và `Prefabs/ItemReward.prefab`.

---

## 3. Code phía game

### 3.1 Bật module
Trong `ModuleInstaller` của game, thêm vào danh sách module:

```csharp
new Games.Modules.BattlePass.BattlePassModule(debugTools: Global.AppBuildVariant.TestToolsEnabled),
```

- `debugTools = true` sẽ bật overlay nút `BP` (góc trên phải) để test. Build Product thì truyền `false`.
- Module phải **Install trước khi store IAP bắt đầu xử lý đơn** (để router premium kịp đăng ký, xem §3.4).
- Tháo module: xoá thư mục, compiler báo lỗi đúng dòng trên, xoá dòng đó.

### 3.2 Service game phải đăng ký (qua `EjectService<T>` / `ServiceRegister`)

| Contract (Core) | Module dùng để | Ở dự án này do |
|---|---|---|
| `IModuleSaveStore` | lưu save `battlepass` | `PrefsModuleSaveStore` (Core) |
| `IGameRemoteConfig` | đọc 5 key config + event `Fetched` | `GameRemoteConfigAdapter` |
| `IGameUserData` | `Level` (mở khoá), `SetGoldenProfile` | `GameUserData` |
| `IGameLiveData` | `SetMaxLifeBonus` (perk +3 mạng) | `GameUserData` |
| `IRewardGranter` | trao quà claim/settle (source `liveops_event`) | `RewardGranterAdapter` |
| `IIapStore` | giá + mua premium | module Iap (`IapStore`) |
| `IIapProductHandlerRegistry` | nhận callback khi mua xong premium | `IapProductHandlerRegistry` (`IapComposition`) |
| `IModuleUiRegistry` | cắm nút và step vào slot | `ModuleUiRegistry` (Core) |
| `IGamePopup` | mở/đóng popup | `GamePopup` (GameFlow) |
| `IRewardPresenter` | hiện Reward Popup sau claim/settle | `RewardPresenterAdapter` |
| `IRewardFly` | bay key về nút Home | `RewardFlyAdapter` (GameFlow) |
| `IRewardDisplayState` | giữ số hiển thị trong lúc fly | `RewardDisplayStateAdapter` |

Thiếu service UI/IAP/fly thì phần tương ứng im lặng không chạy (các chỗ gọi đều kiểm tra null). Riêng thiếu `IModuleSaveStore` hoặc `IGameRemoteConfig` thì module không hoạt động.

### 3.3 Sự kiện level
Module subscribe qua `GameEventBus`:

| Event | Field cần | Dùng để |
|---|---|---|
| `LevelStartedEvent` | `Difficulty` | tính số key sẽ mất khi thua (hold-on) |
| `LevelCompletedEvent` | `Difficulty` | cộng key khi **thắng** |

Quy ước `Difficulty`: `0` Normal, `1` Hard, `2` SuperHard (khớp với `BattlePassLevelKeysConfig = 1,3,5`). `LevelCompletedEvent` chỉ được publish khi thắng. Ví dụ ở dự án này (`LevelManagerAdapter`):

```csharp
_eventBus.Publish(new LevelStartedEvent { Level = level, Difficulty = (int)levelType.ToDifficulty() });
```

### 3.4 IAP premium
- Product id cố định `BattlePassIds.PremiumProductId = "battle_pass_premium"`, loại **Consumable**. Quyền premium lưu local theo season. Product phải có trong catalog IAP, nếu không store sẽ bỏ qua đơn.
- Fulfillment của game phải gọi handler registry cho đơn mới (`Purchase` và `Replay`), **sau** khi đã ghi nhận đơn:

```csharp
if (reason == IapGrantReason.Purchase || reason == IapGrantReason.Replay)
    _productHandlers?.TryHandle(productId);
```

- Registry tối giản (copy được): 1 `List<IIapProductHandler>`, `TryHandle` gọi `OnPurchased` cho mọi handler có `Handles(productId)`. Xem `0 Projects/Scripts/Adapter/IapProductHandlerRegistry.cs`.
- Không phát premium qua callback `onPurchased` của UI, vì đơn Replay (khôi phục sau khi app crash) chỉ đi đường fulfillment.

### 3.5 Perks khi có premium
Trong season đã mua premium: trần mạng +3 (5 → 8), khung avatar và tên màu vàng. Hết season thì tự thu hồi.

Game đích phải cài được 2 hàm sau:
- `IGameLiveData.SetMaxLifeBonus(int bonus, DateTime endTime)`: trần mạng = trần gốc + bonus cho tới `endTime`. **Bonus và hạn phải lưu trong save của game**, vì game thường kẹp mạng về trần lúc load save, trước khi module kịp Install. Nếu không lưu, mỗi lần mở app sẽ mất 3 mạng. Tham khảo `0 Projects/Scripts/UserData/UserData.Perks.cs`.
- `IGameUserData.SetGoldenProfile(DateTime endTime)`, `HasGoldenProfile` và event `OnProfileStyleChange`.

Game không muốn có perks thì cài 2 hàm này rỗng (`HasGoldenProfile => false`). Mọi thứ khác vẫn chạy.

---

## 4. UI phía game

### 4.1 Slot
Module tự `Provide` prefab hoặc step vào slot theo id. Thiếu slot thì phần đó không hiện, không lỗi.

| Slot id | Component đặt ở game | Nội dung module cắm vào |
|---|---|---|
| `home.left_rail` | `UiSlot` trên container cột trái Home | `Resources/BattlePass/BattlePassButton` (vòng progress, badge số quà claim được, hiện khi `Eligible`/`Active`) |
| `home.entry.battlepass_fly` | `HomeEntryStepSlot` trong chuỗi entry của Home | `BattlePassKeyFlyStep`: bay key thắng được về nút |
| `home.entry.battlepass` | `HomeEntryStepSlot` | `BattlePassHomeStep`: `Ended` ⇒ Finished popup ⇒ settle + Reward Popup. `Eligible` ⇒ Join popup ⇒ Play ⇒ Info ⇒ popup chính |
| `holdon.crown` | `UiSlot` trên hold-on màn thua | `Resources/BattlePass/HoldOnKey` (hiện `-N` key sẽ mất). Slot này dùng chung với MagicStreak, mỗi slot chỉ hiện 1 nội dung. |

Thứ tự step ở Home nên là: coin bay → resource bay (`battlepass_fly`) → giới thiệu feature (`battlepass`) → offer, rate, daily… Step fly phải đứng **trước** step popup, để badge và vòng progress cập nhật xong rồi mới mở popup.

### 4.2 Fly key về nút Home
Module gọi `IRewardFly.Fly` với `RewardId = "battle_pass_key"` tới target `"battlepass.key"`:
- Target: `RewardFlyTarget(targetId = battlepass.key)` đã có sẵn ở root `BattlePassButton.prefab`.
- **Game phải tạo** entry `battle_pass_key` trong reward catalog của hệ fly. Ở dự án này là `0 Projects/Data/Reward/BattlePassKeyReward.asset` (id + prefab `0 Projects/Prefabs/Flying/BattlePassKey.prefab`), được thêm vào `0 Projects/Data/RewardCatalog.asset`.
- Thiếu entry thì key không bay, nhưng vẫn được cộng. Badge và vòng progress chỉ cập nhật khi `ConsumePendingKeys` chạy (lúc step fly kết thúc).

### 4.3 Hiển thị khung và tên vàng
Module chỉ bật cờ `HasGoldenProfile`. Chỗ nào hiện avatar/tên người chơi thì game tự đổi giao diện theo cờ đó:
- `Core/Ui/GoldenProfileView`: component có sẵn, đặt lên avatar/tên để tự nghe `OnProfileStyleChange`.
- Hoặc tự code như dự án này đã làm: `GameFlow/Scripts/Hud/UIInfo.cs` có field `goldenFrame`, `normalFrame`, `txtGoldenName`, và `LeaderboardItem.goldenProfile`.

### 4.4 Bán premium trong Shop (tuỳ chọn)
Cần module Shop: `Shop/Scripts/Items/BattlePassPackBehaviour.cs` + `Shop/Prefabs/BattlePass Pack.prefab` (đặt đầu `Shop.prefab` và `MiniShop.prefab`). Gói tự ẩn/hiện theo `IBattlePassOfferGate.CanOfferPremium` (season `Active` và chưa có premium), mà module đăng ký lúc Install. Không có Shop thì người chơi vẫn mua được từ `BattlePassPremiumPopup` (mở từ mọi nút premium trong popup).

---

## 5. Remote config

| Key | Kiểu | Mặc định | Ý nghĩa |
|---|---|---|---|
| `BattlePassUnlockLevelConfig` | int | `30` | level mở event |
| `BattlePassLevelKeysConfig` | string | `1,3,5` | key mỗi trận thắng theo Normal, Hard, SuperHard |
| `BattlePassKeyConfig` | string | `0,1,2,…,30` | key cần cho từng stage (không cộng dồn), số phần tử = số stage. **Chỉ stage 0 được bằng 0** (nhận được ngay khi join). |
| `BattlePassCoinBankConfig` | string | `10,50` | đủ 10 key dư ⇒ 50 coin, trả cuối season (chỉ khi có premium) |
| `BattlePassRewardConfig` | string | bảng 31 stage | `\|` tách stage, `/` tách Free/Premium, `,` tách 6 cột `Coin,Live(phút),Booster1,Booster2,Booster3,Booster4`. Ô trống = không có quà. |

- Mặc định nằm ở `Scripts/Config/BattlePassConfigDefaults.cs`. Key nào hỏng thì riêng key đó quay về mặc định.
- 6 cột quà khớp `ItemType` của Core. Game có loại booster khác thì map lại 4 cột booster sang `ItemType` của game và đổi icon trong `ItemReward`.
- Premium mốc 0 để trống ⇒ ô đó hiện "quà đặc biệt" (perks), không claim được.
- Đổi `BattlePassConfigDefaults.Rewards` thì phải cập nhật bảng `UserTable` trong test `BattlePassRewardCodecTests.DefaultString_DecodesToUserTable`.

---

## 6. Reskin và những thứ không được đổi

- **Không đổi tên hoặc dời file** trong `Resources/BattlePass/` (`BattlePassPopup`, `BattlePassInfoPopup`, `BattlePassEventPopup`, `BattlePassPremiumPopup`, `BattlePassButton`, `HoldOnKey`), vì module load theo đường dẫn cố định.
- Art riêng của module ở `Art/BattlePass`, `Art/Common`, `Prefabs/Common`. Có thể thay sprite tại chỗ (giữ GUID bằng cách ghi đè file PNG).
- Font và material TMP cố ý **không** mang theo. Text dùng `ThemedText` (style `purple_outline`, `default`…) đọc từ `UiThemeConfig` của game. Sang game khác thì gán lại font asset hoặc định nghĩa các style tương ứng.
- Text trong prefab là tiếng Anh cứng (chưa có localization): lời giới thiệu ở `BattlePassPopup/Content/bg/EventStart/Bg/Text`, thông báo hết season ở `EventComplete/Bg/Text`, nhãn "Finished!" ở `EventComplete/Timer/TimerText`.
- `ItemReward.prefab` là item của list stage (`Reward` = Free, `Vip Reward` = Premium, 3 kiểu rương đồng/bạc/vàng khi 1 mốc có nhiều loại quà).

### Tuỳ biến trong code (sửa ở `BattlePassModule.Install`)
- **Giờ server:** thay `new DeviceBattlePassClock()` bằng một `IBattlePassClock` của game (`DateTime Now` theo giờ tường). Season = 1 tháng dương lịch theo clock này.
- **Perks khác:** thay `CorePerkTarget` bằng một `IBattlePassPerkTarget` riêng.
- **Thêm sản phẩm IAP** (ví dụ skip tier): viết thêm 1 `IBattlePassProductEffect` và truyền vào `BattlePassProductRouter`.

---

## 7. Kiểm tra sau khi tích hợp

1. Compile sạch. Chạy EditMode test `Games.Modules.BattlePass.Tests` trong Test Runner (phải pass toàn bộ).
2. Play Mode với `debugTools = true`, bấm nút `BP` ở góc trên phải:
   - *Join (bỏ qua level)* ⇒ nút Home hiện. *Mở popup* ⇒ popup chính.
   - *Thắng Normal/Hard/SuperHard*: giả lập thắng ⇒ về Home thấy key bay, vòng progress và badge cập nhật. *+1 key*, *+10 key*, *Xong hết stage* để nhảy nhanh.
   - *Bật/tắt premium* ⇒ trần mạng 8, khung vàng.
   - *Kết thúc season* ⇒ vào lại Home ⇒ Finished popup ⇒ Reward Popup (quà chưa nhận + coin bank). *Popup Finished* để xem riêng popup.
   - *Reset tất cả*: xoá save.
3. Không có overlay: chọn object `DataView` trong Play Mode, sửa `Modules/battlepass` (`seasonId` = tháng trước, `premium = true`) ⇒ `SaveUserData`.
4. Mua thật trên máy: product `battle_pass_premium` có trong store console và catalog ⇒ mua ⇒ nút premium chuyển sang trạng thái Tick, gói trong Shop biến mất.

---

## 8. Bẫy thường gặp

| Hiện tượng | Nguyên nhân |
|---|---|
| Mua premium thành công nhưng không mở quyền | Product không có trong catalog IAP, hoặc fulfillment không gọi `TryHandle`, hoặc module Install sau khi store xử lý đơn. |
| Mở app lại thì mất 3 mạng | Bonus trần mạng không lưu trong save của game (§3.5). |
| Thắng nhưng không có key | Chưa join (state `Eligible`), `LevelCompletedEvent.Difficulty` ngoài 0..2 (tính là 0 key), hoặc season đã hết. |
| Nút Home không hiện | Thiếu slot `home.left_rail`, level < unlock, hoặc state `Suspended` (đồng hồ máy bị lùi về trước season đã join). |
| Popup Join hoặc Finished không tự mở ở Home | Thiếu `HomeEntryStepSlot` `home.entry.battlepass`, hoặc HomePage không chạy chuỗi entry step. |
| Key không bay | Thiếu entry `battle_pass_key` trong reward catalog (§4.2), hoặc thiếu slot `home.entry.battlepass_fly`. |
| Hold-on thua không hiện key | Slot `holdon.crown` đang do MagicStreak chiếm, hoặc game không publish `LevelStartedEvent.Difficulty`. |
| Sprite hồng hoặc Missing trong popup | Chưa xử lý art mượn ở §2.3. |
| Timer popup Join hiện "Completed" | Service chưa đăng ký. `BattlePassTimerText` hiện thời gian còn lại khi state là `Active` hoặc `Eligible`. |

---

## 9. Game đích chưa có hệ module (không có `Games.Core`, `GameFlow`)

Đã soát code: BattlePass **chỉ** phụ thuộc Core (khoảng 28 kiểu trong code, 12 component UI trong prefab) và **không** phụ thuộc GameFlow. Vì vậy:
- **Core: luôn mang theo** (§9.1). Core chỉ gồm contract và component UI dùng chung, không có code game, nên import vào game nào cũng compile được.
- **GameFlow: không mang.** Game tự viết vài adapter thay cho những gì GameFlow đang cung cấp (§9.4).
- Eject, DOTween, UniTask phải có sẵn ở game đích (xem §1).

### 9.1 Mang Core theo
1. Ở dự án nguồn, xuất `Module.Core.unitypackage` (chuột phải `Assets/Modules/Core` → *Export Module Unity Package*).
2. Ở game đích, import Core **trước** BattlePass. Core cần: `Electron.Eject`, `DOTween.Modules`, `UniTask`, `Unity.TextMeshPro`, `UnityEngine.UI`.
3. Import xong chưa có gì chạy. Core chỉ hoạt động khi game đăng ký service (§9.2).

Không cần import GameFlow, Iap, Shop hay module live-ops nào khác.

### 9.2 Bootstrap tối thiểu
Không có `ServiceRegister` hay `ModuleInstaller` thì tự viết 1 object khởi động, chạy **1 lần lúc boot** (trước khi vào Home):

```csharp
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using Games.Modules.BattlePass;
using UnityEngine;

public class BattlePassBootstrap : MonoBehaviour
{
    [SerializeField] private SimplePopupHost popupHost;
    [SerializeField] private UiThemeConfig uiTheme;

    private BattlePassModule _battlePass;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        EjectService<IModuleSaveStore>.Register(new PrefsModuleSaveStore());
        EjectService<IModuleUiRegistry>.Register(new ModuleUiRegistry());
        EjectService<IUiTheme>.Register(uiTheme);
        EjectService<IGamePopup>.Register(popupHost);

        EjectService<IGameRemoteConfig>.Register(new MyRemoteConfig());
        EjectService<IGameUserData>.Register(new MyUserData());
        EjectService<IGameLiveData>.Register(new MyLiveData());
        EjectService<IRewardGranter>.Register(new MyRewardGranter());
        EjectService<IIapStore>.Register(new MyIapStore());
        EjectService<IIapProductHandlerRegistry>.Register(MyIap.HandlerRegistry);
        EjectService<IRewardFly>.Register(new NoRewardFly());
        EjectService<IGameAudio>.Register(new MyAudio());
        EjectService<IVfxSpawnService>.Register(new MyVfx());

        _battlePass = new BattlePassModule(debugTools: Debug.isDebugBuild);
        _battlePass.Install();
    }

    private void OnDestroy() => _battlePass?.Uninstall();
}
```

- `PrefsModuleSaveStore` (lưu JSON vào PlayerPrefs, key `module.battlepass`), `ModuleUiRegistry` và `UiThemeConfig` là class có sẵn trong Core, không phải viết.
- Các class `My…` là adapter game tự viết theo §9.3. `SimplePopupHost` và `NoRewardFly` xem §9.4.
- `[Inject]` của Eject đọc `EjectService<T>.Value` ở **lần truy cập đầu tiên**, rồi giữ luôn giá trị đó cho object ấy. Vì vậy phải **Register trước khi `Install`** và trước khi bất kỳ prefab nào của module được bật. Register muộn thì object đã đọc sẽ giữ `null`. Prefab popup và nút Home tự được inject, không cần `EjectScope`.
- `IModuleSaveOwner` (`LoadSave`, `WriteSave`) chỉ phục vụ tool debug `DataView` của dự án nguồn. Game khác có thể bỏ qua.

### 9.3 Interface game phải viết (và phần BattlePass thật sự gọi)
Interface của Core khá rộng vì còn phục vụ các module khác. Chỉ cần cài đúng các member ở cột "BattlePass gọi". Member còn lại trả mặc định (`0`, `false`, `null`, event rỗng).

| Interface | BattlePass gọi | Lưu ý |
|---|---|---|
| `IGameRemoteConfig` | `GetInt`, `GetString`, `Generation`, event `Fetched` | **`Generation` phải tăng mỗi lần fetch xong**, vì config được cache theo `Generation` và không tăng thì config mới không bao giờ được đọc. Chưa có remote config thì trả `defaultValue` và `Generation = 0`. |
| `IGameUserData` | `Level`; `SetGoldenProfile`, `HasGoldenProfile`, event `OnProfileStyleChange` | `Level` = level hiện tại của người chơi (so với `BattlePassUnlockLevelConfig`). 3 member golden chỉ cần nếu muốn perk khung vàng (§3.5). |
| `IGameLiveData` | `SetMaxLifeBonus` | Perk +3 mạng (§3.5). Không có hệ mạng thì để rỗng. |
| `IRewardGranter` | `GrantAll(rewards, source, addToCache)` | Map `ItemType` sang kinh tế của game: `Coin`; `Live` = số **phút** mạng vô hạn; `Booster1..4` = 4 booster theo thứ tự cột config. `addToCache = true` nghĩa là giữ số hiển thị cho tới khi hiệu ứng fly xong. Không có fly thì cộng thẳng. |
| `IIapStore` | `TryGetLocalizedPrice`, `Purchase(productId, where, onPurchased)`, `ReportOfferShown` | `ReportOfferShown` để rỗng được. `onPurchased` chỉ dùng để đóng popup; quyền premium đi đường handler bên dưới. |
| `IIapProductHandlerRegistry` | `Register`, `Unregister` | Registry mẫu ở §3.4. Fulfillment IAP của game phải gọi `TryHandle("battle_pass_premium")` cho mỗi đơn mới **và** đơn khôi phục/pending. |

Service **không bắt buộc** (thiếu thì tính năng đó tự bỏ qua):

| Interface | BattlePass gọi | Thiếu thì |
|---|---|---|
| `IRewardPresenter` | `ShowRewards(title, titleSize, rewards, onHidden)` | Quà vẫn được cộng, không hiện Reward Popup. Khi cài thì **phải gọi `onHidden`** lúc popup đóng, vì `BattlePassEventPopup` dựa vào callback này để tự đóng sau khi claim. |
| `IRewardDisplayState` | `IsBusy` | Home step không chờ màn fly quà. |
| `IUiFeedback` | `PlayClickSound`, `PlayTapHaptic` | Nút không có tiếng/rung. |
| `IUiAnalytics` | click nút close popup | Không log. |

Service **bắt buộc phải đăng ký, dù chỉ là bản rỗng**, vì component Core trong prefab gọi thẳng, không kiểm tra null:
- `IRewardFly`: `RewardFlyTarget` ở nút Home gọi `RegisterTarget` trong `OnEnable`.
- `IGameAudio`: `SfxPlay` ở nút Home.
- `IVfxSpawnService`: `FXSpawner` ở nút Home và `BattlePassEventPopup`.
- `IGamePopup`: navigator gọi `Show` trực tiếp.

### 9.4 Thay những gì GameFlow đang cung cấp

**a) Popup manager (`IGamePopup`, bắt buộc).** Popup của module kế thừa `PopupBase` (Core) và có `[PopupPath("BattlePass/…")]` trỏ vào `Resources`. Host tối thiểu:

```csharp
using System;
using System.Collections.Generic;
using System.Reflection;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

public class SimplePopupHost : MonoBehaviour, IGamePopup
{
    [SerializeField] private RectTransform popupRoot;

    private readonly Dictionary<Type, PopupBase> _cache = new();

    public T Show<T>() where T : PopupBase
    {
        T popup = Get<T>();
        if (popup == null)
            return null;

        popup.transform.SetAsLastSibling();
        popup.Show();
        return popup;
    }

    public void Hide<T>() where T : PopupBase
    {
        if (_cache.TryGetValue(typeof(T), out PopupBase popup))
            popup.Hide();
    }

    public void Hide(PopupBase popup)
    {
        if (popup != null)
            popup.Hide();
    }

    public bool IsShowing<T>() where T : PopupBase =>
        _cache.TryGetValue(typeof(T), out PopupBase popup) && popup.IsShowing;

    public bool IsVisible<T>() where T : PopupBase =>
        _cache.TryGetValue(typeof(T), out PopupBase popup) && popup.IsVisible;

    public bool IsAnyVisible()
    {
        foreach (PopupBase popup in _cache.Values)
            if (popup.IsVisible)
                return true;
        return false;
    }

    public T Get<T>() where T : PopupBase
    {
        if (_cache.TryGetValue(typeof(T), out PopupBase cached))
            return (T)cached;

        PopupPathAttribute path = typeof(T).GetCustomAttribute<PopupPathAttribute>();
        T prefab = path != null ? Resources.Load<T>(path.Path) : null;
        if (prefab == null)
            return null;

        T popup = Instantiate(prefab, popupRoot, false);
        popup.gameObject.SetActive(false);
        _cache[typeof(T)] = popup;
        return popup;
    }
}
```

- `Get<T>` phải **tạo popup nếu chưa có** (navigator gọi `Get` rồi `SetMode` trước khi `Show`).
- `popupRoot` là một RectTransform full màn hình trong Canvas *Screen Space - Overlay*, CanvasScaler *Scale With Screen Size* với reference dọc 1080 ngang (1080×1920 hoặc 1080×2160), đặt trên cùng các UI khác. Canvas này nên `DontDestroyOnLoad` cùng bootstrap.
- `PopupBase` tự chạy animation mở/đóng (DOTween), gọi `Init` lúc tạo và `Refresh` mỗi lần `Show`.

**b) Fly key (`IRewardFly`).** Không có hệ fly thì dùng bản rỗng. Key vẫn được cộng, badge và vòng progress cập nhật ngay:

```csharp
using Games.Core.Services;
using Games.Core.Ui;

public class NoRewardFly : IRewardFly
{
    public void Fly(RewardFlyOrder order) => order.OnComplete?.Invoke();
    public void RegisterTarget(string targetId, IRewardFlyTarget target) { }
    public void UnregisterTarget(string targetId, IRewardFlyTarget target) { }
}
```

Nếu tự làm fly thật thì `Fly` **luôn phải gọi `order.OnComplete`**, kể cả khi không tìm thấy target, vì Home step chờ callback này.

**c) Nút Home và các step vào Home.**
- Thêm component `UiSlot` (Core) với `slotId = home.left_rail` vào container ở màn Home. Nút được mount vào đó.
- Step vào Home: nếu Home của game không chạy chuỗi `HomeEntrySequence` (Core) thì mỗi lần vào Home tự chạy 2 step theo thứ tự:

```csharp
using System.Collections;
using Electron.Eject;
using Games.Core.Ui;
using UnityEngine;

public class HomeBattlePassSteps : MonoBehaviour
{
    private IEnumerator Start()
    {
        IModuleUiRegistry ui = EjectService<IModuleUiRegistry>.Value;
        if (ui == null)
            yield break;

        yield return RunStep(ui, "home.entry.battlepass_fly");
        yield return RunStep(ui, "home.entry.battlepass");
    }

    private static IEnumerator RunStep(IModuleUiRegistry ui, string slotId)
    {
        IHomeEntryStep step = ui.FindHomeEntryStep(slotId);
        if (step != null)
            yield return step.Run();
    }
}
```

Nên chạy sau các popup đầu phiên của game (daily, offer…) để không chồng popup. Khi rời Home giữa chừng thì gọi `step.Abort()`.

**d) Sự kiện level.** Game publish qua `GameEventBus` (Core):

```csharp
GameEventBus.Publish(new LevelStartedEvent { Level = level, Difficulty = difficulty });
GameEventBus.Publish(new LevelCompletedEvent { Level = level, FirstTry = firstTry, Difficulty = difficulty });
```

`LevelCompletedEvent` **chỉ** publish khi thắng. `Difficulty`: 0 Normal, 1 Hard, 2 SuperHard. Game chỉ có 1 độ khó thì luôn truyền 0.

**e) Hold-on key ở màn thua (không bắt buộc).** Trong popup thua của game, thêm `UiSlot` với `slotId = holdon.crown`. Module mount `HoldOnKey.prefab` vào, prefab này có `HoldOnResourceItem` (Core). Lúc mở popup thua, game gọi `item.Setup()` trên mọi `HoldOnResourceItem` con (tự ẩn nếu không có key sẽ mất). Khi tới lượt hiện thì gọi `item.Behaviour.OnShow()`. Không làm phần này thì chỉ mất dòng cảnh báo "-N key".

**f) Khung và tên vàng (không bắt buộc).** Gắn `GoldenProfileView` (Core) lên avatar/tên người chơi, hoặc tự đọc `IGameUserData.HasGoldenProfile` (§4.3).

**g) Font.** `ThemedText` lấy font và material theo style từ `IUiTheme`. Tạo một `UiThemeConfig` (Core, ScriptableObject) với font của game và các style prefab đang dùng (`default`, `purple_outline`, `brown_outline`, `blue_outline_underline`, `no_outline_brown_popup`…). Không đăng ký `IUiTheme` thì text giữ font gán sẵn trong prefab (font FredokaOne của dự án nguồn, sang game khác sẽ bị mất).

### 9.5 Checklist riêng cho game chưa có hệ module
- [ ] Đã import Core + BattlePass, compile sạch.
- [ ] Bootstrap Register đủ 4 service bắt buộc (§9.3) + các adapter game, **trước** `Install`.
- [ ] `SimplePopupHost` nằm trong Canvas overlay trên cùng.
- [ ] `UiSlot home.left_rail` ở Home, và Home chạy 2 step `home.entry.battlepass_fly` → `home.entry.battlepass`.
- [ ] Publish `LevelStartedEvent` / `LevelCompletedEvent` (chỉ khi thắng).
- [ ] Fulfillment IAP gọi `TryHandle("battle_pass_premium")`.
- [ ] `UiThemeConfig` có font game + đủ style.
- [ ] Chạy §7 (overlay `BP`) để test toàn luồng.
