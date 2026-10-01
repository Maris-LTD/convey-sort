# Tích hợp module Ads sang dự án khác

Tài liệu này dành cho người mang `Assets/Modules/Ads` sang một game khác. `README.md` là bản tra cứu nhanh (API, hợp đồng backend, luật). File này là **quy trình từng bước** và liệt kê những thứ **nằm ngoài module** mà game đích phải tự có.

> **Game đích chưa có hệ module (không có `Games.Core`, `GameFlow`)?** Đọc §11. Ads chỉ phụ thuộc Core + Eject, không phụ thuộc GameFlow.

---

## 0. Checklist nhanh

- [ ] Có đủ package/plugin ở §1, đã chọn backend và xoá backend không dùng (§2.3).
- [ ] Đã import Core, rồi mới import Ads (§2.2).
- [ ] Đã khai báo placement id + bảng cột cờ (§4.2).
- [ ] Đã cài 4 port `IAdsPlacementCatalog`, `IAdsUserContext`, `IAdsEntitlement`, `IAdsAnalytics` (§4.2 → §4.5).
- [ ] Đã viết composition root và đăng ký đủ service (§4.1), `IEventBus` đã có trước lần show đầu tiên.
- [ ] Gọi `IAdsInitializer.Initialize` **một lần** lúc boot (§4.6).
- [ ] Call site: inter truyền cùng một continuation cho cả `onComplete` lẫn `onFail`; rewarded gọi `CanShowReward` → `NotifyRewardOffered` → `TryShowReward` (§4.7).
- [ ] Revenue/analytics nghe `IAdsEvents` (§4.8).
- [ ] Remote config: tạo key (BallSort: `CONFIG_IAA`), số cột cờ khớp catalog, có blob mặc định (§5).
- [ ] Backend Max: tạo asset `AdConfig` trong `Resources` và điền ad unit id (§6).
- [ ] Smoke test bằng overlay `ADS` + test máy thật (§9).

---

## 1. Phụ thuộc

| Loại | Tên | Ghi chú |
|---|---|---|
| Package | `com.electron.eject` | DI + `EjectService<T>`. Git electron-game-kit, `?path=com.electron.eject`. |
| Module | **Core** (`Games.Core`) | Dùng `IGameAds`, `IEventBus`, `AdsImpressionEvent`, `IGameRemoteConfig`, `GzipStringHelper`. |
| SDK | AppLovin MAX (asmdef `MaxSdk.Scripts`) | Chỉ backend Max/Amobear cần. Bật **MAX Terms Flow** trong Integration Manager nếu muốn CMP/ATT (§6). |
| Package | uGUI (`UnityEngine.UI`) | Chỉ cho `HomeAdsDebugUI` của backend Max. |
| DLL | `Amobear.Core.dll` + asmdef `Amobear.Core.Constant` | Chỉ backend Amobear. |
| Package | `com.unity.test-framework` | Chỉ để chạy test EditMode trong `Tests/Editor`. |

Module lõi `Games.Modules.Ads` **không** tham chiếu SDK nào. Toàn bộ `MaxSdk*` nằm trong `Backends/`.

---

## 2. Import

### 2.1 Xuất gói từ dự án nguồn
Chuột phải thư mục `Assets/Modules/Ads` → **Export Module Unity Package** (hoặc menu `MNV/Modules/Export All Unity Packages`) → `Builds/ModulePackages/Module.Ads.unitypackage`.

### 2.2 Thứ tự import ở dự án đích
Eject, MAX SDK (và DLL Amobear nếu dùng) → `Module.Core` → `Module.Ads`.

### 2.3 Chọn backend
Có 3 assembly:

| Thư mục | Assembly | Tham chiếu |
|---|---|---|
| `Scripts/` | `Games.Modules.Ads` | Eject, Core |
| `Backends/Max/` | `Games.Modules.Ads.Max` | Ads, `MaxSdk.Scripts`, `UnityEngine.UI` |
| `Backends/Amobear/` | `Games.Modules.Ads.Amobear` | Ads, **Ads.Max**, `MaxSdk.Scripts`, `Amobear.Core.Constant` |

- Chỉ dùng MAX: xoá `Backends/Amobear`.
- Dùng Amobear: **phải giữ cả `Backends/Max`**, vì Amobear dùng lại `MaxAdsEvents`, `MaxAdsPrivacy`, `MaxAdInfoMapper`.
- Dùng mediation khác (LevelPlay, AdMob…): xoá cả `Backends/`, tự viết backend theo §8.

---

## 3. Kiến trúc trong 1 phút

```
Call site (popup, booster…)
   │  IGameAds (Core, placement là string)
   ▼
GameAds ──► IAdsSwitch / IAdsEntitlement      (tắt ads? đã mua remove-ads?)
   │    ──► IAdsConfigService                 (remote config: segment → IAP/IAA → level → cờ → cadence/limit)
   │    ──► IAdsAnalytics                     (funnel offered/requested/failed)
   │    ──► IAdsBackend                       (SDK: ready? show)
   │    ──► IEventBus: AdsImpressionEvent     (mở/đóng ad, kèm Placement)
   ▼
Backend (Max / Amobear / tự viết)
   └─► IAdsEvents                             (Displayed/Hidden/Revenue… format THẬT của SDK)
```

`GameAds` chỉ quyết định **có được show không**. Load, waterfall, retry, fallback khi hết rewarded là việc của backend.

---

## 4. Code phía game

### 4.1 Composition root
BallSort: `Assets/0 Projects/Scripts/Adapter/AdsComposition.cs`, được `ServiceRegister.Awake` gọi. Bản rút gọn cho game khác:

```csharp
using Electron.Eject;
using Games.Core.Services;
using Games.Modules.Ads;
using Games.Modules.Ads.Max;
using UnityEngine;

public class AdsComposition
{
    private const string AdsConfigKey = "CONFIG_IAA";
    private const string DefaultAdsConfig = "H4sIAAAAAAAA/...";

    public void Register(IGameRemoteConfig remoteConfig, bool enabledByDefault, bool debugTools)
    {
        var backend = new MaxAdsBackend(Resources.Load<AdConfig>("AdConfig"));
        var placements = new MyPlacementCatalog();
        var userContext = new MyAdsUserContext();
        var interCadence = new InterCadenceTracker();
        var rewardLimit = new RewardLimitTracker();
        var entitlement = new MyAdsEntitlement();

        var config = new AdsConfigService(
            new RemoteAdsConfigSource(remoteConfig, AdsConfigKey, DefaultAdsConfig),
            new SemicolonAdsConfigParser(),
            new SegmentMatcher(),
            new AdsConfigSelector(),
            placements,
            userContext,
            interCadence,
            rewardLimit);

        var ads = new GameAds(backend, config, placements, entitlement, new MyAdsAnalytics(), enabledByDefault);

        if (debugTools)
            AdsDebugOverlay.Spawn(
                new AdsDebugReport(config, config, interCadence, rewardLimit, userContext, backend, ads, entitlement,
                    MyPlacementIds.AllInter, MyPlacementIds.AllReward),
                config, interCadence);

        EjectService<IGameAds>.Register(ads);
        EjectService<IAdsSwitch>.Register(ads);
        EjectService<IAdsInitializer>.Register(backend);
        EjectService<IAdsEvents>.Register(backend.Events);
        if (backend.Privacy != null)
            EjectService<IAdsPrivacy>.Register(backend.Privacy);
    }

    public void Unregister()
    {
        EjectService<IGameAds>.Unregister();
        EjectService<IAdsSwitch>.Unregister();
        EjectService<IAdsInitializer>.Unregister();
        EjectService<IAdsEvents>.Unregister();
        EjectService<IAdsPrivacy>.Unregister();
    }
}
```

| Service đăng ký | Ai dùng |
|---|---|
| `IGameAds` | Mọi call site (GameFlow, Booster, Shop…). |
| `IAdsSwitch` | Toggle bật/tắt ads lúc chạy (BallSort: `AdsEnabledToggle` trong menu QA). |
| `IAdsInitializer` | Boot (§4.6). |
| `IAdsEvents` | Tracker revenue/analytics (§4.8). |
| `IAdsPrivacy` | Nút Privacy Settings (§6). |

Thứ tự bắt buộc:
- `IEventBus` phải có trong Eject trước lần `TryShow*` đầu tiên. `GameAds` lấy nó qua `[Inject]` ở lần truy cập đầu, `null` là `NullReferenceException` khi show. Core có sẵn component `EventBusAdapter` tự đăng ký `IEventBus` khi nằm trong scope.
- Đăng ký trước khi bất kỳ call site nào `[Inject] IGameAds`, vì Eject giữ giá trị đọc lần đầu, đăng ký muộn thì object đó giữ `null`.
- Port nào `[Inject]` service game (BallSort: `GameAdsUserContext`, `AdsEntitlementAdapter`) thì service đó cũng phải đăng ký trước lần đầu port được đọc.

### 4.2 Placement id và `IAdsPlacementCatalog`
Placement là **string**. Nên có một lớp hằng ở phía game để call site không gõ tay chuỗi (BallSort: `AdPlacementIds`, id trùng tên enum `RewardPlacement`/`InterPlacement`).

Catalog map placement → **vị trí cột** trong chuỗi cờ của remote config (§5). Inter và reward đánh số riêng, bắt đầu từ 0:

```csharp
using Games.Modules.Ads;

public class MyPlacementCatalog : IAdsPlacementCatalog
{
    public bool TryGetInterColumn(string placement, out int column)
    {
        column = placement switch
        {
            "WinLevel" => 0,
            "LoseLevel" => 1,
            _ => -1
        };
        return column >= 0;
    }

    public bool TryGetRewardColumn(string placement, out int column)
    {
        column = placement switch
        {
            "Victory" => 0,
            "PlayOnContinue" => 1,
            "BoosterUndo" => 2,
            _ => -1
        };
        return column >= 0;
    }
}
```

Id không có trong catalog: `TryShowInter` coi như xong (`onComplete`), `TryShowReward` coi như thất bại (`onFail`).

**Không đổi thứ tự cột sau khi đã có config trên remote.** Thêm placement mới thì thêm vào cuối, đồng thời nối thêm ký tự cờ vào mọi chuỗi cờ trên remote.

### 4.3 `IAdsUserContext`

| Member | Ý nghĩa | BallSort lấy từ |
|---|---|---|
| `Segment` | Chuỗi token cách nhau `,` (ví dụ `E1,B2,C3`), dùng để chọn segment config (§5.3). Chưa có hệ segment thì trả `""`. | `ISegmentService.Segment` |
| `IsIapUser` | User đã từng nạp tiền. `true` thì dùng config IAP (cột 0). | `IGamePurchaseHistory.TryGetLastPurchase` |
| `Level` | Level hiện tại, so với các mốc unlock và dùng để reset giới hạn rewarded. | `IGameUserData.Level` |
| `SessionId` | Id session, **phải đổi** khi sang session mới. | `sessionTotal` |
| `SessionOfDay` | Session thứ mấy trong ngày, bắt đầu từ 1. | `sessionsByDays[^1]` |
| `SessionSeconds` | Số giây đã chơi trong session hiện tại. | `sessionPlaySeconds` + thời gian từ lúc bắt đầu |

`SessionOfDay`/`SessionSeconds` chỉ dùng cho luật chờ đầu session (§5.2). Game không cần luật này thì trả `SessionId` cố định, `SessionOfDay = 1`, `SessionSeconds` = giây từ lúc mở app, khi đó lần inter đầu tiên chờ `intervalInSeconds`.

Các getter được gọi mỗi lần check nên phải rẻ, không alloc.

### 4.4 `IAdsEntitlement`
`IsAdsRemoved = true` thì không show inter (coi như xong). Rewarded **vẫn** show bình thường. Không có gói remove-ads thì trả `false`.

### 4.5 `IAdsAnalytics`
Funnel do module gọi đúng thời điểm, game chỉ việc đẩy vào SDK analytics của mình.

| Hàm | Gọi khi |
|---|---|
| `Offered(format, placement)` → trả `requestId` | Rewarded: lúc `NotifyRewardOffered` (nút hiện ra), hoặc lúc `TryShowReward` nếu chưa offer. Inter: lúc `TryShowInter`. |
| `Requested(requestId, …)` | Ngay sau `Offered`, khi đã qua cổng config. |
| `Blocked(format, placement, reason)` | Bị chặn vì **cấu hình** (`NoConfig`, `LevelLocked`, `FlagOff`). **Không** được log funnel ở đây, nếu log thì fill rate và CTR bị lệch. |
| `ShowStarted(requestId, …)` | Ngay trước khi gọi backend show. |
| `ShowCancelled()` | Backend trả `false` sau `ShowStarted`. |
| `Unavailable(requestId, …, ready, allowed, reason)` | Không show được. `allowed = false` là **capped** (cadence/limit), `allowed = true` là không có fill. |

Chưa có analytics thì cài bản rỗng, `Offered` trả `null`.

### 4.6 Khởi tạo SDK lúc boot
Gọi **một lần**, trước khi vào gameplay:

```csharp
[Inject] private readonly IAdsInitializer _adsInitializer;

private IEnumerator InitAds()
{
    bool done = false;
    _adsInitializer.Initialize(result =>
    {
        Debug.Log($"Ads init: {result.Initialized}, geo {result.Geography}, ATT {result.TrackingStatus}");
        done = true;
    });

    float deadline = Time.realtimeSinceStartup + 30f;
    yield return new WaitUntil(() => done || Time.realtimeSinceStartup > deadline);
}
```

- `AdsInitResult.Initialized`: SDK đã init. `TrackingResolved`: iOS đã có kết quả ATT (Android luôn `true`). `Geography`: vùng consent của MAX.
- Timeout nên đặt khoảng 30s vì Terms Flow có dialog chờ user bấm. Hết timeout vẫn phải cho vào game.
- Gọi lại `Initialize` khi đã init chỉ trả lại kết quả cũ, gọi trong lúc đang init thì callback được gộp.
- Build không có ads (BallSort: `AppBuildVariant.AdsEnabledByDefault = false`) thì bỏ qua bước này và truyền `enabledByDefault: false` cho `GameAds`.

### 4.7 Gọi ads ở call site

**Interstitial.** Truyền cùng một continuation cho cả hai callback, vì tuỳ trường hợp module gọi cái này hay cái kia:

```csharp
_ads.TryShowInter("QuitLevel", GoHome, GoHome);
```

| Tình huống | Callback |
|---|---|
| Ads tắt / đã remove-ads / placement không có trong catalog | `onComplete` ngay, trả `false` |
| Bị chặn vì config (`NoConfig`, `LevelLocked`, `FlagOff`) | `onFail` ngay, trả `false` |
| Bị cadence, SDK chưa ready, backend từ chối | `onFail` ngay, trả `false` |
| Đã show | Trả `true`; đóng bình thường gọi `onComplete`, display failed gọi `onFail` |

Không cần chờ (inter lúc resume game…) thì truyền `null, null`.

**Rewarded.** Quy trình chuẩn:

```csharp
private void OnPopupShown()
{
    bool canShow = _ads.CanShowReward("PlayOnContinue");
    adsButton.SetActive(canShow);
    if (canShow)
        _ads.NotifyRewardOffered("PlayOnContinue");
}

private void OnAdsButtonClicked()
{
    _ads.TryShowReward("PlayOnContinue", GrantReward, OnAdNotCompleted);
}
```

- `CanShowReward` = ads đang bật + placement có trong catalog + config cho phép + SDK rewarded ready. Dùng để quyết định **có hiện nút xem ad hay không**.
- `NotifyRewardOffered` gọi đúng lúc nút hiện ra để `ad_offered` tính đúng lúc (không phải lúc bấm). Không gọi cũng được, khi đó `TryShowReward` tự offer.
- `onComplete` chỉ được gọi khi user **được thưởng**. Đóng sớm hoặc display failed thì gọi `onFail`.
- Ads đang tắt (`IAdsSwitch.IsAdsEnabled = false`) thì `onComplete` được gọi ngay, không cần xem ad.
- `onFail` nên trả UI về trạng thái trước khi bấm (bật lại nút, ẩn loading). Truyền `null` thì user đóng ad sớm sẽ không có phản hồi gì.

### 4.8 Nghe sự kiện
- **`IAdsEvents`** (backend bắn, format **thật** do SDK báo): `Displayed`, `Clicked`, `Hidden`, `DisplayFailed`, `RewardEarned`, `RevenuePaid`. Revenue Adjust/Firebase/AppMetrica nghe `RevenuePaid` (`AdEventInfo` có `Revenue`, `Network`, `AdUnitId`, `MediationSource`…). BallSort: `AdsAnalyticsTracker`, `AdjustAdRevenueReporter`, `AmoreAdsTracker`.
- **`AdsImpressionEvent`** trên `IEventBus` (module bắn): `IsOpen = true` lúc show thành công, `false` lúc đóng, kèm `IsInterstitial` và `Placement`. Dùng để pause nhạc, chặn input, hoãn gửi analytics khi ad đang mở. Đây là format game **gọi**, có thể khác format SDK thật hiển thị (§6).

---

## 5. Remote config

### 5.1 Nguồn và mã hoá
`RemoteAdsConfigSource(remoteConfig, key, defaultBlob)` đọc chuỗi ở `key`, rỗng thì dùng `defaultBlob`, rồi giải nén. Giá trị trên remote và blob mặc định đều là **gzip + base64** của chuỗi thô. Tạo bằng `GzipStringHelper.Compress(raw)` (Core).

Config được parse lại mỗi khi `IGameRemoteConfig.Generation` đổi, vì vậy **`Generation` phải tăng mỗi lần fetch xong**.

### 5.2 Định dạng chuỗi thô
```
<segmentKey>:<levels>_<flags>_<limits>[_<firstWait>];<segmentKey>:...
```

| Block | Cú pháp | Ý nghĩa |
|---|---|---|
| `levels` | `m0\|m1\|m2…` | Mỗi mốc là một config. **Mốc 0 luôn là config IAP** (giá trị mốc không dùng, BallSort để `-1`). Mốc 1.. là config IAA, chọn mốc lớn nhất ≤ level. |
| `flags` | `R0,R1,…\|I0,I1,…` | Trước `\|` là cờ rewarded, sau `\|` là cờ inter, mỗi mốc một chuỗi. Ký tự thứ *k* là cột *k* trong catalog, `1` = bật. |
| `limits` | `a,b,c,d,e\|…` | Mỗi mốc 5 số nguyên: `a` reward unlock level, `b` số rewarded tối đa mỗi level (`≤0` = không giới hạn), `c` inter cách nhau tối thiểu *c* giây, `d` inter cách nhau tối thiểu *d* level, `e` inter unlock level. |
| `firstWait` (tuỳ chọn) | `s-giây/s-giây,…` | Mỗi mốc một nhóm. Lần inter đầu mỗi session thứ *s* trong ngày phải chờ `SessionSeconds ≥ giây`. Không có key cho session đó thì chờ `c` giây. |

Số nhóm ở `flags`, `limits`, `firstWait` phải bằng số mốc ở `levels`.

Điều kiện show inter (theo thứ tự): có config → level ≥ mốc và ≥ `e` → cờ inter bật → đủ `d` level **và** đủ số giây (đầu session thì dùng `firstWait`, sau đó dùng `c`).
Điều kiện show rewarded: có config → level ≥ mốc và ≥ `a` → cờ reward bật → chưa đạt `b` lượt trong level hiện tại.

### 5.3 Chọn segment
Mỗi `segmentKey` là tập token cách nhau `,`. Module chọn key có **mọi token nằm trong `IAdsUserContext.Segment`** và có nhiều token nhất. Bằng nhau thì lấy key xuất hiện trước. Key rỗng (`:` đứng đầu) khớp mọi user nên dùng làm config mặc định. Nên luôn có key rỗng, không có thì user không khớp key nào sẽ không có ads (`NoConfig`).

### 5.4 Ví dụ (blob mặc định của BallSort)
```
:-1|0|30|50|80|120_1000001,1000001,1100001,1100001,1100001,1100001|00000,10000,10000,11000,11100,11111_0,1,200,1,10|0,10,300,1,10|0,10,210,1,10|0,10,180,0,10|0,10,90,0,10|0,10,60,0,10_,1-500/2-200,,,,
```
Cột reward: `Victory, PlayOnContinue, BoosterUndo, BoosterShuffle, BoosterAddSlot, BoosterRemoveColor, RefillLives`. Cột inter: `WinLevel, LoseLevel, TryLevelAgain, ResumeLevel, QuitLevel`.

| Mốc | Rewarded bật | Giới hạn RV/level | Inter bật | Inter mỗi | Chờ đầu session |
|---|---|---|---|---|---|
| IAP | Victory, RefillLives | 1 | không | 200s / 1 level | |
| IAA level 0 | Victory, RefillLives | 10 | WinLevel | 300s / 1 level | session 1: 500s, session 2: 200s |
| IAA level 30 | + PlayOnContinue | 10 | WinLevel | 210s / 1 level | |
| IAA level 50 | + PlayOnContinue | 10 | + LoseLevel | 180s | |
| IAA level 80 | + PlayOnContinue | 10 | + TryLevelAgain | 90s | |
| IAA level 120 | + PlayOnContinue | 10 | tất cả | 60s | |

Inter ở mọi mốc chỉ mở từ level 10 (`e = 10`).

---

## 6. Backend Max

- Tạo asset `AdConfig` (menu *Create → MNV → Advertising → Ad Config*), đặt ở `Resources/AdConfig`. Điền banner + 3 unit High/Medium/Low cho inter và rewarded, riêng Android và iOS. `AdConfig` null thì `Initialize` log lỗi và trả `AdsInitResult.Failed`.
- Waterfall: load Low → Medium → High, cách nhau 0.5s; lỗi load thì retry theo backoff `2^n` giây (tối đa 64s). Lúc show chọn unit ready có revenue lúc load cao nhất.
- `MaxAdsHost` là GameObject `DontDestroyOnLoad` tạo lúc `Initialize` để chạy coroutine. Không cần đặt gì vào scene.
- Banner tạo sẵn ở `BottomCenter` và ẩn đi. Gọi `ShowBanner`/`HideBanner` qua backend (không có trong `IGameAds`). Banner id rỗng thì banner bị bỏ qua.
- **CMP/ATT:** bật MAX Terms Flow trong AppLovin Integration Manager. Flow tự hiện ATT rồi CMP bên trong `InitializeSdk`, callback init chỉ về sau khi flow đóng. Không tự gọi ATT/CMP riêng, nếu gọi thì user bị hỏi 2 lần.
- `IAdsPrivacy.ShowConsent` **chỉ** gắn vào nút Privacy Settings. Hàm này reset consent hiện tại trước khi mở dialog, gọi lúc boot là mỗi session hỏi lại user. Ẩn nút khi `CanShowConsent = false`.
- Hết rewarded: `ShowRewarded` show inter thay thế và vẫn trao thưởng. Tuy vậy `IsRewardedReady` của Max chỉ tính rewarded, mà `GameAds` luôn check ready trước khi show, nên qua `GameAds` thì nhánh này gần như không bao giờ chạy (§10).
- `HomeAdsDebugUI`: panel uGUI hiện trạng thái từng unit, tự tìm `MaxAdsHost`. Chỉ dùng trong build test.

---

## 7. Backend Amobear

Bọc `AdsManager`/`MaxAdsManager` trong `Amobear.Core.dll`. Ad unit id bake sẵn trong DLL (`Constant.MaxKeys`), không dùng `AdConfig`.

- Khởi tạo: `new AmobearAdsBackend(new MyAmobearPlacements())`. Game cài `IAmobearAdPlacements`: placement → tên enum `InterAdsID`, hoặc `RewardAdsID` + `AdsPos` dạng **string** (Assembly-CSharp không thấy enum trong `Amobear.Core.Constant` vì asmdef đó `autoReferenced: false`). Backend tự parse và cache. BallSort: `AmobearAdPlacementMap`.
- **License:** DLL chỉ chạy khi bundle id nằm trong whitelist bake sẵn (`AmobearLicense.IsLicensed`). Không có license thì `Initialize` trả `Failed`. Game mới phải xin Amobear core bản DLL build cho đúng bundle.
- DLL tự làm những việc sau, game **không** được làm lại: log Amore `AdsIntOffer/IntComplete/RvComplete`, Firebase `ad_impression`, show inter khi hết rewarded, đặt `Time.timeScale = 0` lúc ad hiện. BallSort gọi `AmoreAdsTracker.UseBackendCoreLogging(true)` để tracker của game không log trùng.
- DLL không gọi callback khi bị chặn, đóng rewarded sớm hay display failed. Backend tự chốt `onClosed(false)` sau event Hidden/DisplayFailed (chờ 2 frame) nên hợp đồng §8 vẫn giữ.
- Editor: DLL bắn popup giả lập, backend cho qua ngay frame sau. `IsRewardedReady` luôn `true` trong Editor.

---

## 8. Viết backend mới

Cài `IAdsBackend` (gồm cả `IAdsInitializer`) rồi thay dòng `new MaxAdsBackend(...)` trong composition root. Không phải sửa gì trong `Games.Modules.Ads`.

Hợp đồng bắt buộc:
- `ShowInterstitial`/`ShowRewarded` trả `false` khi không show được, và khi đó **không** gọi `onClosed`.
- Trả `true` thì **luôn** gọi `onClosed` **đúng một lần**, kể cả khi display failed. `onClosed(true)` = inter đóng bình thường / rewarded được thưởng; `onClosed(false)` = đóng sớm hoặc display failed. Không giữ đúng điều này thì flow game treo và `AdsImpressionEvent IsOpen = false` không bao giờ bắn.
- `IsInterstitialReady`/`IsRewardedReady` phải rẻ, được gọi mỗi lần check. Nếu backend có fallback rewarded → inter thì `IsRewardedReady` phải tính cả inter.
- `Events` báo format thật đang hiển thị. Không có thông tin nào thì để `null` trong `AdEventInfo`, không bịa.
- `Privacy` có thể `null` nếu mediation không có CMP (composition root đã bỏ qua khi null).
- `Initialize` gọi nhiều lần phải an toàn (§4.6).

---

## 9. Kiểm tra sau khi tích hợp

1. **Overlay `ADS`** (`AdsDebugOverlay`, nút góc trên phải, chỉ spawn khi bật tool test): hiện ads bật/tắt, remove-ads, SDK ready, segment/IAP/level/session, config đang resolve, thời gian inter còn phải chờ, và trạng thái từng placement (`OK`, vàng = bị siết nhịp, đỏ = bị chặn vì config). Nút *Giả lập đã hiện inter* và *Reset cadence* để test cadence mà không cần xem ad.
2. **Log config:** đặt `AdsConfigLog.Enabled = true` để in từng quyết định chặn/cho phép (prefix `[AdsConfig]`). Khi tắt thì không dựng chuỗi, không alloc.
3. **Test EditMode** trong `Tests/Editor` (parser chờ đầu session, `InterCadenceTracker`, `AdsConfigService`). Chuỗi config mới nên thêm test parse trước khi đẩy lên remote.
4. **Editor:** MAX init trong Editor có thể mất hơn 25s khi cửa sổ Editor không focus. Chờ log init xong rồi mới kết luận.
5. **Máy thật**, với mỗi format:
   - [ ] Inter xem hết → flow đi tiếp; bấm đóng ngay → flow đi tiếp.
   - [ ] Rewarded xem hết → được thưởng; đóng sớm → không thưởng, UI không treo.
   - [ ] Tắt mạng (no-fill) → nút rewarded ẩn, inter bỏ qua.
   - [ ] Mua remove-ads → hết inter, rewarded còn.
   - [ ] Revenue lên Adjust/Firebase đúng format.
   - [ ] iOS: ATT + CMP chỉ hỏi một lần.

---

## 10. Bẫy thường gặp

- **`RemoteAdsConfigSource.GetRawConfig` hiện đang `return` luôn blob mặc định** (thêm ở commit `ecaf90f7`), nên giá trị remote không bao giờ được đọc. Trước khi release phải xoá dòng `return` đầu hàm đó.
- **Config sai định dạng ném exception ra tận call site.** Parser ném `FormatException`/`IndexOutOfRangeException` (thiếu nhóm, số cột không khớp) ngay trong `TryShow*`/`CanShowReward`. Nếu lần parse đầu đã lỗi thì mọi lần gọi sau đều ném lại. Nếu config cũ đã parse được thì config mới lỗi bị bỏ qua và config cũ vẫn dùng.
- Số giây inter (`c`) và mọi số trong `limits` là **số nguyên** (`int.Parse`). Chỉ `firstWait` được dùng số thực, dấu chấm thập phân.
- **Inter bị chặn vì config gọi `onFail`, còn ads tắt/remove-ads gọi `onComplete`.** Call site chỉ xử lý một callback sẽ bị treo ở một trong hai trường hợp. Luôn truyền cùng continuation (§4.7).
- **Cadence không lưu qua lần mở app.** `InterCadenceTracker` và `RewardLimitTracker` chỉ giữ trong RAM. Mở lại app thì inter đầu tiên theo luật đầu session, lượt rewarded trong level bắt đầu lại từ 0.
- `intervalInLevel` tính từ level lúc show inter lần cuối, ban đầu là level 0.
- **Fallback rewarded → inter của backend Max gần như không chạy** qua `GameAds` vì `IsRewardedReady` không tính inter. Muốn fallback thật thì sửa `IsRewardedReady` của backend.
- `Generation` của remote config không tăng thì config mới không bao giờ được parse (§5.1).
- Thêm placement mà quên nối ký tự cờ trên remote: cột thiếu được coi là **tắt** (`FlagOff`), không lỗi.
- `AdsImpressionEvent` dùng format game gọi (`IsInterstitial`), không phải format SDK thật. Phân tích theo format thì dùng `IAdsEvents`.
- Backend Amobear: không có license thì ads chết hẳn, và toàn bộ event analytics của DLL cũng bị nuốt.

---

## 11. Game đích chưa có hệ module

Ads chỉ dùng từ Core: `IGameAds`, `IEventBus`, `AdsImpressionEvent`, `IGameRemoteConfig`, `GzipStringHelper`. Không phụ thuộc GameFlow hay module nào khác.

1. Xuất và import `Module.Core.unitypackage` **trước** Ads (chuột phải `Assets/Modules/Core` → *Export Module Unity Package*).
2. Đăng ký `IEventBus`: đặt component `EventBusAdapter` (Core) vào scene boot, hoặc tự `EjectService<IEventBus>.Register(...)`.
3. Cài `IGameRemoteConfig` bọc remote config của game. Ads chỉ gọi `GetString` và `Generation`. Chưa có remote config thì trả `defaultValue` và `Generation = 0`, module sẽ dùng blob mặc định.
4. Viết composition root như §4.1, chạy trong `Awake` của một object boot `DontDestroyOnLoad`, trước khi load scene gameplay.
5. Call site cũ đang gọi SDK trực tiếp thì chuyển sang `[Inject] IGameAds` với placement string (§4.7).
