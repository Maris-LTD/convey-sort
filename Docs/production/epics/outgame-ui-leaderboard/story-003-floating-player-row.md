# Story 003: Floating Player Row (Top/Bottom Sticky Indicator)

> **Epic**: Tinh gọn UI & Logic Leaderboard (Nation & Global)
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: 1-2 days
> **Last Updated**: 2026-11-09
> **Manifest Version**: N/A (no control manifest)

## Context

**Design source**: `Docs/production/epics/outgame-ui-leaderboard/EPIC.md`
**Requirement**: `AC-3`

**ADR Governing Implementation**: N/A — Thanh chỉ thị vị trí trôi nổi khi scroll ngoài viewport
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
- Scene / prefab: `Assets/Modules/Leaderboard/Prefabs/Leaderboard.prefab`
- Viewport / ScrollRect calculations

## Acceptance Criteria

- [x] Khi item của người chơi nằm phía trên khung nhìn hiện tại (viewport) của ScrollView: tự động hiển thị thanh Floating Player Row ở cạnh trên (Top).
- [x] Khi item của người chơi nằm phía dưới khung nhìn hiện tại của ScrollView: tự động hiển thị thanh Floating Player Row ở cạnh dưới (Bottom).
- [x] Khi item của người chơi đang nằm trọn vẹn hoặc một phần trong khung nhìn (viewport) của ScrollView: tự động ẩn cả hai thanh Floating Row (Top và Bottom).
- [x] Thanh Floating Row hiển thị đầy đủ thông tin của người chơi: Thứ hạng (Rank), Avatar, Cờ quốc gia, Tên và Số Level đã vượt; khi click vào thanh này, ScrollView tự động cuộn (scroll) mượt mà đưa item của người chơi vào giữa khung nhìn.

## Implementation Notes

- Lắng nghe sự kiện `onValueChanged` của `ScrollRect` (hoặc cập nhật trong `LoopLeaderboard` scroll callback).
- Tính toán tọa độ Y tương đối giữa Item của người chơi và Viewport Rect:
  - Nếu `Item.Y > Viewport.Top` -> bật Top Floating Row, tắt Bottom Floating Row.
  - Nếu `Item.Y < Viewport.Bottom` -> bật Bottom Floating Row, tắt Top Floating Row.
  - Nếu nằm trong khoảng `[Viewport.Bottom, Viewport.Top]` -> ẩn cả hai.
- Khi người chơi bấm vào Floating Bar, thực hiện tween scroll (hoặc đặt normalizedPosition) để cuộn tới item của người chơi.

## Out of Scope

- Story 001: Logic & Service Leaderboard offline.
- Story 002: Bố cục 1 ScrollView và 2 tab Nation/Global.

## QA Test Cases

- **AC-1** (UI): Floating Bar ẩn hiện chính xác theo vị trí cuộn
  - Setup: Mở tab Leaderboard trong Play mode, danh sách tải xong, người chơi có rank #15.
  - Verify:
    1. Khi đang ở đỉnh danh sách (Top 1–5): thanh Bottom Floating Bar hiển thị rank #15 ở đáy.
    2. Cuộn xuống đến khi item #15 xuất hiện trên màn hình: cả hai thanh Top và Bottom đều ẩn đi.
    3. Cuộn sâu tiếp xuống dưới (Top 25–30): thanh Top Floating Bar xuất hiện ở cạnh trên hiển thị rank #15.
  - Pass condition: Các thanh ghim chỉ thị xuất hiện đúng vị trí và ẩn khi người chơi visible.

- **AC-2** (UI): Click Floating Bar tự cuộn về dòng người chơi
  - Setup: Đang cuộn ở vị trí xa khiến Top hoặc Bottom Floating Bar hiển thị.
  - Verify: Click vào thanh Floating Bar.
  - Pass condition: ScrollView tự cuộn mượt mà đưa dòng người chơi vào vùng nhìn thấy.

## Test Evidence

**Story Type**: UI
**Required evidence**: a screenshot of each screen touched, `Docs/production/qa/evidence/outgame-ui-leaderboard/03-floating-player-row.png`

**Evidence**: [x] `Docs/production/qa/evidence/outgame-ui-leaderboard/03-floating-player-row.png`

## Dependencies

- Depends on: Story 002 must be Complete
- Unlocks: None (Epic hoàn tất khi Story 003 hoàn thành)
