# Story 003: Popup UI Daily Tasks & thanh tiến độ rương thưởng ngày

> **Epic**: Tính năng Daily Tasks (Nhiệm vụ hàng ngày)
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1–2 ngày
> **Last Updated**: 2026-11-08
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` + `Docs/production/epics/daily-tasks-system/EPIC.md`
**Requirement**: AC-3 (UI danh sách nhiệm vụ và thanh tiến độ rương thưởng tích hợp gọn gàng tại Home hoặc Popup của EPIC.md)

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
- Code: `Assets/Modules/DailyTasks/Scripts/` (`DailyTasksPopup`, `DailyTaskItemView`, `DailyChestMilestoneView`)
- Test: `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksPopupTests.cs` (asmdef `Games.Modules.DailyTasks.Tests`)
- Data: `DailyTasksConfig` (`Assets/Modules/DailyTasks/Resources/DailyTasks/DailyTasksConfig.asset`)
- Scene / prefab: `Assets/Modules/DailyTasks/Resources/DailyTasks/DailyTasksPopup.prefab`

## Acceptance Criteria

*Từ AC-3 của EPIC.md, phạm vi story này:*

- [x] Mở `DailyTasksPopup` hiển thị thanh tiến độ điểm năng động hiện tại kèm các mốc rương ngày (`Locked` / `Claimable` / `Claimed`) và danh sách đầy đủ các nhiệm vụ hàng ngày (mô tả, thanh/chỉ số tiến độ `current/target`, phần thưởng, trạng thái `InProgress` / `Claimable` / `Claimed`).
- [x] Bấm nút Claim trên nhiệm vụ ở trạng thái `Claimable` hoặc bấm vào rương ở trạng thái `Claimable` gọi `IDailyTasksController.TryClaimTask` / `TryClaimChest` đúng 1 lần và cập nhật ngay trạng thái các dòng nhiệm vụ + thanh tiến độ rương trên popup.
- [x] `DailyTasksPopup` khai báo `[PopupPath("DailyTasks/DailyTasksPopup")]` và mở được qua `IGamePopup.Show<DailyTasksPopup>()` từ prefab `Resources/DailyTasks/DailyTasksPopup.prefab` mà không phát sinh lỗi missing reference hay console error.
- [x] `DailyTasksPopupTests` chạy và pass trong `unity-harness all`.

## Implementation Notes

Kế thừa `PopupBase` cho `DailyTasksPopup`, khai báo `[PopupPath("DailyTasks/DailyTasksPopup")]`. Tách component hiển thị từng dòng nhiệm vụ (`DailyTaskItemView`) và từng mốc rương trên thanh năng động (`DailyChestMilestoneView`). Khi người chơi bấm Claim nhiệm vụ, điểm năng động tăng có thể làm mốc rương chuyển sang `Claimable` ngay lập tức — vì vậy `DailyTasksPopup.Refresh()` cần cập nhật lại cả danh sách nhiệm vụ lẫn thanh tiến độ và các mốc rương.

Tạo asset `Assets/Modules/DailyTasks/Resources/DailyTasks/DailyTasksConfig.asset` và prefab `Assets/Modules/DailyTasks/Resources/DailyTasks/DailyTasksPopup.prefab` sử dụng bộ sprite SuperCasual sẵn có trong dự án. Tuân thủ harness rules: file ≤ 250 dòng, không comment, không `Debug.Log`.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 001, 002: Logic lưu trữ, reset qua ngày, tracker và grant quà.
- Story 004: Nút Daily Tasks trên Home và đăng ký `DailyTasksModule` vào `ModuleInstaller`.

## QA Test Cases

*N/A — no qa-lead specs at this review mode (lean); implement against the Acceptance Criteria above.*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksPopupTests.cs` passing in `unity-harness tests`; nghiệm thu trực tiếp trên Editor/Play mode, miễn screenshot theo quyết định 2026-11-04 (user tự xác nhận, ghi vào Completion Notes khi `game-done`)

**Evidence**: [x] Verified
- EditMode tests: `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksPopupTests.cs` (5/5 tests passing in `unity-harness all`).
- Prefab: `Assets/Modules/DailyTasks/Resources/DailyTasks/DailyTasksPopup.prefab` hoàn chỉnh, gắn `DailyTasksPopup`, `DailyTaskItemView`, `DailyChestMilestoneView`, đầy đủ UI wiring.
- Config asset: `Assets/Modules/DailyTasks/Resources/DailyTasks/DailyTasksConfig.asset` (5 tasks, 4 chest milestones).
- Miễn screenshot theo quyết định 2026-11-04 (user tự nghiệm thu Play mode).

## Dependencies

- Depends on: Story 001, Story 002 must be Complete
- Unlocks: Story 004
