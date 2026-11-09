Created At: 2026-11-09T22:34:28+07:00
Completed At: 2026-11-09T23:18:00+07:00
# Story 002: UI Leaderboard 1 ScrollView & 2 Sub-Tabs Nation/Global

> **Epic**: Tinh gọn UI & Logic Leaderboard (Nation & Global)
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-09
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/outgame-ui-leaderboard/EPIC.md`
**Requirement**: `AC-2`

**ADR Governing Implementation**: N/A — Tái cấu trúc giao diện prefab Leaderboard
**ADR Decision Summary**: N/A
**ADR Version**: N/A

**Control Manifest Rules (this layer)**:
- Required: none (no control manifest)
- Forbidden: none
- Guardrails: none

**Engine**: Unity 6000.3.11f1 | **Risk**: LOW
**Engine Notes**: none

**Unity hints**:
- Code: `Assets/Modules/Leaderboard/Scripts/UI/`
- Scene / prefab: `Assets/Modules/Leaderboard/Prefabs/Leaderboard.prefab`, `leaderboardItem.prefab`
- Data: Sprites cờ quốc gia, avatar icons

## Acceptance Criteria

- [x] Giao diện Leaderboard có 2 nút tab chọn: **Nation** và **Global** ở phía trên danh sách; click chuyển đổi tab tức thì, cập nhật trạng thái visual của tab đang active.
- [x] Bảng xếp hạng sử dụng **1 ScrollView duy nhất** hiển thị danh sách thứ hạng; không chia vùng Top 1-2-3 tách biệt bên ngoài ScrollView.
- [x] Item xếp hạng (`leaderboardItem`) hiển thị đầy đủ, rõ ràng: Rank (#1, #2, #3 có màu hoặc icon huy hiệu nổi bật), Cờ quốc gia, Avatar, Tên người chơi/bot, và Số Level đã vượt qua.
- [x] Dòng của chính người chơi (Player Item) trong danh sách được làm nổi bật trực quan (khung viền sáng, màu nền khác biệt) để dễ dàng nhận biết khi cuộn qua.

## Implementation Notes

- Tái cấu trúc lại prefab `Leaderboard.prefab`: bỏ các GameObject container chứa top 1-2-3 riêng biệt (nếu có), nối trực tiếp ScrollRect tới toàn bộ danh sách item.
- Tạo component quản lý 2 tab hoặc dùng ToggleGroup chuẩn uGUI để đổi giữa Nation và Global.
- Bind dữ liệu danh sách vào `LoopLeaderboard` hoặc ScrollRect tái sử dụng item mượt mà.

## Out of Scope

- Story 001: Backend service & logic ranking offline.
- Story 003: Floating player row ở Top/Bottom khi người chơi nằm ngoài viewport.

## QA Test Cases

- **AC-1** (UI): 2 Tab chuyển đổi Nation / Global
  - Setup: Mở game vào màn hình Home, click chọn tab Leaderboard ở bottom navigation.
  - Verify: Thấy 2 nút tab Nation và Global. Bấm tab Nation danh sách cập nhật cờ quốc gia người chơi; bấm tab Global danh sách cập nhật cờ quốc tế.
  - Pass condition: Tab active đổi màu nổi bật, danh sách rebind đúng dữ liệu ngay lập tức.

- **AC-2** (UI): 1 ScrollView duy nhất không tách top 1-2-3
  - Setup: Xem cấu trúc màn hình Leaderboard trên Game View.
  - Verify: Toàn bộ danh sách từ Top 1 đến cuối cùng nằm trọn vẹn trong một ScrollView có thể cuộn liền mạch.
  - Pass condition: Không có vùng top 1-2-3 cố định riêng biệt chiếm chỗ; scroll mượt mà từ #1 xuống dưới.

## Test Evidence

**Story Type**: UI
**Required evidence**: a screenshot of each screen touched, `Docs/production/qa/evidence/outgame-ui-leaderboard/02-leaderboard-page.png`

**Evidence**: [x] `Docs/production/qa/evidence/outgame-ui-leaderboard/02-leaderboard-page.png`

## Dependencies

- Depends on: Story 001 must be Complete
- Unlocks: Story 003
