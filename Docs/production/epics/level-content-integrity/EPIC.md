# Epic: Level Content Integrity

> **Layer**: Core
> **GDD**: none yet (scope từ `Docs/design/gdd/game-concept.md`: bug Lv304 + hash-loop)
> **Code area**: `Assets/0 Projects/Scripts/GameData/LevelLoader.cs`, `Assets/0 Projects/Scripts/Gameplay/Boostrap/GameplayBoostrap.cs`, `Assets/0 Projects/Resources/Levels/`
> **Status**: Complete
> **Stories**: 2 — see table

## Overview

Sửa bug đã xác nhận: `MaxBundledLevels=314` khai trên 303 file thật (1–303); `ToPlayablePosition` không skip id thiếu nên Lv304+ trả null → `GameplayBoostrap` log lỗi, không dựng board (dead-end mềm). Người chơi thực tế tới Lv304 là kẹt. Epic đưa ranh giới content về đúng thực tế (hoặc thêm skip an toàn), giữ hash-loop >ranh giới sinh biến thể từ pool có file, và đo được bằng test.

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | hướng fix (hằng số vs skip logic) chọn ở story đầu tiên, ghi decision log | LOW |

## Requirements

| ID | Requirement | ADR coverage |
|----|-------------|--------------|
| AC-1 | Lv304 trở đi luôn dựng được board (không null-level) — hoặc giới hạn UI dừng ở 303 có thông báo | n/a |
| AC-2 | Hash-loop chỉ chọn id có file thật (pool 20–303 sau fix); id mồ côi 0/340–344/360/374 không được nạp làm level thường | n/a |
| AC-3 | EditMode test: `ToPlayablePosition` mọi index 1..1000 trả id load != null | n/a |
| AC-4 | Quyết định mở (không chặn): phục hồi band Chained 340–343 hay bỏ — trỏ về Open Question #2 concept doc | n/a |

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- AC-1..AC-3 verified; test nằm trong asmdef đăng ký `testAssemblies`.
- `unity-harness all` passes.
- Gap: GDD level-data chưa viết; LevelBalance re-shuffle chưa xét tương tác (nhắc trong story).

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | [Sửa ranh giới MaxBundledLevels và cơ chế lặp level an toàn trong LevelLoader](story-001-fix-level-bounds.md) | Logic | **Complete** | N/A |
| 002 | [Kiểm tra hồi quy Gameplay & xác thực Level 304+ với unity-harness](story-002-gameplay-regression.md) | Integration | **Complete** | N/A |

## Next Step

`game-dev Docs/production/epics/level-content-integrity/story-001-fix-level-bounds.md`
