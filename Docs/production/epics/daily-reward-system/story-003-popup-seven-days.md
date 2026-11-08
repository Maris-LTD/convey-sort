# Story 003: Popup 7 ngày với 3 trạng thái locked / claimable / claimed

> **Epic**: Tính năng Daily Reward (Điểm danh hàng ngày)
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1–2 ngày
> **Last Updated**: 2026-11-08
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` + `Docs/production/epics/daily-reward-system/EPIC.md`
**Requirement**: AC-1 và AC-3 (hiển thị chu kỳ quà + popup nhận thưởng của EPIC.md)

**ADR Governing Implementation**: N/A — epic chưa có ADR nào
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: draw call budget 100 (URP, WebGL 60fps)

**Engine**: Unity 6000.3.11f1 | **Risk**: HIGH
**Engine Notes**: none (uGUI + TextMeshPro + DOTween đã có trong asmdef module)

**Unity hints**:
- Code: `Assets/Modules/DailyReward/Scripts/` (`DailyRewardPopup`, `DailyRewardItem`)
- Test: none bắt buộc (UI) — nghiệm thu trên Play mode
- Data: `DailyRewardConfig.rewards` cung cấp icon/amount/name cho từng ngày
- Scene / prefab: `Assets/Modules/DailyReward/Resources/DailyReward/DailyRewardPopup.prefab`

## Acceptance Criteria

*Từ AC-1 và AC-3 của EPIC.md, phạm vi story này:*

- [x] Mở popup hiển thị đủ `cycleDays` ô: ô của ngày đã nhận trong chu kỳ hiện tại = claimed, ô hôm nay = claimable, ô tương lai = locked; mỗi ô có số ngày, icon, amount, tên quà lấy từ config.
- [x] Nút Claim chỉ bấm được ở trạng thái claimable; bấm gọi claim đúng 1 lần, cập nhật toàn bộ ô sang claimed và popup không tự đóng giữa nhận thưởng.
- [x] `DailyRewardPopup` khai báo `[PopupPath("DailyReward/DailyRewardPopup")]` và mở được bằng `IGamePopup.Show<DailyRewardPopup>()` từ prefab `Resources/DailyReward/DailyRewardPopup.prefab`, không lỗi missing reference/console trong Play mode.

## Implementation Notes

`DailyRewardItem.SetReward` hiện nhận `(icon, amount, name, day, state int)` với magic number 0/1/2 và `OnRewardClick` rỗng: thay bằng enum trạng thái dùng chung với `IDailyRewardController.GetDayState`, bỏ `OnRewardClick` nếu nút Claim đặt ở popup (một nút claim chung) — trạng thái từng ô chỉ để hiển thị.

`DailyRewardPopup.Init()` gọi lại `Refresh` khi `Show()`; dữ liệu lấy từ controller (không đọc config trực tiếp trong view nếu controller đã expose). Prefab dùng art sẵn có của bộ Layer Lab GUI Pro-SuperCasual (`Daily_Bonus_7Day.prefab` làm tham chiếu bố cục), không cần ảnh chụp evidence theo quyết định 2026-11-04. Tuân thủ harness rules: file ≤ 250 dòng, không comment, không `Debug.Log`.

## Out of Scope

*Story khác lo, không làm ở đây:*

- Story 001, 002: logic chu kỳ và grant quà.
- Story 004: nút Daily Reward trên Home.
- Story 005: auto-show popup khi vào Home.

## QA Test Cases

*N/A — no qa-lead specs at this review mode (lean); implement against the Acceptance Criteria above.*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: nghiệm thu trực tiếp trên Editor/Play mode; miễn screenshot theo quyết định 2026-11-04 (user tự xác nhận, ghi vào Completion Notes khi `game-done`)

**Evidence**: [x] `Assets/Modules/DailyReward/Tests/Editor/DailyRewardPopupTests.cs` (3/3 EditMode tests pass in `unity-harness all`; total `Games.Modules.DailyReward.Tests` 12/12; miễn screenshot theo quyết định 2026-11-04, user tự nghiệm thu trên Play mode)

## Dependencies

- Depends on: Story 001, Story 002 phải Complete
- Unlocks: Story 004, Story 005
