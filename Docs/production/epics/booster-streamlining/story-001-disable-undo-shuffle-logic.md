# Story 001: Vô hiệu hóa Undo & Shuffle ở tầng booster logic

> **Epic**: Tinh giản Hệ thống Booster (Giữ AddSlot & RemoveColor)
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: 1 ngày
> **Last Updated**: 2026-11-06
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/booster-streamlining/EPIC.md`
**Requirement**: `AC-1`, `AC-3` của EPIC (phần logic)

**ADR Governing Implementation**: N/A — epic chưa có ADR (`Governing ADRs: none yet`)
**ADR Decision Summary**: Tắt Undo & Shuffle trong code và UI, chỉ active AddSlot & RemoveColor.
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none (no control manifest)
- Guardrails: none (no control manifest)

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW
**Engine Notes**: none (không dùng API mới; chỉ logic và cấu hình)

**Unity hints**:
- Code: `Assets/0 Projects/Scripts/Gameplay/Booster/` (Assembly-CSharp)
- Test: `Assets/Editor/Tests/Booster/BoosterAvailabilityTests.cs` (asmdef `Assembly-CSharp-Editor` trong `testAssemblies`)
- Data: `Assets/0 Projects/Data/BoosterConfigData.asset` và các key `GameConfigAdapter.BoosterUnlock` / `BoosterCoinPrices`
- Scene / prefab: không đụng (thuộc Story 002)

## Acceptance Criteria

*Từ epic `booster-streamlining`, scoped về tầng logic:*

- [x] Có một nguồn xác định booster đang bật trả về đúng tập `{AddSlot, RemoveColor}`; `Undo` và `Shuffle` trả về inactive (kiểm được bằng EditMode test trên hàm thuần/config).
- [x] Khi nhận `RequestUseBoosterEvent` với type `Undo` hoặc `Shuffle`, `BoosterManager` từ chối trước khi đổi state: không vào `PreUse`, không publish `BoosterConsumedEvent`, không ném exception/NullReference.
- [x] `AddSlot` và `RemoveColor` vẫn đi đúng flow `Idle → PreUse → Applying` như trước, không bị ảnh hưởng bởi cổng chặn mới.

## Implementation Notes

- **Giữ nguyên `BoosterType` enum (4 giá trị)** và dữ liệu save hiện có: enum được mirror ở Ads (`AdPlacements`, `GamePlacementMap`), Analytics, `RewardData`, `RewardTargetId`, IAP — xoá giá trị sẽ vỡ những chỗ này và save cũ.
- Thêm **một nguồn "active" duy nhất** (đề xuất: cờ `isEnabled` trên `BoosterConfig`/`BoosterConfigData`, hoặc một class thuần kiểu `BoosterAvailability` đọc từ config) — nơi duy nhất quyết định booster nào được bật. Story 002 và các epic UI sau dùng lại nguồn này, không hard-code danh sách rải rác.
- `BoosterManager.UseBooster` kiểm tra availability **trước** các guard hiện có (`_state`, `_boosters`, inventory) và return sớm — không log lỗi, không toast, không đổi state.
- Hàm availability phải thuần (không phụ thuộc MonoBehaviour/DI) để EditMode test gọi trực tiếp; phần wiring vào `BoosterManager` được xác thực ở smoke/Play mode của Story 003.
- Không cần migrate save: booster inactive còn số lượng trong save chỉ bị bỏ qua, không xoá. Có thể bỏ qua việc cấp default cho booster inactive trong `DefaultBoosterInventory.InitialBoosterData`, miễn không phát sinh lỗi.
- Các key cấu hình `BoosterUnlock` (`0_4|1_8|2_15|3_18`) và `BoosterCoinPrices` giữ nguyên định dạng; chỉ giá trị của booster inactive là không còn được dùng tới.

## Out of Scope

*Do story lân cận xử lý, không làm ở đây:*

- Story 002: ẩn nút trên `InGameCanvas`, đăng ký pre-use UI, tutorial level 4/8.
- Story 003: xác thực mua bằng coin/rewarded ad và unlock level 15/18.

## QA Test Cases

*N/A — no qa-lead specs at this review mode (lean); implement against the Acceptance Criteria above.*

## Test Evidence

**Story Type**: Logic
**Required evidence** (per the studio protocol; user tự nghiệm thu trên Editor/Play mode theo thỏa thuận):
- `Assets/Editor/Tests/Booster/BoosterAvailabilityTests.cs` passing trong `unity-harness tests`, cộng `unity-harness smoke` cho phần wiring runtime.

**Evidence**: [x] `unity-harness all` PASS (`Assembly-CSharp-Editor` 21/21, bao gồm `BoosterAvailabilityTests`)

## Completion Notes

- Tạo `BoosterAvailability` (`Assets/0 Projects/Scripts/Gameplay/Booster/BoosterAvailability.cs`) làm nguồn duy nhất xác định tập booster active `{AddSlot, RemoveColor}`.
- Chặn sớm `Undo` và `Shuffle` tại `BoosterManager.OnRequestUseBooster` và `BoosterManager.UseBooster` trước mọi guard state/inventory; `DefaultBoosterInventory.InitialBoosterData` chỉ cấp default cho booster active.
- Thêm `Assets/Editor/Tests/Booster/BoosterAvailabilityTests.cs` kiểm tra nguồn availability, việc từ chối `Undo`/`Shuffle` trước khi đổi state, và flow `Idle → PreUse → Applying` của `AddSlot`/`RemoveColor`.

## Dependencies

- Depends on: None
- Unlocks: Story 002
