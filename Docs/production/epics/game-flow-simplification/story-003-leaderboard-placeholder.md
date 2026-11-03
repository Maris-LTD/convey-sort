# Story 003: Leaderboard placeholder hoạt động offline

> **Epic**: Đơn giản hóa luồng game (Sprint 0)
> **Status**: Ready
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 1 ngày
> **Last Updated**: —
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/design/gdd/game-concept.md` (Sprint 0 mục 2 — Leaderboard giữ làm mock placeholder)
**Requirement**: `AC-3` của EPIC

**ADR Governing Implementation**: N/A — decision log 2026-11-03 (backend thật ở tier Alpha)
**ADR Decision Summary**: Tab Leaderboard chạy với `LeaderboardModule` (asmdef `Games.Modules.Leaderboard`) ở chế độ local/mock; phải mở được, hiển thị danh sách rỗng hoặc placeholder, không crash khi không có backend.
**ADR Version**: unversioned

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: không gọi network thật từ placeholder; không sửa `IAdsBackend`/mock ads ở đây

**Engine**: Unity 6000.3.11f1 | **Risk**: HIGH (Unity 6 — check `unity-reference`)
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/Modules/Leaderboard/` — tìm service fetch điểm; đảm bảo path mock/local khi backend absent; `Assets/Modules/GameFlow/Scripts/Home/PageIds.cs` có `Leaderboard` page đã tồn tại.
- Test: `Games.Modules.GameFlow.Tests` (hoặc asmdef Leaderboard test nếu module đã có test folder) — EditMode: resolve `LeaderboardModule`, gọi trang dữ liệu, assert không null-throw, empty list render được.
- Data: placeholder entries (tên giả + điểm) nếu UI cần non-empty; cấu hình tĩnh.

## Acceptance Criteria

*From EPIC AC-3, scoped to this story:*

- [ ] Mở tab Leaderboard từ Home: UI render (rỗng hoặc placeholder), console 0 error (`Unity_GetConsoleLogs` sạch sau thao tác).
- [ ] EditMode test assert: fetch leaderboard khi backend offline trả fallback (empty/placeholder) không exception, không await treo (UniTask timeout).
- [ ] Không có request network thật nào được gửi ở trạng thái placeholder.

## Implementation Notes

Kiểm tra `LeaderboardModule` đang hook data source gì (GameFlow Config mock?). Nếu module vốn chờ backend SDK đã gỡ → chèn fallback local: danh sách rỗng + dòng "Sắp có". UI tab đọc qua service của module, không đọc SDK trực tiếp.

## Out of Scope

*Handled by neighbouring stories, do not implement here:*

- Story 002: tab hiển thị trong nav (story này lo nội dung khi mở).
- Tier Alpha: backend leaderboard web thật (chưa làm).

## QA Test Cases

*N/A — no qa-lead specs at this review mode; implement against the Acceptance Criteria above*

## Test Evidence

**Story Type**: Logic
**Required evidence**: `Assets/Modules/GameFlow/Tests/Editor/...LeaderboardFallbackTests.cs` (asmdef `Games.Modules.GameFlow.Tests`), passing trong `unity-harness tests`.

**Evidence**: [ ] Not yet created

## Dependencies

- Depends on: Story 001 (Complete) — Leaderboard là module duy nhất còn sống sau gate
- Unlocks: Story 004
