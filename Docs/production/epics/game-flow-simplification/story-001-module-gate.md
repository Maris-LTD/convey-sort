# Story 001: Tắt module liveops cũ bằng gate dữ liệu

> **Epic**: Đơn giản hóa luồng game (Sprint 0)
> **Status**: Complete
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: 1–2 ngày
> **Last Updated**: 2026-11-03
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` (mục "Sprint 0", quyết định user 2026-11-03)
**Requirement**: `AC-2` của EPIC (+ một phần AC-4)

**ADR Governing Implementation**: N/A — quyết định ghi trong `Docs/production/session-logs/decision-log.md` 2026-11-03
**ADR Decision Summary**: Tắt toàn bộ liveops cũ bằng flag OFF dạng dữ liệu trong `ModuleInstaller`, không xóa code/module
**ADR Version**: unversioned

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: rules harness — file ≤250 dòng, không `Debug.Log` mới, không LINQ trong hot path

**Engine**: Unity 6000.3.11f1 | **Risk**: HIGH (Unity 6 — check `unity-reference` trước khi dùng API lạ)
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/0 Projects/Scripts/Adapter/ModuleInstaller.cs` (Assembly-CSharp) — thêm gate: `static readonly HashSet<string> DisabledModules` hoặc đọc từ config asset; constructor khởi tạo module vẫn được nhưng `Install()` bỏ qua module disabled **trừ Leaderboard**.
- Test: `Assets/Modules/GameFlow/Tests/Editor/Games.Modules.GameFlow.Tests.asmdef` (MỚI — reference `Games.Modules.GameFlow` nếu logic gate chuyển vào module, hoặc test qua API static của Assembly-CSharp nếu giữ ở Adapter; ưu tiên chuyển gate list vào `Games.Modules.GameFlow` để test được). Sau khi tạo: `configure_harness.js --tests Games.Modules.Ads.Tests,Games.Modules.BattlePass.Tests,Games.Modules.GameFlow.Tests`.
- Data: danh sách module OFF nằm trong code config tĩnh (Sprint 0), chưa cần ScriptableObject.
- Scene / prefab: không đụng.

## Acceptance Criteria

*From EPIC AC-2, scoped to this story:*

- [ ] `ModuleInstaller` sau gate: chỉ WelcomeBack, MagicStreak, Journey, DailyBonus, Chest, BattlePass bị bỏ qua `Install()`; Leaderboard vẫn install (có EditMode test assert số module được install = 1 và đúng tên).
- [ ] Bật lại 1 module = sửa đúng 1 chỗ (danh sách gate), không sửa rải rác.
- [ ] `unity-harness tests` pass với asmdef test mới nằm trong `testAssemblies`.

## Implementation Notes

Gate là data-driven: một collection module-id/type bị disable; `Install()` lọc trước khi vòng lặp install. Giữ constructor an toàn ngay cả khi module bị skip (không side-effect khi chưa Install). Không xóa `using`, không xóa asset popup — chỉ dừng ở bước install (popup WelcomeBack/Chest không xuất hiện vì module không hook event).

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 002: ẩn tab UI Shop/Journey/Other (kể cả khi module đã tắt, tab vẫn render).
- Story 003: hành vi tab Leaderboard với dữ liệu mock.
- Story 004: regression luồng đầy đủ + smoke.

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: Integration
**Required evidence**: EditMode test `Games.Modules.GameFlow.Tests` passing trong `unity-harness tests` (hoặc playtest note `Docs/production/qa/evidence/story-001/playtest.md` nếu test asmdef bất khả — ghi rõ lý do).

**Evidence**: [ ] Not yet created

## Dependencies

- Depends on: None
- Unlocks: Story 002, 003

## Completion Notes
**Completed**: 2026-11-03
**Criteria**: 3/3 passing (không deferred)
**Harness**: unity-harness all PASS — rules 0 files, compile OK, tests 409/409 (Ads 38/38, BattlePass 367/367, GameFlow 4/4)
**Run result**: N/A - story không có surface quan sát được; popup/tab kiểm ở story 002/004
**Deviations**: (1) test assert gate-level thay vì ModuleInstaller.Install() (Assembly-CSharp không test được từ asmdef); (2) gate key dùng GetType().Name thay vì ModuleId; (3) danh sách key lặp ở gate + test — user chấp nhận khi đóng story
**Test Evidence**: Assets/Modules/GameFlow/Tests/Editor/LiveOpsModuleGateTests.cs — 4/4 pass, asmdef đã đăng ký testAssemblies
**Visual sign-off**: n/a (không phải Visual/Feel hay UI)
**Code Review**: reviewer độc lập tại game-dev — 0 BLOCKER, 5 MINOR (đã ghi ở Deviations); LP-CODE-REVIEW skipped (lean)
**Untested criteria**: none
**Closed over**: none
