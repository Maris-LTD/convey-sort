# Epic: Đơn giản hóa luồng game (Sprint 0)

> **Layer**: Feature
> **GDD**: none yet (scope từ `Docs/design/gdd/game-concept.md` mục "Sprint 0" — user chốt 2026-11-03)
> **Code area**: `Assets/Modules/GameFlow/` (Home tabs), `Assets/0 Projects/Scripts/Adapter/ModuleInstaller.cs`, `Assets/Scenes/Home.unity`
> **Status**: Complete
> **Stories**: 4 — see table

## Overview

Game chỉ còn một đường chơi phẳng: Home (Play) ↔ In-game. Tab Shop/Journey/Other ẩn bằng disabled node (giữ scene + code để bật lại sau), tab Leaderboard giữ làm placeholder mock. ModuleInstaller flag-off WelcomeBack, MagicStreak, Journey, DailyBonus, Chest, BattlePass; Leaderboard vẫn install. Không còn popup chặn luồng sau khi tắt WelcomeBack/Chest. Không đụng core loop, economy coin/life, level data, booster (giữ nguyên mốc Lv4/8/15/18).

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | (quyết định ghi trong decision log 2026-11-03; ADR hóa ở phase architecture nếu cần) | LOW |

## Requirements

| ID | Requirement | ADR coverage |
|----|-------------|--------------|
| AC-1 | Home chỉ hiển thị tab Home(Play) và Leaderboard; Shop/Journey/Other không truy cập được từ UI | n/a |
| AC-2 | `ModuleInstaller.Install()` không install 6 module liveops cũ (flag OFF dữ liệu-driven, không xóa code) | n/a |
| AC-3 | Leaderboard tab mở được, hiển thị placeholder mock, không crash khi không có backend | n/a |
| AC-4 | Luồng Home → Play → in-game → win/lose → Home không còn popup chặn (WelcomeBack, chest intro, journey nudge) | n/a |
| AC-5 | Core loop/economy/booster/level không thay đổi hành vi (regression qua EditMode test sẵn có của Ads/BattlePass không liên quan phải vẫn pass) | n/a |
| AC-6 | Smoke harness scene `Loading` pass, screenshot Home mới lưu evidence | n/a |

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- All acceptance criteria from the concept Sprint 0 section are verified.
- Logic/Integration stories có EditMode test (testAssemblies hiện: `Games.Modules.Ads.Tests`, `Games.Modules.BattlePass.Tests`; test cho GameFlow cần asmdef test riêng — story nào tạo thì đăng ký vào `testAssemblies`).
- Story UI có screenshot trong `Docs/production/qa/evidence/`.
- `unity-harness all` passes.
- Gap đã biết: GameFlow chưa có test assembly; GDD per-system chưa viết (epic này tách từ concept, không từ GDD).

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | [Tắt module liveops cũ bằng gate dữ liệu](story-001-module-gate.md) | Integration | **Complete** | N/A |
| 002 | [Ẩn tab Shop/Journey/Other trên Home](story-002-hide-tabs.md) | UI | **Complete** | N/A |
| 003 | [Leaderboard placeholder hoạt động offline](story-003-leaderboard-placeholder.md) | Logic | **Complete** | N/A |
| 004 | [Regression luồng phẳng Home↔In-game + smoke](story-004-flow-regression.md) | Integration | **Complete** | N/A |

## Next Step

`game-readiness game-flow-simplification/story-001` rồi `game-dev <story>` theo thứ tự 001→002→003→004 (mỗi story có Depends on).
