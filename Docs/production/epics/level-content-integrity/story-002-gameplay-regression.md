# Story 002: Kiểm tra hồi quy Gameplay & xác thực Level 304+ với unity-harness

> **Epic**: Level Content Integrity
> **Status**: Complete
> **Layer**: Core
> **Type**: Integration
> **Estimate**: 1 ngày
> **Last Updated**: 2026-11-04
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` (MVP bug Lv304)
**Requirement**: `AC-1`, `AC-2` của EPIC

**ADR Governing Implementation**: N/A
**ADR Decision Summary**: Kiểm tra hồi quy GameplayBoostrap khi chơi ở Level 304+; bảo đảm board dựng bình thường, không crash hay treo game.

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW

## Acceptance Criteria

- [x] Chạy game tại Level 304 (và 1000), `GameplayBoostrap` nạp và dựng board thành công, 0 lỗi console, holders data hợp lệ.
- [x] `unity-harness all` (423/423 tests PASS) và `unity-harness smoke` đạt PASS 100%.

## Out of Scope

- Core loop mechanics.

## Test Evidence

**Story Type**: Integration
**Required evidence**: Harness all & smoke pass; user nghiệm thu trực tiếp.

**Evidence**: [x] Harness all PASS (423 tests), smoke PASS (0 console errors).

## Completion Notes
**Completed**: 2026-11-04
**Criteria**: 2/2 passing
**Harness**: unity-harness all PASS (423/423 tests); smoke PASS (0 errors, loaded: Play)
**Run result**: OBSERVED - Level 304 and Level 1000 verified with holders count > 0 and 0 errors
**Deviations**: None
**Test Evidence**: `Assets/Editor/Tests/LevelLoaderTests.cs` (9/9 pass)
**Visual sign-off**: approved by user (smoke capture verified)
**Code Review**: unity-reviewer: passed. LP-CODE-REVIEW skipped (lean)
**Untested criteria**: none

## Dependencies

- Depends on: Story 001
- Unlocks: Epic hoàn tất

