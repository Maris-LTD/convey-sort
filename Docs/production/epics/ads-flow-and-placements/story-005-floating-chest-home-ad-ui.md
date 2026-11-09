# Story 005: Giao diện & Hiệu ứng Rương quà bay trên Home

> **Epic**: ads-flow-and-placements
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-10
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md`
**Requirement**: AC-4

**ADR Governing Implementation**: N/A — Xây dựng UI Component Floating Ad Chest tích hợp vào HomePage
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: Bố trí không che khuất nút Play và các nút tính năng chính (DailyReward, DailyTasks, Settings, Leaderboard)
- Forbidden: Không spam animation gây drop FPS; sử dụng DOTween loop mượt mà và tự kill tween khi disable

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/0 Projects/Scripts/Gameplay/FloatingChest/FloatingChestView.cs`, `Assets/Modules/GameFlow/Scripts/Home/HomePage.cs`
- Prefab: `Assets/0 Projects/Prefabs/UI/FloatingChestButton.prefab`
- Placement: `AdPlacementIds.HomeFloatingChest`
- Scene: `Assets/0 Projects/Scenes/Play.unity` (Home Canvas)
- Test: `Assets/0 Projects/Tests/EditMode/FloatingChest/FloatingChestUiTests.cs`

## Acceptance Criteria

*From Epic AC-4, scoped to this story:*

- [x] Prefab `FloatingChestButton` hiển thị ở vị trí thích hợp trên màn hình `HomePage` (ví dụ: góc phải màn hình, phía dưới hoặc phía trên cụm icon tính năng).
- [x] Rương có animation nhấp nhô lơ lửng nhẹ nhàng (DOTween Y float loop) kèm biểu tượng badge "AD" hoặc icon video nhỏ.
- [x] Trạng thái trực quan:
  - Khi sẵn sàng (`Ready`): Rương sáng, có hiệu ứng nảy nhẹ thu hút sự chú ý, badge hiện số lượt còn lại (ví dụ "4/4").
  - Khi đang cooldown: Rương hơi mờ hoặc hiện text đếm ngược thời gian (mm:ss).
  - Khi hết lượt trong ngày: Nút tự động ẩn đi để giữ giao diện gọn gàng.
- [x] Bấm vào Rương:
  - Nếu sẵn sàng: Gọi `_gameAdsService.TryShowReward(AdPlacementIds.HomeFloatingChest, onComplete, onFail)`.
  - Khi xem xong ad: Kích hoạt hiệu ứng mở rương (Chest open animation), bay hạt quà (coin/booster) cộng thẳng vào số dư của người chơi, cập nhật lại trạng thái cooldown.
- [x] Nếu đóng ad sớm: Không mở quà, giữ nguyên trạng thái.

## Implementation Notes

1. Tạo component `FloatingChestView`:
   - Lắng nghe / inject `IFloatingChestService`, `IGameAds`, `IRewardGranter`, `IGamePopup`.
   - Setup DOTween float animation trong `OnEnable()`, `Kill()` trong `OnDisable()`.
   - Quản lý coroutine/update đếm ngược cooldown nếu đang trong thời gian chờ.
2. Tích hợp vào `HomePage.cs`:
   - Gắn `FloatingChestView` vào cây phân cấp Canvas của Home hoặc instantiate qua `Resources.Load`.
   - Gọi `NotifyRewardOffered(AdPlacementIds.HomeFloatingChest)` khi rương ở trạng thái sẵn sàng xuất hiện.
3. Hiệu ứng nhận quà:
   - Sử dụng popup thông báo nhận quà sẵn có (`RewardPopup` hoặc flying effect) để mang lại cảm giác phấn khích.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Các tính năng IAP hoặc skin rương đặc biệt

## QA Test Cases

- **AC-1**: Hiển thị Floating Chest trên Home
  - Given: Người chơi vào màn hình chính Home và còn lượt nhận rương trong ngày
  - When: Màn hình Home hiển thị
  - Then: Rương quà nổi xuất hiện với animation lơ lửng nhẹ nhàng, không che lấp các nút bấm khác

- **AC-2**: Bấm vào rương và xem ad thành công
  - Given: Rương ở trạng thái sẵn sàng
  - When: Người chơi bấm vào rương và xem hoàn tất Rewarded Ad
  - Then: Hiệu ứng mở rương xuất hiện, quà được cộng vào inventory, rương chuyển sang trạng thái cooldown

- **AC-3**: Đếm ngược thời gian hồi chiêu
  - Given: Rương vừa nhận thưởng xong
  - When: Trạng thái cooldown đang chạy
  - Then: Đồng hồ đếm ngược hiển thị chính xác giây giảm dần; bấm vào rương có thể hiện toast báo thời gian còn lại

- **AC-4**: Ẩn rương khi hết lượt
  - Given: Người chơi đã nhận hết 4/4 lượt trong ngày
  - When: Lượt cuối cùng nhận xong
  - Then: Rương tự động biến mất khỏi màn hình Home

## Test Evidence

**Story Type**: UI
**Required evidence**:
- Logic: `Assets/Editor/Tests/FloatingChest/FloatingChestUiTests.cs` passing
- UI: Screenshot rương bay trên màn hình Home `Docs/production/qa/evidence/ads-flow-and-placements/05-floating-chest-home.png`

**Evidence**: [x] Created (`Docs/production/qa/evidence/ads-flow-and-placements/05-floating-chest-home.png`)

## Dependencies

- Depends on: Story 004
- Unlocks: None (Epic Complete)
