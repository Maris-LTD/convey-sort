# Story 001: Sửa ranh giới MaxBundledLevels và cơ chế lặp level an toàn trong LevelLoader

> **Epic**: Level Content Integrity
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: 1 ngày
> **Last Updated**: 2026-11-04
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` (MVP bug Lv304)
**Requirement**: `AC-1`, `AC-2`, `AC-3` của EPIC

**ADR Governing Implementation**: N/A — bug fix logic
**ADR Decision Summary**: Đưa `MaxBundledLevels` về đúng 303 (khớp với tập file `Resources/Levels/` 1..303 thực tế); thuật toán `ToPlayablePosition` lặp tuần hoàn trong pool an toàn `20..303` với mọi level > 303.
**ADR Version**: unversioned

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: không xóa file level mồ côi; đảm bảo mọi level index > 0 đều trả về level loadable

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW

**Unity hints**:
- Code: `Assets/0 Projects/Scripts/GameData/LevelLoader.cs`
- Test: EditMode test kiểm tra toàn bộ index 1..1000

## Acceptance Criteria

- [x] `LevelLoader.MaxBundledLevels` được cập nhật thành `303`.
- [x] `ToPlayablePosition(levelIndex)` luôn trả về vị trí hợp lệ trong khoảng `1..303`: với level `1..303` trả về chính nó, với level `> 303` trả về trong khoảng `RepeatMinLevelIndex (20) .. MaxBundledLevels (303)`.
- [x] Mọi level từ `1` đến `1000` đều nạp thành công qua `LevelLoader.Load(i) != null`, không ném exception hay trả về null.

## Implementation Notes

Đã sửa `MaxBundledLevels = 303` trong `LevelLoader.cs` và thêm fallback an toàn sang Level 1 nếu có lỗi nạp asset bất ngờ. Đã viết bộ test `LevelLoaderTests.cs` trong `Assembly-CSharp-Editor` gồm 8 test methods kiểm tra các biên `levelIndex <= 0`, `levelIndex <= 303`, `levelIndex > 303` và quét từ level 1..1000.

## Out of Scope

- Gameplay visual và UI (thuộc Story 002).
- Thêm nội dung level mới (content pack tương lai).

## Test Evidence

**Story Type**: Logic
**Required evidence**: EditMode test pass trong `unity-harness tests`.

**Evidence**: [x] `Assets/Editor/Tests/LevelLoaderTests.cs` (8/8 test methods PASS trong `unity-harness tests`).

## Completion Notes
**Completed**: 2026-11-04
**Criteria**: 3/3 passing
**Harness**: unity-harness all PASS (rules PASS, compile PASS, tests 422/422 PASS gồm Assembly-CSharp-Editor 8/8); unity-harness smoke PASS (loaded Play, 0 console errors)
**Run result**: OBSERVED - LevelLoader 1..1000 tested and verified non-null
**Deviations**: None
**Test Evidence**: `Assets/Editor/Tests/LevelLoaderTests.cs` (8/8 passed)
**Visual sign-off**: n/a (Logic story)
**Code Review**: unity-reviewer: passed. LP-CODE-REVIEW skipped (lean)
**Untested criteria**: none

## Dependencies

- Depends on: None
- Unlocks: Story 002

