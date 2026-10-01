# Module Ads

Lớp quảng cáo của game, tách khỏi SDK mediation. Nội dung nằm ở `Assets/Modules/Ads/`, cài bằng `Module.Ads.unitypackage`.
- `Games.Modules.Ads`: policy quyết định có được show hay không (remote config theo segment/level/IAP), funnel, gate remove-ads, bật/tắt ads.
- `Backends/Max`: backend AppLovin MAX (waterfall 3 unit High/Medium/Low cho inter/rewarded + banner, CMP/ATT qua MAX Terms Flow).
- `Backends/Amobear`: backend bọc `AdsManager`/`MaxAdsManager` trong `Amobear.Core.dll` (ad unit id bake trong DLL, dùng lại `MaxAdsEvents`/`MaxAdsPrivacy` của backend Max).

Không dùng backend nào thì xoá thư mục backend đó.

Mang sang dự án khác: làm theo `INTEGRATION.md` (từng bước, định dạng remote config, những thứ nằm ngoài module).

## Cần có trước khi import
- `com.electron.eject`, module **Core**
- Backend Max: AppLovin MAX SDK (asmdef `MaxSdk.Scripts`), `UnityEngine.UI` (cho `HomeAdsDebugUI`)
- Không phụ thuộc module nào khác.

## Cách dùng
Module cung cấp `GameAds`. Class này cài contract Core `IGameAds` (GameFlow, Booster… gọi `TryShowInter`/`TryShowReward`/`CanShowReward`/`NotifyRewardOffered` bằng placement id dạng chuỗi) và `IAdsSwitch` (bật/tắt ads lúc chạy).

Game dựng module trong composition root (BallSort: `AdsComposition`):
```csharp
var backend = new MaxAdsBackend(Resources.Load<AdConfig>("AdConfig"));
var config = new AdsConfigService(
    new RemoteAdsConfigSource(remoteConfig, "CONFIG_IAA", defaultBlob),
    new SemicolonAdsConfigParser(), new SegmentMatcher(), new AdsConfigSelector(),
    placements, userContext, new InterCadenceTracker(), new RewardLimitTracker());
var ads = new GameAds(backend, config, placements, entitlement, analytics, enabledByDefault);
EjectService<IGameAds>.Register(ads);
EjectService<IAdsSwitch>.Register(ads);
EjectService<IAdsInitializer>.Register(backend);
EjectService<IAdsEvents>.Register(backend.Events);
EjectService<IAdsPrivacy>.Register(backend.Privacy);
```
Khởi tạo SDK: gọi `IAdsInitializer.Initialize(result => ...)` một lần lúc boot. `AdsInitResult` báo SDK đã init chưa, ATT đã có kết quả chưa, geography.

**Đổi backend:** thay `new MaxAdsBackend(...)` bằng backend khác. Backend mới chỉ cần cài `IAdsBackend`.

## Hợp đồng backend
- `ShowInterstitial`/`ShowRewarded` trả `false` nếu không show được; trả `true` thì **luôn** gọi `onClosed` đúng một lần. `onClosed(true)` = inter đóng bình thường / rewarded được thưởng; `onClosed(false)` = đóng sớm hoặc display failed.
- Hết rewarded thì làm gì là việc riêng của backend. Backend Max show inter thay thế và vẫn trao thưởng.
- `IAdsEvents` báo format **thật** đang hiển thị, analytics lấy format từ đây chứ không suy từ hàm được gọi.

## Debug overlay
`AdsDebugOverlay.Spawn(new AdsDebugReport(...), config, interCadence)` tạo overlay IMGUI (nút "ADS" góc trên phải) hiện gate, user/session, config inter/reward đang resolve, thời gian còn phải chờ và lý do chặn của từng placement; có nút giả lập đã hiện inter và reset cadence. Game tự quyết khi nào spawn (ballsort: `AppBuildVariant.TestToolsEnabled` trong `AdsComposition`).

## Port game phải cài
- `IAdsPlacementCatalog`: placement id → cột cờ trong remote config (inter/reward riêng). Id không có trong catalog: inter coi như xong (`onComplete`), rewarded coi như thất bại (`onFail`).
- `IAdsUserContext`: segment key, là user IAP hay không, level hiện tại, session hiện tại (`SessionId` đổi khi sang session mới, `SessionOfDay` là session thứ mấy trong ngày, bắt đầu từ 1, `SessionSeconds` là số giây đã chơi trong session). Lần inter đầu tiên của mỗi session phải chờ `SessionSeconds` >= `specialFirstWaitBySessions[SessionOfDay]`, không có key thì chờ `intervalInSeconds`.
- `IAdsEntitlement.IsAdsRemoved`: đã mua gỡ quảng cáo thì không show inter.
- `IAdsAnalytics`: funnel offered/requested/blocked/show started/cancelled/unavailable.
- Core cần có sẵn: `IEventBus` (module bắn `AdsImpressionEvent` lúc mở/đóng ad, kèm `Placement`), `IGameRemoteConfig` nếu dùng `RemoteAdsConfigSource`.

## Luật trong module
- Placement bị chặn vì cấu hình (không có config, chưa tới level, cờ tắt) thì **không** log funnel. Chỉ bị siết nhịp (cadence inter, giới hạn rewarded/level) mới tính là `capped`.
- Remote config đổi `Generation` thì config được parse lại.
- Ads tắt (`IAdsSwitch.IsAdsEnabled = false`): inter coi như xong, rewarded trao thưởng luôn không cần xem.

## Backend Max
- Ad unit id đọc từ `AdConfig` (ScriptableObject của game, BallSort để ở `Resources/AdConfig`).
- `MaxAdsHost` là GameObject `DontDestroyOnLoad` tạo lúc `Initialize`, chạy coroutine load/retry cho các unit.
- `IAdsPrivacy.ShowConsent` chỉ gắn vào nút Privacy Settings. Consent lần đầu do MAX Terms Flow tự hiện trong lúc init.
- `HomeAdsDebugUI`: panel debug trạng thái từng unit, tự tìm `MaxAdsHost`.

## Backend Amobear
- `AmobearAdsHost` tạo `AdsManager` + `MaxAdsManager` (internal, tạo bằng reflection) trên GameObject đang tắt, gán `MaxSdkAdapter` rồi mới bật, vì `MaxAdsManager.Awake` có thể init ngay.
- Mọi lệnh MaxSdk của DLL đi qua `MaxSdkAdapter` do backend cấp, nên `ShowInterstitial/ShowRewarded` biết chắc DLL có gọi MAX show hay không để trả `true/false`.
- DLL không gọi callback khi bị chặn, đóng rewarded sớm hoặc display failed: backend tự chốt `onClosed(false)` sau event Hidden/DisplayFailed (chờ 2 frame vì DLL gọi callback ở cuối frame).
- Editor: DLL bắn `OnShowAdSimulationPopup`, backend cho qua ngay frame sau.
- Cần `AmobearLicense.IsLicensed` (bundle id nằm trong whitelist bake của DLL) và `AmobearBridge.Init` đã chạy; không có license thì `Initialize` trả `AdsInitResult.Failed`.
- DLL tự log Amore `AdsIntOffer/IntComplete/RvComplete`, Firebase `ad_impression`, tự hiện inter khi hết rewarded và tự đặt `Time.timeScale = 0` lúc ad hiện.
- Game cài `IAmobearAdPlacements` (placement → ad id + position dạng string, backend parse ra enum Amobear).

