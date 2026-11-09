# Story 002: Nhận gấp đôi quà điểm danh hàng ngày qua Rewarded Ad

> **Epic**: ads-flow-and-placements
> **Status**: Complete
> **Layer**: Feature
> **Type**: UI
> **Estimate**: 1 day
> **Last Updated**: 2026-11-10
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md`
**Requirement**: AC-2

**ADR Governing Implementation**: N/A — Mở rộng DailyReward UI và gắn hook `IGameAds`
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: Đảm bảo kiểm tra `CanShowReward` trước khi cho phép bấm nút x2, thông báo `NotifyRewardOffered` khi nút hiển thị
- Forbidden: Không cho phép nhận thưởng 2 lần trong 1 ngày

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/Modules/DailyReward/Scripts/DailyRewardPopup.cs`, `Assets/Modules/DailyReward/Scripts/DailyRewardController.cs`
- Placement: `AdPlacementIds.DailyRewardDouble` hoặc `AdPlacementIds.Victory` (hoặc mở rộng `RewardPlacement`)
- Prefab: `Assets/Modules/DailyReward/Resources/DailyReward/DailyRewardPopup.prefab`
- Test: `Assets/Modules/DailyReward/Tests/Editor/DailyRewardDoubleClaimTests.cs`

## Acceptance Criteria

*From Epic AC-2, scoped to this story:*

- [x] `DailyRewardPopup` có thêm nút "Claim x2 (Ad)" (với icon Ad rõ ràng) bên cạnh hoặc phía trên nút Claim thường khi ngày hiện tại có thể nhận thưởng (`Claimable`).
- [x] Bấm nút "Claim x2": Gọi `_gameAdsService.TryShowReward(...)`. Nếu người chơi xem xong ad thành công, trao x2 số lượng quà của ngày hôm đó (cả coin hoặc booster) và chuyển trạng thái ngày sang `ClaimedToday`.
- [x] Nếu đóng ad sớm hoặc ad lỗi: Không trao thưởng gấp đôi, giữ nguyên trạng thái `Claimable` để người chơi có thể claim thường hoặc thử lại.
- [x] Nếu đã claim hôm nay: Cả 2 nút Claim và Claim x2 đều ẩn hoặc vô hiệu hoá (`interactable = false`).

## Implementation Notes

1. Tại `AdPlacementIds.cs`:
   - Thêm hằng số `public const string DailyRewardDouble = "DailyRewardDouble";` và ánh xạ tương ứng vào `RewardPlacement`.
2. Tại `DailyRewardController.cs`:
   - Thêm phương thức `ClaimDouble()` (hoặc `Claim(int multiplier = 2)`) để nhân đôi `amount` trao qua `IRewardGranter`.
3. Tại `DailyRewardPopup.cs`:
   - Thêm trường `[SerializeField] private Button claimDoubleButton;`
   - Đăng ký sự kiện click: kiểm tra `CanShowReward`, gọi `TryShowReward`, trao thưởng x2 khi thành công và cập nhật UI.
   - Bắn `NotifyRewardOffered` trong `Refresh()` khi nút hiển thị.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- [Story 003]: Tích luỹ nhiệm vụ xem ad trong Daily Tasks
- [Story 004 & 005]: Rương quà bay trên Home

## QA Test Cases

- **AC-1**: Nút Claim x2 hiển thị đúng trạng thái
  - Given: Người chơi mở `DailyRewardPopup` khi ngày hiện tại ở trạng thái `Claimable`
  - When: Popup hiển thị
  - Then: Cả nút Claim thường và nút Claim x2 (có icon ad) đều hiển thị và bấm được

- **AC-2**: Xem ad thành công nhận x2 quà
  - Given: Người chơi bấm nút "Claim x2"
  - When: Ad rewarded hoàn thành thành công
  - Then: Phần thưởng được cộng gấp đôi (x2), ngày hiện tại chuyển sang `ClaimedToday`, cả 2 nút claim đều vô hiệu hoá

- **AC-3**: Đóng ad sớm không nhận quà
  - Given: Người chơi bấm nút "Claim x2" nhưng đóng ad giữa chừng
  - When: Callback onFail kích hoạt
  - Then: Không có phần thưởng nào được cộng, người chơi vẫn có thể bấm Claim thường hoặc xem lại ad

## Test Evidence

**Story Type**: UI
**Required evidence**:
- Logic: `Assets/Modules/DailyReward/Tests/Editor/DailyRewardDoubleClaimTests.cs` passing
- UI: Screenshot popup có nút Claim x2 `Docs/production/qa/evidence/ads-flow-and-placements/02-daily-reward-x2.png`

**Evidence**: [x] Verified: `Assets/Modules/DailyReward/Tests/Editor/DailyRewardDoubleClaimTests.cs` (9/9 passed), Screenshot: `Docs/production/qa/evidence/ads-flow-and-placements/02-daily-reward-x2.png`

## Dependencies

- Depends on: Story 001
- Unlocks: Story 003
