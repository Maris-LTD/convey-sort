# Story 002: Claim trao quà qua IRewardGranter & chống nhận trùng

> **Epic**: Tính năng Daily Reward (Điểm danh hàng ngày)
> **Status**: Complete
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: 1–2 ngày
> **Last Updated**: 2026-11-08
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` + `Docs/production/epics/daily-reward-system/EPIC.md`
**Requirement**: AC-1 và AC-3 (danh sách quà + cộng trực tiếp vào inventory của EPIC.md)

**ADR Governing Implementation**: N/A — epic chưa có ADR nào
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: none

**Engine**: Unity 6000.3.11f1 | **Risk**: HIGH
**Engine Notes**: none (`IRewardGranter` và `IModuleSaveStore` đã có trong module Core)

**Unity hints**:
- Code: `Assets/Modules/DailyReward/Scripts/`
- Test: `Assets/Modules/DailyReward/Tests/Editor/DailyRewardClaimTests.cs` (asmdef `Games.Modules.DailyReward.Tests`)
- Data: `DailyRewardConfig.rewards` (phần tử thứ i = ngày i của chu kỳ)
- Scene / prefab: none

## Acceptance Criteria

*Từ AC-1 và AC-3 của EPIC.md, phạm vi story này:*

- [x] Claim ở ngày claimable grant đúng danh sách `RewardData` suy ra từ `DailyRewardConfig.rewards[dayIndex]` (map `ItemType` + `amount`), qua `IRewardGranter.GrantAll(rewards, DailyRewardIds.Source)` đúng 1 lần và tăng `claimedDays` đúng 1.
- [x] Claim lần 2 trong cùng ngày (double click / callback cũ): không grant, coin và booster quantity không đổi.
- [x] Save được mark claimed và persist TRƯỚC khi grant; nếu grant throw exception thì ngày vẫn ở trạng thái claimed và exception không văng lên UI.
- [x] Config thiếu/sai entry cho ngày hiện tại: `TryClaim` trả `false`, không grant, không crash.

## Implementation Notes

Suy ra `RewardData` từ `DailyRewardEntry(itemType, amount)`; `ItemType.Booster3` = AddSlot, `ItemType.Booster4` = RemoveColor (map đã có trong `MNV.RewardGranter`). Đăng ký `DailyRewardModule` qua `ModuleInstaller` đã có sẵn.

Thứ tự trong `TryClaim`: `Load()` lại save từ `IModuleSaveStore` → kiểm `CanClaimToday()` → mark + save → grant trong `try/catch`, không để exception văng lên onClick của popup (popup sẽ kẹt vì mọi button đã disable). Đây là pattern của `DailyBonusService.Claim`: thà mất quà khi lỗi còn hơn double-grant.

Test dùng fake `IRewardGranter` (ghi lại danh sách `RewardData` nhận được) và fake `IModuleSaveStore` (in-memory) để kiểm round-trip save. Tuân thủ harness rules: file ≤ 250 dòng, không comment, không `Debug.Log`.

## Out of Scope

*Story khác lo, không làm ở đây:*

- Story 001: tính ngày/chu kỳ và trạng thái ngày lịch.
- Story 003: popup UI và nút Claim gọi controller.
- Story 004, 005: nút Home và auto-show.

## QA Test Cases

*N/A — no qa-lead specs at this review mode (lean); implement against the Acceptance Criteria above.*

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `Assets/Modules/DailyReward/Tests/Editor/DailyRewardClaimTests.cs` passing in `unity-harness tests`

**Evidence**: [x] `Assets/Modules/DailyReward/Tests/Editor/DailyRewardClaimTests.cs` (4/4 EditMode tests pass in `unity-harness all`; total `Games.Modules.DailyReward.Tests` 9/9)

## Dependencies

- Depends on: Story 001 phải Complete
- Unlocks: Story 003
