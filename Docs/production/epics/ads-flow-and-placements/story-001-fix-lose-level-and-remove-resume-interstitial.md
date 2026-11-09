# Story 001: Sửa thời điểm Interstitial LoseLevel & loại bỏ ResumeLevel

> **Epic**: ads-flow-and-placements
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-10
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md`
**Requirement**: AC-1

**ADR Governing Implementation**: N/A — Refactor luồng gọi Ads hiện có trong GameFlow
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: Tuân thủ port/adapter của `IGameAds`, gọi TryShowInter với continuation callback an toàn cả khi fail lẫn complete
- Forbidden: Không chèn Interstitial ad khi người chơi đang trong quá trình cân nhắc hồi sinh bằng Rewarded ad

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/Modules/GameFlow/Scripts/Popups/Result/NoMovesPopup/NoMovesPopup.cs`, `Assets/Modules/GameFlow/Scripts/Popups/Result/LosePopup/LosePopup.cs`, `Assets/Modules/GameFlow/Scripts/Popups/Result/InGameSetting/InGameSettingsPopup.cs`
- Test: `Assets/Modules/GameFlow/Tests/Editor/AdsFlowTimingTests.cs`
- Data: `AdPlacementIds.cs`

## Acceptance Criteria

*From Epic AC-1, scoped to this story:*

- [x] `NoMovesPopup` khi kết thúc show sequence không còn gọi `_gameAdsService.TryShowInter(GameFlowAds.LoseLevel, null, null)`.
- [x] `LosePopup` gọi `_gameAdsService.TryShowInter(GameFlowAds.LoseLevel, ...)` chỉ khi người chơi từ chối tiếp tục (bấm Close/Give Up dẫn đến kết thúc ván đấu), không gọi khi người chơi chọn xem Rewarded Ad `PlayOnContinue`.
- [x] `InGameSettingsPopup` loại bỏ hoàn toàn lệnh gọi `_gameAdsService.TryShowInter(GameFlowAds.ResumeLevel, null, null)` khi đóng popup.
- [x] Luồng đóng popup và chuyển cảnh không bị treo callback hay gián đoạn gameplay.

## Implementation Notes

1. Tại `NoMovesPopup.cs`:
   - Xoá dòng `_showSequence.OnComplete(() => _gameAdsService.TryShowInter(GameFlowAds.LoseLevel, null, null));`.
2. Tại `LosePopup.cs`:
   - Trong `OnCloseButtonClicked()` hoặc khi người chơi chấp nhận thua (Give Up): gọi `_gameAdsService.TryShowInter(GameFlowAds.LoseLevel, onProceed, onProceed)` trước khi chuyển về Home hoặc màn hình tổng kết.
   - Khi bấm `OnAdsContinueButtonClicked()`: Gọi trực tiếp `TryShowReward(GameFlowAds.PlayOnContinue, ...)` mà không phát bất kỳ Interstitial nào.
3. Tại `InGameSettingsPopup.cs`:
   - Xoá dòng `_gameAdsService.TryShowInter(GameFlowAds.ResumeLevel, null, null);` trong `HandleClose()`.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- [Story 002]: Xử lý Rewarded Ad x2 Daily Reward
- [Story 003]: Nhiệm vụ xem ad trong Daily Tasks

## QA Test Cases

- **AC-1**: Khi hết nước đi và mở `NoMovesPopup`
  - Given: Người chơi hết nước đi trong ván chơi
  - When: `NoMovesPopup` hiển thị và hoàn thành animation
  - Then: Không có lệnh `TryShowInter` nào được kích hoạt

- **AC-2**: Khi từ chối hồi sinh tại `LosePopup`
  - Given: Người chơi ở `LosePopup`
  - When: Người chơi bấm nút Đóng/Bỏ cuộc (Give Up)
  - Then: `TryShowInter(GameFlowAds.LoseLevel)` được gọi trước khi rời màn chơi

- **AC-3**: Khi tiếp tục chơi tại `LosePopup` bằng Rewarded Ad
  - Given: Người chơi ở `LosePopup`
  - When: Người chơi bấm nút xem Ad hồi sinh (`PlayOnContinue`)
  - Then: Chỉ có `TryShowReward` được gọi, không có `LoseLevel` Interstitial nào xuất hiện

- **AC-4**: Khi đóng `InGameSettingsPopup`
  - Given: Người chơi mở Settings/Pause giữa ván chơi
  - When: Người chơi đóng popup để quay lại bàn đấu
  - Then: Trò chơi tiếp tục ngay lập tức, không có quảng cáo `ResumeLevel` nào xuất hiện

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `Assets/Modules/GameFlow/Tests/Editor/AdsFlowTimingTests.cs`, passing in `unity-harness tests`

**Evidence**: [x] Passed all 4 test cases in `Assets/Modules/GameFlow/Tests/Editor/AdsFlowTimingTests.cs` (Games.Modules.GameFlow.Tests 19/19 passing in `unity-harness all`)

## Dependencies

- Depends on: None
- Unlocks: Story 002
