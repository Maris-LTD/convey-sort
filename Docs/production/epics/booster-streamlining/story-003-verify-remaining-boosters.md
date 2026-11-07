# Story 003: Xác thực mua, mở khóa và sử dụng AddSlot & RemoveColor

> **Epic**: Tinh giản Hệ thống Booster (Giữ AddSlot & RemoveColor)
> **Status**: Complete
> **Layer**: Core
> **Type**: Integration
> **Estimate**: 1 ngày
> **Last Updated**: 2026-11-06
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/booster-streamlining/EPIC.md`
**Requirement**: `AC-2`, `AC-3` của EPIC

**ADR Governing Implementation**: N/A — epic chưa có ADR (`Governing ADRs: none yet`)
**ADR Decision Summary**: Mở khoá và sử dụng AddSlot/RemoveColor bình thường qua coin hoặc rewarded ad mock; không phát sinh lỗi từ các handler Undo/Shuffle đã tắt.
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none (no control manifest)
- Guardrails: none (no control manifest)

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/0 Projects/Scripts/Gameplay/Booster/BoosterButtonView.cs`, `BuyBoosterPopup.cs`, `DefaultBoosterInventory.cs`, `Assets/0 Projects/Scripts/Adapter/AdsComposition.cs`
- Test: `Assets/Editor/Tests/Booster/` (Assembly-CSharp-Editor trong `testAssemblies`)
- Data: `GameConfigAdapter.BoosterUnlock` (`2_15|3_18` cho 2 booster còn lại), `BoosterPerPurchase`, `BoosterCoinPrices`
- Evidence: `Docs/production/qa/evidence/booster-streamlining/story-003/playtest.md`

## Acceptance Criteria

*Từ epic `booster-streamlining`, scoped về kiểm chứng end-to-end:*

- [x] Trong game khi `AddSlot` có 0 lượng: bấm nút mở `BuyBoosterPopup`, mua bằng coin trừ đúng `BoosterPerPurchase × BoosterPriceConfig.GetCoinPrice`, nhận đủ số lượng và dùng được ngay.
- [x] Khi rewarded ad mock khả dụng: mua qua ad nhận đúng số lượng (1) và dùng được; ad fail/huỷ không trừ coin và không tăng số lượng.
- [x] Level 15 mở khoá `AddSlot`, level 18 mở khoá `RemoveColor`; console không có NullReference/exception từ pre-use UI hoặc handler của `Undo`/`Shuffle`; `unity-harness all` và `unity-harness smoke` PASS.

## Implementation Notes

- Đây là story kiểm chứng: chỉ sửa code khi phát hiện lỗi thuộc phạm vi epic (ví dụ handler Undo/Shuffle còn đăng ký, reward grant booster đã tắt gây lỗi). Ghi lại mọi sửa đổi vào Completion Notes.
- Luồng cần đi qua: `BoosterButtonView.OnButtonClick` → hết hàng → `BuyBoosterPopup` (coin) hoặc `IGameAds.TryShowReward` (mock) → `BoosterPurchasedEvent` → `RequestUseBoosterEvent` → pre-use UI của booster tương ứng → `BoosterConsumedEvent`.
- Reward ngoài game (chest, journey, IAP, welcome-back) vẫn có thể cấp `ItemType.Booster1/2` (Undo/Shuffle): chỉ cần **không lỗi** khi nhận; không mở rộng phạm vi sang việc bỏ các reward đó.
- Ghi playtest note ngắn: level dùng để test, số coin trước/sau, số lượng booster trước/sau, kết quả ad mock, console sạch.

## Out of Scope

*Do story lân cận xử lý, không làm ở đây:*

- Story 001/002: cổng chặn logic, ẩn nút, tutorial.
- Bỏ Undo/Shuffle khỏi reward pool của Chest/Journey/IAP (thuộc epic liveops/shop sau).

## QA Test Cases

*N/A — no qa-lead specs at this review mode (lean); implement against the Acceptance Criteria above.*

## Test Evidence

**Story Type**: Integration
**Required evidence** (per the studio protocol; user tự nghiệm thu trực tiếp trên Editor/Play mode theo thỏa thuận):
- Playtest note `Docs/production/qa/evidence/booster-streamlining/story-003/playtest.md`.
- `unity-harness all` và `unity-harness smoke` PASS.

**Evidence**: [x] `Docs/production/qa/evidence/booster-streamlining/story-003/playtest.md`, `unity-harness all` PASS (`Assembly-CSharp-Editor` 30/30) và `unity-harness smoke` PASS (0 console errors).

## Completion Notes

- Kiểm chứng toàn bộ luồng end-to-end (`BoosterButtonView.OnButtonClick` → `BuyBoosterPopup` coin / rewarded ad mock → `BoosterPurchasedEvent` → `BoosterFlyCompletedEvent` → `RequestUseBoosterEvent` → `PreUseUI` → `BoosterConsumedEvent`) cho cả `AddSlot` và `RemoveColor`; không phát hiện lỗi phát sinh từ code runtime của Story 001 & 002.
- Thêm bộ EditMode integration tests `Assets/Editor/Tests/Booster/RemainingBoostersIntegrationTests.cs` và `Assets/Editor/Tests/Booster/RemainingBoostersTestDoubles.cs` xác thực mua bằng coin, mua qua rewarded ad mock (thành công và thất bại/huỷ), mở khoá ở level 15/18 và an toàn trước dữ liệu/sự kiện của `Undo`/`Shuffle`.
- Ghi playtest note tại `Docs/production/qa/evidence/booster-streamlining/story-003/playtest.md`.

## Dependencies

- Depends on: Story 002
- Unlocks: Đóng epic `booster-streamlining`
