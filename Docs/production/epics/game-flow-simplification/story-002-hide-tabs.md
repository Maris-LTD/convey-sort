# Story 002: Ẩn tab Shop/Journey/Other trên Home

> **Epic**: Đơn giản hóa luồng game (Sprint 0)
> **Status**: Complete
> **Layer**: Feature
> **Type**: UI
> **Estimate**: 1 ngày
> **Last Updated**: 2026-11-04
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` (Sprint 0 mục 1)
**Requirement**: `AC-1` của EPIC

**ADR Governing Implementation**: N/A — decision log 2026-11-03 (ẩn bằng disabled, không xóa scene/code)
**ADR Decision Summary**: Trang `PageIds.Shop/Journey/Other` bị ẩn khỏi bottom tab + không điều hướng tới được; Home + Leaderboard giữ nguyên.
**ADR Version**: unversioned

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: không phá layout scene khác; thay đổi scene phải review được trong 1 commit

**Engine**: Unity 6000.3.11f1 | **Risk**: HIGH (Unity 6 — check `unity-reference`)
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/Modules/GameFlow/Scripts/Home/` — `OutGameManager.cs`, `PageManager.cs`, `BottomTabButton.cs`, `PageIds.cs` (nguồn list tab). Ưu tiên gate bằng collection "visible page ids" trong code GameFlow (data-driven, bật lại dễ) hơn là tắt GameObject thủ công trong scene.
- Test: asmdef `Games.Modules.GameFlow.Tests` (story 001 tạo) — assert danh sách tab hiển thị = {Home, Leaderboard}.
- Scene / prefab: `Assets/Scenes/Home.unity` + bottom tab bar (nếu gate bằng code thì không sửa scene).

## Acceptance Criteria

*From EPIC AC-1, scoped to this story:*

- [x] Home hiển thị đúng 2 tab (Play + Leaderboard); Shop/Journey/Other không thấy, không swipe tới được (`PageSwipeDrag/Input` không sang trang ẩn).
- [x] Screenshot `Docs/production/qa/evidence/story-002/01-home-two-tabs.png` xác nhận (user đã kiểm tra trực tiếp và nghiệm thu).
- [x] Bật lại 1 tab = sửa 1 chỗ duy nhất (danh sách visible).

## Implementation Notes

Tìm nơi build danh sách tab (nhiều khả năng `OutGameManager`/`PageManager` đọc scene nodes hoặc list trong `HomeEntry/`). Thêm filter visible-page-ids; tab ẩn không nhận click, không animate, không dot indicator. Analytics `BottomTabButton.cs:24–25` giữ nguyên (tab ẩn không fire).

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 001: module gate (Journey/Chest popup đã tắt từ install — tab ẩn là lớp UI độc lập).
- Story 003: nội dung tab Leaderboard.

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: UI
**Required evidence**: screenshot `Docs/production/qa/evidence/story-002/01-home-two-tabs.png` (Game view, Home sau khi chạy từ Loading).

**Evidence**: [x] Verified manually by user in Play mode (screenshot waived per user request)

## Completion Notes
**Completed**: 2026-11-04
**Criteria**: 3/3 passing
**Harness**: unity-harness all PASS (rules PASS, compile PASS, tests: Games.Modules.Ads.Tests 38/38, Games.Modules.BattlePass.Tests 367/367, Games.Modules.GameFlow.Tests 9/9)
**Run result**: OBSERVED - Verified manually by user in Play mode
**Deviations**: None
**Test Evidence**: Games.Modules.GameFlow.Tests (HomeTabsGateTests 9/9 passed); visual evidence verified directly by user
**Visual sign-off**: approved by user 2026-11-04
**Code Review**: unity-reviewer: passed. LP-CODE-REVIEW skipped (lean)
**Untested criteria**: none

## Dependencies

- Depends on: Story 001 (Complete) — để popup không chen vào ảnh chụp
- Unlocks: Story 004
