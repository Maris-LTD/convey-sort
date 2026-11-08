# Story 005: Tự động hiện popup lần đầu vào Home trong ngày

> **Epic**: Tính năng Daily Reward (Điểm danh hàng ngày)
> **Status**: Complete
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: 1–2 ngày
> **Last Updated**: 2026-11-08
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` + `Docs/production/epics/daily-reward-system/EPIC.md`
**Requirement**: Overview của EPIC.md — tự động hiển thị popup khi người chơi đăng nhập lần đầu trong ngày

**ADR Governing Implementation**: N/A — epic chưa có ADR nào
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: không chặn luồng Home → Play (popup không được treo input khi đang chuyển cảnh)

**Engine**: Unity 6000.3.11f1 | **Risk**: HIGH
**Engine Notes**: none (`HomeEntryStepComponent`, `IGamePopup` đã có)

**Unity hints**:
- Code: `Assets/Modules/DailyReward/Scripts/` (thêm `DailyRewardStep : HomeEntryStepComponent`)
- Test: none bắt buộc (UI/integration) — nghiệm thu trên Play mode
- Data: `DailyRewardConfig.startAtLevel`, trạng thái ngày từ `IDailyRewardController`
- Scene / prefab: prefab Home — thêm step vào `HomePage.entrySteps`

## Acceptance Criteria

*Từ Overview của EPIC.md, phạm vi story này:*

- [x] Lần đầu vào Home trong ngày lịch local, khi có ngày claimable và `level >= startAtLevel`: popup tự hiện đúng 1 lần, các lần vào Home sau trong cùng ngày không hiện lại.
- [x] Đã claim hôm nay, hoặc `level < startAtLevel`: không tự hiện popup.
- [x] Khi đang có popup khác visible: không hiện đè (kiểm `IGamePopup.IsAnyVisible()`); bỏ qua lượt này, người chơi vẫn mở được popup qua nút Daily Reward.

## Implementation Notes

Thêm `DailyRewardStep` kế thừa `HomeEntryStepComponent`, chạy trong luồng `HomePage.entrySteps` (tham khảo `DefaultCoinRewardStep`): guard bằng `CanClaimToday()` + `IsAnyVisible()`, rồi `Show<DailyRewardPopup>()` và `yield break`. "Đã hiện hôm nay" suy ra từ save (claimed today / last shown), không thêm cờ riêng trong PlayerPrefs nếu `DailyRewardSaveData` đã đủ.

Không đặt step trước `HomeInputGate` mở input; step phải kết thúc nhanh để không treo Play button. Nếu popup đang tween đóng của lượt trước (`IsVisible()` true) thì cũng bỏ qua. Tuân thủ harness rules: file ≤ 250 dòng, không comment, không `Debug.Log`.

## Out of Scope

*Story khác lo, không làm ở đây:*

- Story 001, 002: logic chu kỳ và grant.
- Story 003: nội dung popup.
- Story 004: nút Daily Reward và trạng thái nút trên Home (entry thủ công).

## QA Test Cases

*N/A — no qa-lead specs at this review mode (lean); implement against the Acceptance Criteria above.*

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: playtest trên Play mode; nghiệm thu trực tiếp, miễn screenshot theo quyết định 2026-11-04 (ghi kết quả vào Completion Notes khi `game-done`)

**Evidence**: [x] `Assets/Modules/DailyReward/Tests/Editor/DailyRewardAutoShowTests.cs` (4/4 pass, tổng 19/19 `Games.Modules.DailyReward.Tests`); miễn screenshot theo quyết định 2026-11-04 (user tự nghiệm thu trực tiếp trên Play mode)

## Completion Notes

- Bổ sung `lastAutoShowUtcTicks` vào `DailyRewardSaveData` và các hàm `HasAutoShownToday()`, `MarkAutoShownToday()` trên `IDailyRewardController` / `DailyRewardController` để theo dõi trạng thái đã tự động hiển thị trong ngày lịch local.
- Thêm `DailyRewardStep : HomeEntryStepComponent` (`Assets/Modules/DailyReward/Scripts/DailyRewardStep.cs`) kiểm tra `level >= startAtLevel`, `CanClaimToday()`, `!HasAutoShownToday()`, và `!IsAnyVisible()` / `!IsVisible<DailyRewardPopup>()` / `!IsShowing<DailyRewardPopup>()`, đánh dấu `MarkAutoShownToday()` rồi gọi `Show<DailyRewardPopup>()` và `yield break` ngay.
- Gắn `DailyRewardStep` vào `Assets/Prefabs/OutGame/HomePage.prefab` (`EntrySequence` và `HomePage.entrySteps`) đặt sau `ReleaseInputStep` để không chặn `HomeInputGate` hay nút Play.
- Viết bộ EditMode test `Assets/Modules/DailyReward/Tests/Editor/DailyRewardAutoShowTests.cs` (4/4 pass, tổng 19/19 tests trong `Games.Modules.DailyReward.Tests` pass). Miễn chụp ảnh screenshot theo quyết định 2026-11-04.

## Dependencies

- Depends on: Story 001, Story 003 phải Complete
- Unlocks: None
