# Story 004: Nút Daily Tasks trên Home, mở khóa theo level & tích hợp ModuleInstaller

> **Epic**: Tính năng Daily Tasks (Nhiệm vụ hàng ngày)
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1 ngày
> **Last Updated**: 2026-11-08
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` + `Docs/production/epics/daily-tasks-system/EPIC.md`
**Requirement**: AC-3 (tích hợp gọn gàng tại Home và mở Popup nhiệm vụ hàng ngày của EPIC.md)

**ADR Governing Implementation**: N/A — epic chưa có ADR nào
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: draw call budget 100 (URP, WebGL 60fps)

**Engine**: Unity 6000.3.11f1 | **Risk**: HIGH
**Engine Notes**: none (uGUI + TextMeshPro + `IModuleUiRegistry`)

**Unity hints**:
- Code: `Assets/Modules/DailyTasks/Scripts/` (`DailyTasksButton`, `DailyTasksModule`) và `Assets/0 Projects/Scripts/Adapter/ModuleInstaller.cs`
- Test: `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksButtonAndModuleTests.cs` (asmdef `Games.Modules.DailyTasks.Tests`)
- Data: `DailyTasksConfig.startAtLevel`
- Scene / prefab: `Assets/Modules/DailyTasks/Resources/DailyTasks/DailyTasksButton.prefab` (mount vào slot trên Home qua `IModuleUiRegistry`)

## Acceptance Criteria

*Từ AC-3 của EPIC.md, phạm vi story này:*

- [x] Khi `level < startAtLevel`: nút `DailyTasksButton` hiển thị trạng thái locked kèm text `Lv.{startAtLevel}`, bấm không mở popup; khi `level >= startAtLevel`: nút hiển thị trạng thái available (kèm badge/chấm thông báo nếu có nhiệm vụ hoặc rương `Claimable`), bấm mở `DailyTasksPopup` đúng 1 instance (chống mở trùng khi popup đang hiển thị).
- [x] `DailyTasksModule` đăng ký `IDailyTasksController` vào `EjectService<IDailyTasksController>`, kích hoạt Task Tracker lắng nghe sự kiện, cung cấp prefab `DailyTasks/DailyTasksButton` vào slot Home (`home.left_rail`), và được cài đặt trong `ModuleInstaller` (được phép chạy qua `LiveOpsModuleGate`).
- [x] Nút `DailyTasksButton` implement `IUiSlotContent` để tự động refresh trạng thái mỗi khi vào Home hoặc sau khi nhận thưởng.
- [x] `DailyTasksButtonAndModuleTests` chạy và pass trong `unity-harness all`.

## Implementation Notes

Tham khảo mẫu `DailyRewardButton` và `DailyRewardModule`:
- `DailyTasksButton` implement `IUiSlotContent`, kiểm tra `_userData.Level < _controller.GetStartAtLevel()` để bật/tắt `availableState`, `lockedState`, `levelUnlockText` và `notificationBadge` (bật khi `HasAnyClaimable()`).
- Trong `OnButtonClick()`, kiểm tra `_gamePopup.IsVisible<DailyTasksPopup>() || _gamePopup.IsShowing<DailyTasksPopup>()` trước khi gọi `_gamePopup.Show<DailyTasksPopup>()`.
- Thêm `new Games.Modules.DailyTasks.DailyTasksModule()` vào danh sách `_modules` trong `Assets/0 Projects/Scripts/Adapter/ModuleInstaller.cs` và thêm tham chiếu `Games.Modules.DailyTasks` nếu cần.
- Tuân thủ harness rules: file ≤ 250 dòng, không comment, không `Debug.Log`.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 001, 002: Logic chu kỳ ngày, tracker và grant quà.
- Story 003: Nội dung bên trong `DailyTasksPopup`.

## QA Test Cases

*N/A — no qa-lead specs at this review mode (lean); implement against the Acceptance Criteria above.*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksButtonAndModuleTests.cs` passing in `unity-harness tests`; nghiệm thu trực tiếp trên Editor/Play mode, miễn screenshot theo quyết định 2026-11-04 (user tự xác nhận, ghi vào Completion Notes khi `game-done`)

**Evidence**:
- Tests: `Assets/Modules/DailyTasks/Tests/Editor/DailyTasksButtonAndModuleTests.cs` (4/4 tests pass trong `unity-harness all`, toàn bộ `Games.Modules.DailyTasks.Tests` 20/20 pass).
- Visual/UI: Miễn chụp ảnh screenshot theo quyết định 2026-11-04 (user tự nghiệm thu trên Play mode).

## Completion Notes

- Triển khai `DailyTasksButton.cs` kế thừa MonoBehaviour, implement `IUiSlotContent`, inject `IGameUserData`, `IGamePopup`, `IDailyTasksController`. Xử lý hiển thị lockedState khi `level < startAtLevel`, availableState khi `level >= startAtLevel`, notificationBadge khi có task hoặc milestone claimable.
- Tạo prefab `DailyTasksButton.prefab` tại `Assets/Modules/DailyTasks/Resources/DailyTasks/DailyTasksButton.prefab`.
- Triển khai `DailyTasksModule.cs` implement `ILiveOpsModule`, `IModuleSaveOwner`, đăng ký `IDailyTasksController` vào `EjectService`, nạp config, mount prefab vào slot `home.left_rail` qua `IModuleUiRegistry`.
- Đăng ký `DailyTasksModule` trong `ModuleInstaller.cs`.
- Thêm method `HasAnyClaimable()` vào `IDailyTasksController` và `DailyTasksController`.
- 100% tests và rules passed trong `unity-harness all`.

## Dependencies

- Depends on: Story 001, Story 002, Story 003 must be Complete
- Unlocks: None
