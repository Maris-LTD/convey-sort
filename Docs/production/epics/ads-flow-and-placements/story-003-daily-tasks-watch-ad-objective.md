# Story 003: Nhiệm vụ xem quảng cáo trong Daily Tasks

> **Epic**: ads-flow-and-placements
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 1 day
> **Last Updated**: 2026-11-10
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md`
**Requirement**: AC-3

**ADR Governing Implementation**: N/A — Mở rộng DailyTasks module lắng nghe Ads events
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: Tự động ghi nhận tiến độ qua EventBus hoặc callback từ `IGameAds`, không sửa đổi core gameplay loop
- Forbidden: Không đếm các lượt xem quảng cáo bị huỷ hoặc đóng sớm (chỉ tính lượt nhận thưởng thành công)

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/Modules/DailyTasks/Scripts/DailyTasksConfig.cs`, `Assets/Modules/DailyTasks/Scripts/DailyTasksController.cs`, `Assets/Modules/Ads/Scripts/GameAds.cs`
- Asset: `Assets/Modules/DailyTasks/Resources/DailyTasks/DailyTasksConfig.asset`
- Test: `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksWatchAdTaskTests.cs`

## Acceptance Criteria

*From Epic AC-3, scoped to this story:*

- [x] `DailyTaskType` mở rộng thêm loại nhiệm vụ `WatchAd`.
- [x] Khi người chơi hoàn thành xem bất kỳ Rewarded Ad nào trong game (hồi sinh, mua booster, x2 quà thắng, x2 daily reward, rương bay), tiến độ nhiệm vụ `WatchAd` tự động tăng lên 1.
- [x] Đóng ad sớm hoặc xem không thành công không được tính điểm tiến độ.
- [x] Nhiệm vụ `WatchAd` hiển thị đúng mô tả, icon và thanh tiến độ trong `DailyTasksPopup`. Khi đủ số lần, nút Claim mở ra để nhận điểm Activity Points.

## Implementation Notes

1. Tại `DailyTasksConfig.cs`:
   - Thêm enum `DailyTaskType.WatchAd`.
2. Tại `DailyTasksController.cs`:
   - Lắng nghe event `AdsImpressionEvent` (với `IsOpen = false` và không phải Interstitial) hoặc tạo event `RewardAdCompletedEvent` trên `IEventBus`.
   - Mỗi khi ad rewarded hoàn thành, gọi `TrackProgress(DailyTaskType.WatchAd, 1)`.
3. Cập nhật `DailyTasksConfig.asset`:
   - Thêm 1 task "Xem quảng cáo nhận thưởng" (Mục tiêu: 1 hoặc 2 lượt, Thưởng: ví dụ 20 Activity Points).

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- [Story 004 & 005]: Rương quà bay trên Home

## QA Test Cases

- **AC-1**: Xem Rewarded Ad thành công tăng tiến độ
  - Given: Người chơi có nhiệm vụ "Watch 1 Ad" (tiến độ 0/1)
  - When: Người chơi xem xong 1 Rewarded Ad bất kỳ
  - Then: Tiến độ nhiệm vụ tăng lên 1/1, chuyển sang trạng thái sẵn sàng Claim

- **AC-2**: Đóng ad sớm không tăng tiến độ
  - Given: Người chơi mở Rewarded Ad nhưng bấm đóng trước khi kết thúc
  - When: Ad đóng mà chưa nhận thưởng
  - Then: Tiến độ nhiệm vụ vẫn giữ nguyên 0/1

- **AC-3**: Claim thưởng nhiệm vụ
  - Given: Nhiệm vụ hoàn thành tiến độ 1/1
  - When: Người chơi bấm Claim trong `DailyTasksPopup`
  - Then: Điểm Activity Points tăng lên, thanh slider tiến độ rương ngày được cập nhật tương ứng

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksWatchAdTaskTests.cs` passing in `unity-harness tests`

**Evidence**: [x] `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksWatchAdTaskTests.cs` (4/4 tests passed in `unity-harness tests`)

## Dependencies

- Depends on: Story 002
- Unlocks: Story 004
