# Story 004: Nối UIKit Screen - Leaderboard

> **Epic**: Thiết kế lại UI Outgame & LiveOps theo Penpot UIKit
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-24
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/outgame-ui-redesign/EPIC.md`, `Docs/design/gdd/game-concept.md`, Penpot `Screens/Screen - Leaderboard`
**Requirement**: `AC-4`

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
- Code: `Assets/Modules/Leaderboard/Scripts/`
- Test: Play mode screenshot verification
- Data: N/A
- Scene / prefab: `Assets/Modules/Leaderboard/Prefabs/Leaderboard.prefab`, `Assets/Modules/Leaderboard/Prefabs/leaderboardItem.prefab`, `Assets/0 Projects/UIKit/Prefabs/Cards/Leaderboard_Tab_Switch.prefab`, `Assets/0 Projects/UIKit/Prefabs/Cards/Leaderboard_Rank_Row.prefab`, `Assets/0 Projects/UIKit/Prefabs/Cards/Leaderboard_My_Row.prefab`

## Acceptance Criteria

*From `Docs/production/epics/outgame-ui-redesign/EPIC.md`, scoped to this story:*

- [x] `Leaderboard.prefab` nối nested prefab `Leaderboard_Tab_Switch.prefab` cho 2 sub-tab Nation / Global, giữ nguyên logic chuyển tab và cập nhật dữ liệu bảng xếp hạng.
- [x] `leaderboardItem.prefab` nối `Leaderboard_Rank_Row.prefab` (hiển thị đúng thứ hạng, huy hiệu Top 1–3, cờ quốc gia, tên và điểm level) và thanh Floating Player Row dùng `Leaderboard_My_Row.prefab` (ghim Top/Bottom khi cuộn ngoài viewport, click cuộn về đúng vị trí).
- [x] Màn hình `Screen - Leaderboard` hiển thị khớp Penpot trên `1080×2340`, `1080×1920`, `1536×2048` trong Play Mode, không lỗi ScrollView hoặc cắt chữ.

## Implementation Notes

Bảo toàn toàn bộ logic tinh gọn của epic `outgame-ui-leaderboard` (1 ScrollView duy nhất, 2 sub-tabs Nation/Global, Floating Player Row). Kiểm tra lại tất cả reference từ script Leaderboard tới các phần tử con trong UIKit prefabs.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 005: Popup Daily Reward & Daily Tasks.

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: a screenshot of each screen touched, `Docs/production/qa/evidence/story-004-uikit-leaderboard-screen/01-leaderboard.png`

**Evidence**: [x] `unity-harness all` PASS + Play Mode screenshots saved (`01-leaderboard.png`, `02-leaderboard-1080x1920.png`, `03-leaderboard-1536x2048.png`)

## Dependencies

- Depends on: Story 002
- Unlocks: None
