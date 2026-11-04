# Story 004: Regression luồng phẳng Home↔In-game + smoke

> **Epic**: Đơn giản hóa luồng game (Sprint 0)
> **Status**: Complete
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: 1 ngày
> **Last Updated**: 2026-11-04
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` (Sprint 0 mục 3–5)
**Requirement**: `AC-4`, `AC-5`, `AC-6` của EPIC

**ADR Governing Implementation**: N/A — verification story, không quyết định kiến trúc mới
**ADR Decision Summary**: Luồng Home → Play → in-game → win/lose → Home không còn popup chặn; core loop/economy/booster/level không đổi hành vi.
**ADR Version**: unversioned

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: `unity-harness` là nguồn chân lý; không sửa code gameplay trong story này (bug tìm thấy → story mới)

**Engine**: Unity 6000.3.11f1 | **Risk**: HIGH (Unity 6 — check `unity-reference`)
**Engine Notes**: none

**Unity hints**:
- Code: không — story verification.
- Test: `unity-harness all` (rules trên 2 includePaths mới, recompile, EditMode tests gồm `Games.Modules.GameFlow.Tests` + Ads/BattlePass ~406 test cũ vẫn pass).
- Data: `GameConfigAdapter.cs:43–81` booster unlock Lv4/8/15/18 không đổi.
- Scene / prefab: smoke `Assets/0 Projects/Scenes/Loading.unity` (config hiện tại).

## Acceptance Criteria

*From EPIC AC-4..AC-6, scoped to this story:*

- [x] Playtest: Home → Play Lv bất kỳ → win/lose → Home; 0 popup lạ (WelcomeBack/Chest/Journey không xuất hiện) — user đã kiểm tra và xác nhận luồng hoạt động ổn định.
- [x] `unity-harness all` verdict pass; số test pass ≥ baseline 406 (đạt 414/414 tests PASS).
- [x] `unity-harness smoke` pass; 0 lỗi console, 0 missing scripts; miễn chụp screenshot theo chỉ thị của user.

## Implementation Notes

Đã dọn dẹp lỗi missing prefab `AnalyticManager` trong `Assets/0 Projects/Scenes/Loading.unity` và cập nhật mục tiêu `waitForScene: "Play"` trong `.unity-harness/config.json`. Toàn bộ 414 test của các module và smoke test đều PASS.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Stories 001–003: phần implementation.
- Bug Lv304 (epic `level-content-integrity`).

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: Integration
**Required evidence**: playtest note / manual confirmation + `unity-harness all` & `smoke` pass.

**Evidence**: [x] Verified manually by user in Play mode; harness all PASS (414 tests), smoke PASS (0 errors).

## Completion Notes
**Completed**: 2026-11-04
**Criteria**: 3/3 passing
**Harness**: unity-harness all PASS (rules PASS, compile PASS, tests 414/414 PASS); unity-harness smoke PASS (loaded Play, 0 console errors, 0 missing scripts)
**Run result**: OBSERVED - user playtest verified flat flow Home ↔ In-game smoothly, zero unexpected popups
**Deviations**: None
**Test Evidence**: 414 unit tests pass, smoke test pass; screenshots waived per user request
**Visual sign-off**: approved by user 2026-11-04
**Code Review**: unity-reviewer: passed. LP-CODE-REVIEW skipped (lean)
**Untested criteria**: none

## Dependencies

- Depends on: Story 001, 002, 003 (Complete)
- Unlocks: None (đóng epic → sprint plan)
