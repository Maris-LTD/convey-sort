# Story 002: Booster bar chỉ còn AddSlot & RemoveColor, tutorial level 4/8 không chặn

> **Epic**: Tinh giản Hệ thống Booster (Giữ AddSlot & RemoveColor)
> **Status**: Complete
> **Layer**: Core
> **Type**: UI
> **Estimate**: 1 ngày
> **Last Updated**: 2026-11-06
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/booster-streamlining/EPIC.md`
**Requirement**: `AC-1`, `AC-3` của EPIC (phần UI/tutorial)

**ADR Governing Implementation**: N/A — epic chưa có ADR (`Governing ADRs: none yet`)
**ADR Decision Summary**: Giao diện Ingame chỉ còn hiển thị 2 nút booster AddSlot và RemoveColor; tắt hoàn toàn Undo & Shuffle.
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none (no control manifest)
- Guardrails: none (no control manifest)

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW
**Engine Notes**: none (không dùng API mới; chỉ prefab/data/tutorial flow)

**Unity hints**:
- Code: `Assets/0 Projects/Scripts/Gameplay/Booster/BoosterButtonContainer.cs`, `BoosterButtonView.cs`, `Assets/0 Projects/Scripts/Tutorial/UndoBoosterTut/ClickBoosterButtonStep.cs`
- Data: `Assets/0 Projects/Data/TutorialData.asset`, `Assets/0 Projects/Data/BoosterConfigData.asset`
- Scene / prefab: `Assets/0 Projects/Prefabs/InGame/InGameCanvas.prefab` (`buttonMappings`, 4 `BoosterButtonView`), `Assets/0 Projects/Prefabs/InGame/Tutorials/UndoBoosterTut.prefab`, `Assets/0 Projects/Prefabs/InGame/Tutorials/ShuffleBoosterTut.prefab`

## Acceptance Criteria

*Từ epic `booster-streamlining`, scoped về UI và tutorial:*

- [x] Thanh booster trong `InGameCanvas` chỉ còn 2 nút `AddSlot` và `RemoveColor`; `Undo` và `Shuffle` ẩn hoàn toàn (không render, không bấm được) trong mọi level.
- [x] `BoosterButtonContainer.Initialize` không đăng ký pre-use UI cho `Undo`/`Shuffle` và không ném `ArgumentOutOfRangeException`; `GetBoosterButtonRectRequest` cho 2 loại này trả `Found=false` an toàn thay vì lỗi.
- [x] Vào level 4 và level 8 không còn bước tutorial bấm `Undo`/`Shuffle`: game không bị giữ `IsInputLocked`, tutorial không treo; level 15 và 18 vẫn hướng dẫn `AddSlot`/`RemoveColor` bình thường.

## Implementation Notes

- Lọc `buttonMappings` bằng nguồn availability của Story 001 (khuyến nghị) thay vì xoá entry khỏi prefab — giữ prefab đồng bộ với enum và dễ bật lại sau này. Với mapping bị loại: ẩn/huỷ `BoosterButtonView` và **không** gọi `RegisterPreUseUI`.
- `GetBoosterPreUseUI` hiện `switch` ném `ArgumentOutOfRangeException` cho giá trị lạ — giữ nguyên switch, nhưng chỉ gọi cho booster active.
- **Tutorial là điểm chặn mềm bắt buộc xử lý**: `ClickBoosterButtonStep.Run()` set `IsInputLocked = true` rồi chờ `RequestUseBoosterEvent`; nếu nút bị ẩn, `Found=false` khiến coroutine dừng mà không ai mở khoá input. Chọn một trong hai: (a) bỏ entry level 4 và 8 khỏi `TutorialData.asset`, hoặc (b) cho `ClickBoosterButtonStep` tự skip (gọi `onNextStep` + giải phóng input) khi booster không active. Phải kiểm tra cả 2 level.
- Không đổi nhãn/hình ảnh của 2 nút còn lại; không đụng bố cục thanh booster ngoài việc loại 2 nút.
- Kiểm tra `SetBoosterButton` (TestPanel debug) và các tham chiếu tên GameObject `Undo`/`Shuffle` để không phát sinh NRE trong builds debug.

## Out of Scope

*Do story lân cận xử lý, không làm ở đây:*

- Story 001: cổng chặn trong `BoosterManager` và nguồn availability.
- Story 003: xác thực mua coin/ad và unlock level 15/18.

## QA Test Cases

*N/A — no qa-lead specs at this review mode (lean); implement against the Acceptance Criteria above.*

## Test Evidence

**Story Type**: UI
**Required evidence** (per the studio protocol; user tự nghiệm thu trực tiếp trên Editor/Play mode theo thỏa thuận, không cần screenshot):
- Play mode: thanh booster ở level bất kỳ chỉ có 2 nút; vào level 4 và 8 không bị khoá input/treo tutorial.
- `unity-harness smoke` PASS (0 console errors).

**Evidence**: [x] `unity-harness all` PASS (`Assembly-CSharp-Editor` 25/25, bao gồm `BoosterBarTwoButtonsTests`)

## Completion Notes

- Cập nhật `BoosterButtonContainer`: lọc `buttonMappings` theo `BoosterAvailability.IsEnabled`, ẩn `Undo`/`Shuffle`, chỉ khởi tạo và đăng ký `PreUseUI` cho `AddSlot`/`RemoveColor`, trả `Found=false` cho `GetBoosterButtonRectRequest` của booster đã tắt.
- Cập nhật `InGameCanvas.prefab` tắt mặc định GameObject `Undo` và `Shuffle` (vẫn giữ entry trong `buttonMappings`); cập nhật `SetBoosterButton` chỉ tác động lên `BoosterAvailability.ActiveBoosters`.
- Xoá entry tutorial level 4 & 8 khỏi `TutorialData.asset`, bổ sung kiểm tra `BoosterAvailability.IsEnabled` trong `TutorialDatabase.GetInstance` và tự skip + mở khoá `IsInputLocked` an toàn trong `ClickBoosterButtonStep`.
- Thêm `Assets/Editor/Tests/Booster/BoosterBarTwoButtonsTests.cs` kiểm chứng toàn bộ 3 AC.

## Dependencies

- Depends on: Story 001
- Unlocks: Story 003
