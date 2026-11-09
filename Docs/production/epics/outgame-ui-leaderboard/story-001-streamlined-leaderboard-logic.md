# Story 001: Logic & Service Leaderboard Tinh gọn (Nation & Global)

> **Epic**: Tinh gọn UI & Logic Leaderboard (Nation & Global)
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-09
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/outgame-ui-leaderboard/EPIC.md`
**Requirement**: `AC-1`

**ADR Governing Implementation**: N/A — Tinh giản nội bộ module Leaderboard, không thay đổi kiến trúc tổng thể
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: none

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/Modules/Leaderboard/Scripts/` (Games.Modules.Leaderboard)
- Test: `Assets/Modules/Leaderboard/Tests/Editor/LeaderboardServiceTests.cs` (Games.Modules.Leaderboard.Tests)
- Data: Local storage / Module save data

## Acceptance Criteria

- [x] Hệ thống hỗ trợ 2 danh mục bảng xếp hạng riêng biệt: `Nation` (danh sách người chơi cùng quốc gia) và `Global` (danh sách xếp hạng toàn cầu).
- [x] Tự động phát hiện quốc gia của người chơi dựa trên `Application.systemLanguage` (mặc định gắn mã cờ/quốc gia tương ứng) và lưu vào Profile/Leaderboard Save, hỗ trợ mở rộng để người chơi chọn/đổi quốc gia sau.
- [x] Điểm số xếp hạng tính trực tiếp theo số Level đã vượt qua (`levels completed` / level hiện tại của người chơi); khi hoàn thành level (`LevelCompletedEvent`), thứ hạng và điểm số của người chơi được cập nhật ngay lập tức.
- [x] Sinh danh sách đối thủ (Bots mock) phân tầng điểm số tự nhiên xung quanh tiến độ của người chơi; danh sách Nation gồm các bot cùng quốc gia với người chơi, danh sách Global gồm các bot từ nhiều quốc gia.
- [x] Loại bỏ hoàn toàn các luồng cũ không cần thiết: Season intro, quà tặng tuần/mùa (`WeeklyRewardClaimer`, `SeasonReward`), popup delay tìm đối thủ (`FindOpponentPopup`).

## Implementation Notes

- Tinh giản `LeaderboardService` và `LocalLeaderboardRepository` thành service gọn gàng cung cấp dữ liệu cho 2 tab qua enum hoặc tham số `LeaderboardScope { Nation, Global }`.
- Khi người chơi thắng level qua `LevelCompletedEvent`, gọi cập nhật điểm `LeaderboardScore.SetScore(completedLevelCount)` và đồng bộ thứ hạng.
- Quốc gia lưu dạng ISO code hoặc enum (ví dụ `VN`, `US`, `JP`...), có helper map từ `SystemLanguage` sang cờ/quốc gia.

## Out of Scope

- Story 002: Layout UI 1 ScrollView duy nhất và 2 nút bấm chuyển tab Nation / Global.
- Story 003: Hiển thị dòng Floating Player Row ở cạnh trên/dưới khi cuộn ra ngoài viewport.

## QA Test Cases

- **AC-1**: Tự động phát hiện quốc gia & khởi tạo danh sách Nation/Global
  - Given: Người chơi mới cài đặt game với ngôn ngữ hệ điều hành tiếng Việt
  - When: Khởi tạo module Leaderboard
  - Then: Quốc gia người chơi được gán là VN; dữ liệu tab Nation chứa các bot cờ VN, tab Global chứa bot đa quốc gia.
  - Edge cases: Ngôn ngữ không xác định fallback về quốc gia mặc định (US/Global).

- **AC-2**: Cập nhật điểm và rank sau khi hoàn thành level
  - Given: Người chơi đang ở Level 5 (đã vượt 4 level)
  - When: Người chơi vượt Level 5 và `LevelCompletedEvent` được kích hoạt
  - Then: Điểm leaderboard của người chơi cập nhật lên 5 và thứ hạng trong cả 2 danh sách Nation/Global được tính toán lại chính xác.

- **AC-3**: Bỏ quà tặng và delay
  - Given: Bảng xếp hạng được tải
  - When: Người chơi mở tab Leaderboard
  - Then: Dữ liệu trả về tức thì mà không qua delay 1.2s hay popup claim phần thưởng mùa cũ.

## Test Evidence

**Story Type**: Logic
**Required evidence**: `Assets/Modules/Leaderboard/Tests/Editor/LeaderboardServiceTests.cs`, passing in `unity-harness tests`

**Evidence**: [x] PASS: Assets/Modules/Leaderboard/Tests/Editor/LeaderboardServiceTests.cs (8/8 tests pass in unity-harness tests)

## Dependencies

- Depends on: None
- Unlocks: Story 002
