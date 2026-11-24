# Story 001: Nối UIKit Screen - Loading

> **Epic**: Thiết kế lại UI Outgame & LiveOps theo Penpot UIKit
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-24
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/outgame-ui-redesign/EPIC.md`, `Docs/design/gdd/game-concept.md`, Penpot `Screens/Screen - Loading`
**Requirement**: `AC-1`

**ADR Governing Implementation**: N/A — chưa có ADR cho Presentation UI
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none (no control manifest)
- Guardrails: none (no control manifest)

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/0 Projects/Scripts/` (loading controller trong scene `Loading.unity`)
- Test: Play mode screenshot verification
- Data: N/A
- Scene / prefab: `Assets/0 Projects/Scenes/Loading.unity`, `Assets/0 Projects/UIKit/Prefabs/Controls/Progress_Loading_Bar.prefab`, `Assets/0 Projects/UIKit/Fonts/LilitaOne-Regular SDF.asset`

## Acceptance Criteria

*From `Docs/production/epics/outgame-ui-redesign/EPIC.md`, scoped to this story:*

- [x] `Assets/0 Projects/Scenes/Loading.unity` thay thế thanh tiến trình cũ bằng nested prefab `Progress_Loading_Bar.prefab`, giữ nguyên liên kết script cập nhật phần trăm tải.
- [x] Toàn bộ text hiển thị trên `Screen - Loading` (tiêu đề, trạng thái/phần trăm loading) sử dụng `LilitaOne-Regular SDF` và material preset đúng chuẩn Penpot UIKit.
- [x] Giao diện `Screen - Loading` hiển thị cân đối, không cắt chữ hay lệch bố cục trên 3 độ phân giải `1080×2340`, `1080×1920`, `1536×2048` trong Play Mode.

## Implementation Notes

Giữ nguyên liên kết nested prefab tới `Progress_Loading_Bar.prefab` thay vì unpack để đồng bộ với UIKit. Đảm bảo luồng chuyển từ `Loading.unity` sang `Home` / `Play` hoạt động bình thường không lỗi console.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 002: Màn hình Home, HUD Resource, Play Button và Bottom Navbar.
- Story 003: Popup Settings & Profile.

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: a screenshot of each screen touched, `Docs/production/qa/evidence/story-001-uikit-loading-screen/01-loading.png`

**Evidence**: [x] Verified on Play Mode (`01-loading.png`, `01-loading-1080x1920.png`, `01-loading-1536x2048.png`)

## Dependencies

- Depends on: None
- Unlocks: Story 002
