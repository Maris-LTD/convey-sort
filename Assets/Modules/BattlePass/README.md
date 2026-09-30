# Module BattlePass

Cài: import `Module.BattlePass.unitypackage`, nội dung nằm ở `Assets/Modules/BattlePass/`.

Mang sang dự án khác: làm theo `INTEGRATION.md` (từng bước + những thứ nằm ngoài module).

## Cần có trước khi import
- `com.electron.eject` (git electron-game-kit, `?path=com.electron.eject`)
- module **Core** (`Module.Core.unitypackage`)
- `com.unity.test-framework` (chỉ để chạy test EditMode trong `Tests/Editor`)

## Bật module
Thêm vào danh sách trong `ModuleInstaller.cs` của game:

```csharp
new Games.Modules.BattlePass.BattlePassModule(debugTools: Global.AppBuildVariant.TestToolsEnabled),
```

Tháo: xoá thư mục `Assets/Modules/BattlePass/`, compiler báo lỗi đúng dòng trên, xoá dòng đó.

## Game phải cung cấp
- `IModuleSaveStore`, `IGameRemoteConfig`, `IGameUserData` (`Level`, `SetGoldenProfile`), `IGameLiveData` (`SetMaxLifeBonus`), `IRewardGranter`, `IIapStore`.
- `IIapProductHandlerRegistry`: fulfillment IAP gọi handler khớp productId cho đơn `Purchase`/`Replay`. Module đăng ký router vào đây lúc Install, nên phải Install trước khi store IAP bắt đầu xử lý đơn.
- `LevelCompletedEvent.Difficulty`: 0 Normal, 1 Hard, 2 SuperHard.
- Product `battle_pass_premium` (Consumable) phải có trong catalog IAP, thiếu thì đơn bị store bỏ qua.

## Module cung cấp
- `BattlePassService` (qua `EjectService<BattlePassService>`): `State`, `Snapshot`, `Remaining`, `Changed`, `Join`, `Claim`, `GetStageState`, `GetRewards`, `ClaimableCount`, `KeysFor`/`KeysForWin`, `IsPremium`, `CanPurchasePremium`, `PurchasePremium`, `TryGetPremiumPrice`, `ComputeSettlement`/`CommitSettlement`, `Refresh`.
- `IBattlePassOfferGate`: gói premium chỉ bán khi season đang Active và chưa có premium.

## Trạng thái
| State | Nghĩa | UI |
|---|---|---|
| `Locked` | chưa đủ level mở | ẩn |
| `Eligible` | đủ level, chưa join season hiện tại | Join popup |
| `Active` | đã join season hiện tại | hiện event, cộng key khi thắng |
| `Ended` | season đã join đã hết, chưa settle | Finished popup ⇒ Reward Popup (quà chưa nhận + coin bank), `CommitSettlement` |
| `Suspended` | đồng hồ máy bị lùi về trước season đã join/đã settle | ẩn event, giữ nguyên save |

## Slot game phải có
Đặt `UiSlot` (hoặc `HomeEntryStepSlot` cho `home.entry.*`) với các id sau; thiếu slot thì phần UI đó không hiện, không lỗi:
- `home.left_rail`: nút Battle Pass (`Resources/BattlePass/BattlePassButton`), badge = số quà claim được, chỉ hiện khi `Eligible`/`Active`. Bấm: `Eligible` ⇒ Join popup, `Active` ⇒ popup chính.
- `home.entry.battlepass_fly`: step vào Home bay key thắng được về nút (cần entry `battle_pass_key` trong reward catalog của game), đặt trước `home.entry.battlepass`.
- `home.entry.battlepass`: step vào Home. `Ended` ⇒ Finished popup ⇒ đóng/Continue ⇒ settle + Reward Popup. `Eligible` ⇒ Join popup ⇒ Play ⇒ join + Info popup ⇒ popup chính.
- `holdon.crown`: hold-on màn thua (`Resources/BattlePass/HoldOnKey`), hiện `-N` key sẽ mất khi season đang Active.

## Resources
Mọi đường dẫn `Resources.Load` / `[PopupPath]` của module bắt đầu bằng `BattlePass/`: `BattlePassPopup` (Join + Finished), `BattlePassInfoPopup`, `BattlePassEventPopup` (list stage dựng từ `Prefabs/ItemReward`), `BattlePassPremiumPopup` (giới thiệu + nút mua premium, mở từ mọi nút Active), `BattlePassButton`, `HoldOnKey`. Không đổi tên hay dời file trong `Resources/BattlePass/`.

## Smoke test trong Editor
Trong Play Mode, chọn object `DataView` (`ViewUserData`):
- Mở khoá: sửa `userData` level ≥ `BattlePassUnlockLevelConfig` (mặc định 30) ⇒ `SaveUserData` ⇒ về Home.
- Cuối season: trong `Modules/battlepass` sửa `seasonId` về tháng trước (vd `202608`) ⇒ `SaveUserData` ⇒ vào lại Home ⇒ Finished popup ⇒ Reward Popup.
- Premium (thiếu product `battle_pass_premium` trong catalog thì mua không bật): sửa `premium = true` ⇒ `SaveUserData` (perks mạng 8 + khung vàng áp ngay).

## Remote config
| Key | Kiểu | Mặc định | Ý nghĩa |
|---|---|---|---|
| `BattlePassUnlockLevelConfig` | int | `30` | level mở |
| `BattlePassLevelKeysConfig` | string | `1,3,5` | key mỗi trận thắng theo Normal,Hard,SuperHard |
| `BattlePassKeyConfig` | string | `0,1,2,…,30` | key của từng stage (không cộng dồn), số phần tử = số stage; chỉ stage 0 được bằng 0 |
| `BattlePassCoinBankConfig` | string | `10,50` | đủ 10 key vào bank ⇒ 50 coin, trả cuối season |
| `BattlePassRewardConfig` | string | bảng 31 stage | `\|` tách stage, `/` tách Free/Premium, `,` tách 6 cột `Coin,Live(phút),Booster1..4`; ô trống = không có quà |

Config hỏng ⇒ key đó quay về mặc định, key khác giữ nguyên.

## Luật chính
- Season = 1 tháng dương lịch theo giờ máy (`IBattlePassClock`, đổi sang giờ server bằng cách thay clock).
- Key chỉ có khi thắng, sau khi join. Key dư chuyển sang stage sau. Qua hết stage: có premium ⇒ vào Coin Bank, không có ⇒ bỏ.
- Config đổi giữa season: stage đã đạt giữ nguyên, stage sau tính theo config mới; bank không bị kéo ngược.
- Premium mua 1 lần mỗi season, mở quà premium của mọi stage đã đạt; perks trong season: trần mạng +3, khung + tên vàng. Hết season perks tự hết hạn, mạng về trần 5.
- Nhận quà (claim và settle) đi qua `IRewardGranter` với source `liveops_event` ⇒ game log `resource_earn` cho coin/booster.
- Settle: lưu save trước rồi mới trao quà, gọi lại không trao lần 2.

## Test
`Tests/Editor` (asmdef `Games.Modules.BattlePass.Tests`, chỉ Editor, `UNITY_INCLUDE_TESTS`): chạy EditMode trong Test Runner.
