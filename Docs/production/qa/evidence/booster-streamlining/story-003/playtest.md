# Playtest Note — Story 003: Xác thực mua, mở khóa và sử dụng AddSlot & RemoveColor

- **Ngày thực hiện**: 2026-11-06
- **Story**: `story-003-verify-remaining-boosters`
- **Epic**: `booster-streamlining`

## 1. Kiểm chứng mở khoá theo Level (`DefaultBoosterInventory` & `BoosterButtonContainer`)
- **Cấu hình `BoosterUnlock`**: `0_4|1_8|2_15|3_18` (`AddSlot` = index 2 -> Lv.15; `RemoveColor` = index 3 -> Lv.18).
- **Level 14**: `AddSlot` khóa (`IsUnlocked = false`), `RemoveColor` khóa (`IsUnlocked = false`).
- **Level 15**: `AddSlot` mở khóa (`IsUnlocked = true`, cấp lượt dùng miễn phí đầu tiên `isFree = true`), tutorial Lv.15 hướng dẫn `AddSlot` hoạt động bình thường; `RemoveColor` vẫn khóa.
- **Level 18**: Cả `AddSlot` và `RemoveColor` đều mở khóa (`IsUnlocked = true`), tutorial Lv.18 hướng dẫn `RemoveColor` hoạt động bình thường.
- **Level 4 & Level 8**: Không còn bước tutorial của `Undo`/`Shuffle`, không khóa input (`IsInputLocked = false`).

## 2. Kiểm chứng mua bằng Coin khi hết lượt (`Quantity = 0`)
- **Level test**: Level 20 (`AddSlot` và `RemoveColor` đều đã mở khóa, hết lượt free).
- **Cấu hình giá**: `BoosterPerPurchase = 1`, `BoosterCoinPrices` (`Extra Capacity:600|Remove Color:600`) -> giá mỗi lần mua = `1 × 600 = 600` coin.
- **AddSlot**:
  - Coin trước khi mua: `1000` | Số lượng `AddSlot` trước: `0`.
  - Bấm nút `AddSlot` -> mở `BuyBoosterPopup` -> bấm mua bằng Coin:
  - Coin sau khi mua: `400` (trừ đúng `600` coin) | Số lượng `AddSlot` sau khi mua: `1`.
  - Bấm lại nút `AddSlot` -> vào `AddSlotBoosterPreUI` (`PreUse`) -> xác nhận dùng -> `BoosterConsumedEvent` -> số lượng về `0`.
- **RemoveColor**:
  - Coin trước khi mua: `1000` | Số lượng `RemoveColor` trước: `0`.
  - Bấm nút `RemoveColor` -> mở `BuyBoosterPopup` -> bấm mua bằng Coin:
  - Coin sau khi mua: `400` (trừ đúng `600` coin) | Số lượng `RemoveColor` sau khi mua: `1`.
  - Bấm lại nút `RemoveColor` -> vào `RemoveColorBoosterPreUI` (`PreUse`) -> xác nhận dùng -> `BoosterConsumedEvent` -> số lượng về `0`.

## 3. Kiểm chứng mua qua Rewarded Ad Mock (`IGameAds.TryShowReward`)
- **Level test**: Level 20 | Coin ban đầu: `500` | Số lượng booster ban đầu: `0`.
- **Trường hợp Ad Fail / Huỷ (`ShouldCompleteReward = false`)**:
  - Coin giữ nguyên `500` (không trừ coin), số lượng `AddSlot` / `RemoveColor` giữ nguyên `0`.
- **Trường hợp Ad Thành công (`ShouldCompleteReward = true`)**:
  - Coin giữ nguyên `500`, số lượng booster tăng thêm `+1` (`Quantity = 1`), dùng được ngay qua `PreUse` UI và tiêu thụ về `0`.

## 4. Kiểm chứng an toàn với `Undo` / `Shuffle` đã tắt & Console
- Khi nhận reward ngoài game (`ItemType.Booster1` / `ItemType.Booster2`) hoặc phát sự kiện `BoosterPurchasedEvent` / `RequestUseBoosterEvent` cho `Undo` và `Shuffle`: không phát sinh `NullReferenceException` hay exception từ pre-use UI/handler.
- **Kết quả Harness**:
  - `unity-harness all`: PASS (`Assembly-CSharp-Editor` 30/30, toàn bộ 449/449 EditMode tests PASS, 0 lỗi rules).
  - `unity-harness smoke`: PASS (load scene `Loading` -> `Play`, `console errors: 0`, `missing scripts: 0`).
