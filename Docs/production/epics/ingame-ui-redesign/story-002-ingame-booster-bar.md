# Story 002: Nối UIKit Booster Button Prefab vào Thanh Booster Đáy Màn Hình

> **Epic**: Thiết kế lại UI Ingame
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-18
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/ingame-ui-redesign/EPIC.md`, `Docs/design/gdd/game-concept.md`, Penpot `Screens/Screen - Ingame` & `Screen - Ingame Boosters`
**Requirement**: `AC-2`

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
- Code: `Assets/0 Projects/Scripts/Gameplay/Booster/BoosterButtonView.cs`, `Assets/0 Projects/Scripts/Gameplay/Booster/BoosterButtonContainer.cs`
- Test: Play mode screenshot verification
- Data: BoosterConfig ScriptableObjects
- Scene / prefab: `Assets/0 Projects/Prefabs/UI/Booster/BoosterButton.prefab`, `Assets/0 Projects/Prefabs/InGame/InGameCanvas.prefab`, `Assets/0 Projects/UIKit/Prefabs/Buttons/Booster_Button.prefab`

## Acceptance Criteria

*From `Docs/production/epics/ingame-ui-redesign/EPIC.md`, scoped to this story:*

- [x] `BoosterButton.prefab` nối nested prefab `Booster_Button.prefab` (hoặc đồng bộ 4 trạng thái `Count`, `Free`, `Locked`, `Plus` với nested `Button_Icon_Plus.prefab`) và map đầy đủ `SerializeField` trên `BoosterButtonView.cs` (`lockedGroup`, `unlockedGroup`, `numberText`, `plusIcon`, `freeTag`, `priceText`, `clickButton`).
- [x] Thanh `SafeArea/Bottom` trong `InGameCanvas.prefab` căn giữa, khoảng cách giữa các nút booster cân đối (`180×180`, spacing `60` theo Penpot), hiển thị rõ trạng thái bị khóa (`LV. XX`), miễn phí (`FREE`), có số lượng (`Label_Badge02`), hoặc hết số lượng (`Button_Icon_Plus` / giá coin).
- [x] Ảnh chụp Play Mode xác nhận trạng thái Booster hiển thị đúng theo level hiện tại và bấm sử dụng/mua booster hoạt động bình thường.

## Implementation Notes

Kiểm tra `BoosterButtonView.cs` (đặc biệt `UpdateVisuals` và `RefreshPlusContent`) khi nối lại references từ `Booster_Button.prefab` để không bị null reference với `plusImage`/`priceText` và vẫn giữ liên kết nested prefab tới `Button_Icon_Plus.prefab`.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 001: Top bar Level Pill & Settings Button.
- Story 003: Kiểm tra đa độ phân giải `1080×1920`, `1536×2048` và vùng ống nghiệm 3D.

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: a screenshot of each screen touched, `Docs/production/qa/evidence/story-002-ingame-booster-bar/01-booster-states.png`

**Evidence**: [x] [01-booster-states.png](../../qa/evidence/story-002-ingame-booster-bar/01-booster-states.png)

## Dependencies

- Depends on: Story 001 must be Complete
- Unlocks: Story 003
