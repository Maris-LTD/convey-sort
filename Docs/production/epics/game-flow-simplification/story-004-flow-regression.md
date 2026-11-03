# Story 004: Regression luồng phẳng Home↔In-game + smoke

> **Epic**: Đơn giản hóa luồng game (Sprint 0)
> **Status**: Ready
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: 1 ngày
> **Last Updated**: —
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

- [ ] Playtest 2 round: Home → Play Lv bất kỳ → win (debug AutoWin) → Home → Play → lose (AutoLose) → continue popup hiện đúng (mock ad/coin) → Home; **0 popup lạ** (WelcomeBack/Chest/Journey không xuất hiện).
- [ ] `unity-harness all` verdict pass; số test pass ≥ baseline 406 + test mới.
- [ ] Screenshot `Docs/production/qa/evidence/story-004/01-ingame-normal.png` + `02-home-after-win.png`; playtest note `Docs/production/qa/evidence/story-004/playtest.md`.

## Implementation Notes

Dùng `unity-capture` (Play mode, force win/lose, chụp Game view). Ghi lại mọi lỗi console gặp (kể cả warning cũ ngoài phạm vi) vào playtest note — phát hiện bug mới thì tạo story mới, không sửa ở đây.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Stories 001–003: phần implementation.
- Bug Lv304 (epic `level-content-integrity`).

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: Integration
**Required evidence**: playtest note `Docs/production/qa/evidence/story-004/playtest.md` + `unity-harness all` pass log.

**Evidence**: [ ] Not yet created

## Dependencies

- Depends on: Story 001, 002, 003 (Complete)
- Unlocks: None (đóng epic → sprint plan)
