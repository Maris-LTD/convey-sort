# Story 004: Nút Daily Reward trên Home — mở khóa theo level & mở popup

> **Epic**: Tính năng Daily Reward (Điểm danh hàng ngày)
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1 ngày
> **Last Updated**: 2026-11-08
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` + `Docs/production/epics/daily-reward-system/EPIC.md`
**Requirement**: AC-3 (điểm vào popup nhận thưởng) + `startAtLevel` trong `DailyRewardConfig`

**ADR Governing Implementation**: N/A — epic chưa có ADR nào
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: draw call budget 100 (nút là 1 image + 1 TMP, không sinh thêm canvas riêng)

**Engine**: Unity 6000.3.11f1 | **Risk**: HIGH
**Engine Notes**: none (uGUI + TextMeshPro)

**Unity hints**:
- Code: `Assets/Modules/DailyReward/Scripts/DailyRewardButton.cs`
- Test: nếu tách được logic kiểm level thành hàm thuần: `Assets/Modules/DailyReward/Tests/Editor/DailyRewardButtonStateTests.cs`
- Data: `DailyRewardConfig.startAtLevel`
- Scene / prefab: prefab Home có `HomePage` (UI outgame) — gắn `DailyRewardButton`

## Acceptance Criteria

*Từ AC-3 của EPIC.md + `startAtLevel`, phạm vi story này:*

- [x] Khi `level < startAtLevel`: nút hiển thị trạng thái locked kèm text `Lv.N` (N = `startAtLevel`), bấm không mở popup.
- [x] Khi `level >= startAtLevel`: nút hiển thị trạng thái available, bấm mở `DailyRewardPopup` đúng 1 instance (không tạo trùng).
- [x] `DailyRewardController` nhận được `DailyRewardConfig` (không còn null): `GetCycleDays()` và `GetStartAtLevel()` trả giá trị từ config asset.
- [x] Nút được gắn trên prefab Home và refresh trạng thái mỗi lần vào Home (sau khi level đổi hoặc claim).

## Implementation Notes

Sửa bug hiện có trong `DailyRewardButton.RefreshButtonState`: `availableState.SetActive(isLocked)` / `lockedState.SetActive(!isLocked)` đang đảo — available phải bật khi `!isLocked`, locked khi `isLocked`; `levelUnlockText` chỉ bật khi locked. `GetStartAtLevel` hiện NRE vì `_config` chưa được gán: truyền `DailyRewardConfig` vào controller khi khởi tạo (qua `DailyRewardModule.Install` hoặc inject config tương tự mô-đun khác), không `Resources.Load` rải rác trong view.

Nút dùng `IGamePopup.Show<DailyRewardPopup>()` (đã inject); trước khi show kiểm `IsShowing`/`IsVisible` để không mở trùng. Refresh gọi từ hook vào Home đã có (vd `HomeEntryStepComponent` hoặc sự kiện vào Home). Tuân thủ harness rules: file ≤ 250 dòng, không comment, không `Debug.Log`.

## Out of Scope

*Story khác lo, không làm ở đây:*

- Story 001, 002: logic chu kỳ và grant.
- Story 003: nội dung popup, các ô quà và nút Claim.
- Story 005: tự động hiện popup khi vào Home.

## QA Test Cases

*N/A — no qa-lead specs at this review mode (lean); implement against the Acceptance Criteria above.*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: nghiệm thu trực tiếp trên Editor/Play mode; miễn screenshot theo quyết định 2026-11-04 (user tự xác nhận, ghi vào Completion Notes khi `game-done`)

**Evidence**: [x] `Assets/Modules/DailyReward/Tests/Editor/DailyRewardButtonStateTests.cs` (3/3 pass, tổng 15/15 `Games.Modules.DailyReward.Tests`); miễn screenshot theo quyết định 2026-11-04 (user tự nghiệm thu trực tiếp trên Play mode)

## Completion Notes

- Sửa điều kiện bật/tắt `availableState`, `lockedState` và `levelUnlockText` trong `DailyRewardButton.RefreshButtonState()` theo `level < startAtLevel`, gán text `Lv.{startAtLevel}`.
- Chặn mở trùng `DailyRewardPopup` trong `DailyRewardButton.OnButtonClick()` bằng kiểm tra `_gamePopup.IsVisible<DailyRewardPopup>() || _gamePopup.IsShowing<DailyRewardPopup>()`.
- Implement `IUiSlotContent` trên `DailyRewardButton` và gọi `RefreshButtonState()` trong `OnEnable()` + `Refresh()` để đồng bộ trạng thái mỗi lần vào Home (`HomePage.RefreshSlotContents()`).
- Đăng ký `IDailyRewardController` vào `EjectService<IDailyRewardController>` và mount prefab `DailyReward/DailyRewardButton` vào slot `home.left_rail` trong `DailyRewardModule.Install()`.
- Miễn chụp ảnh screenshot theo quyết định 2026-11-04; user tự kiểm tra trên Play mode.

## Dependencies

- Depends on: Story 001, Story 003 phải Complete
- Unlocks: None
