# Story 004: Logic & Quản lý Rương quà bay xem Ad trên màn hình chính

> **Epic**: ads-flow-and-placements
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-10
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md`
**Requirement**: AC-4

**ADR Governing Implementation**: N/A — Xây dựng dịch vụ quản lý Floating Ad Chest độc lập
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: Quản lý trạng thái bằng Plain C# class có thể kiểm thử EditMode độc lập, inject dependencies
- Forbidden: Không hardcode cấu hình phần thưởng hay giới hạn trong mã nguồn

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/0 Projects/Scripts/Gameplay/FloatingChest/FloatingChestService.cs`, `Assets/0 Projects/Scripts/Gameplay/FloatingChest/FloatingChestConfig.cs`
- Placement: `AdPlacementIds.HomeFloatingChest`
- Test: `Assets/0 Projects/Tests/EditMode/FloatingChest/FloatingChestServiceTests.cs`

## Acceptance Criteria

*From Epic AC-4, scoped to this story:*

- [x] Cung cấp `IFloatingChestService` quản lý: số lần đã mở trong ngày (`claimsToday`), giới hạn tối đa mỗi ngày (mặc định 4 lần/ngày), thời gian cooldown giữa 2 lần mở (mặc định 180s - 3 phút).
- [x] Tự động reset số lần mở khi bước sang ngày mới (theo DateTime lịch hệ thống).
- [x] Bảng phần thưởng cấu hình được: Xác suất mở ra Coin (100–300 coins), Booster AddSlot, Booster RemoveColor, hoặc Tim.
- [x] Phương thức `TryClaimChestReward()` chỉ cấp quà khi ad được xem hoàn tất, giảm số lượt còn lại trong ngày và kích hoạt bộ đếm cooldown.
- [x] Trạng thái sẵn sàng (`CanShowChest` / `IsReadyToClaim`) phản ánh chính xác: còn lượt trong ngày VÀ đã hết thời gian cooldown.

## Implementation Notes

1. Tạo `FloatingChestConfig`:
   - `maxClaimsPerDay = 4`
   - `cooldownSeconds = 180f`
   - Danh sách phần thưởng và tỷ lệ rơi (Weight)
2. Tạo `FloatingChestSaveData`:
   - `lastClaimDate`: chuỗi ISO date (yyyy-MM-dd)
   - `claimsToday`: số lượt đã nhận trong ngày
   - `nextAvailableTimestamp`: timestamp có thể nhận lượt kế tiếp
3. Tạo `FloatingChestService` cài đặt `IFloatingChestService`:
   - `bool CanShowChest { get; }` (còn lượt trong ngày)
   - `bool IsCooldownActive { get; }`
   - `float RemainingCooldownSeconds { get; }`
   - `int RemainingClaimsToday { get; }`
   - `ChestReward RollReward()`
   - `bool ClaimReward(ChestReward reward)`

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- [Story 005]: Giao diện & Hiệu ứng Rương quà bay trên màn hình Home

## QA Test Cases

- **AC-1**: Kiểm tra số lượt tối đa trong ngày
  - Given: Người chơi đã nhận đủ 4/4 lượt rương hôm nay
  - When: Kiểm tra `CanShowChest`
  - Then: Trả về `false`, không cho phép xem thêm

- **AC-2**: Kiểm tra thời gian hồi chiêu Cooldown
  - Given: Người chơi vừa nhận 1 lượt rương
  - When: Thời gian chưa trôi qua 180s
  - Then: `IsCooldownActive` là `true`, `RemainingCooldownSeconds > 0`

- **AC-3**: Tự động reset sang ngày mới
  - Given: Người chơi đã dùng hết lượt ở ngày hôm qua
  - When: Sang ngày mới
  - Then: `claimsToday` tự động reset về 0, `RemainingClaimsToday` là 4

- **AC-4**: Tỷ lệ mở quà ngẫu nhiên
  - Given: Cấu hình bảng quà (Coin, AddSlot, RemoveColor)
  - When: Gọi `RollReward()`
  - Then: Luôn trả về 1 phần thưởng hợp lệ với số lượng > 0

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `Assets/Editor/Tests/FloatingChest/FloatingChestServiceTests.cs` passing in `unity-harness tests`

**Evidence**: [x] `Assets/Editor/Tests/FloatingChest/FloatingChestServiceTests.cs` (8/8 tests passed in `unity-harness tests`)

## Dependencies

- Depends on: Story 003
- Unlocks: Story 005
