# Epic: Tinh gọn UI & Logic Leaderboard (Nation & Global)

> **Layer**: Feature / Presentation
> **GDD**: none yet
> **Code area**: `Assets/Modules/Leaderboard/`, `Assets/0 Projects/Scenes/Home.unity`
> **Status**: Complete
> **Stories**: 3 stories (3/3 Complete) — see table

## Overview

Tinh gọn toàn bộ hệ thống Bảng xếp hạng (Leaderboard) cho Ball Sort:
- Cấu trúc hiển thị gồm 1 ScrollView duy nhất hiển thị danh sách thứ hạng (không tách riêng khu vực Top 1-2-3).
- 2 sub-tab chuyển đổi: **Nation** (Quốc gia của người chơi) và **Global** (Toàn cầu).
- Nhận diện quốc gia tự động dựa trên ngôn ngữ hệ điều hành (`Application.systemLanguage`) lưu vào profile, thiết kế module sẵn sàng để mở rộng cho phép người chơi đổi quốc gia sau này.
- Điểm số xếp hạng tính trực tiếp theo số Level đã vượt qua (`levels completed`).
- Vị trí người chơi: Hiển thị dòng người chơi nổi bật trong danh sách; có thanh chỉ số trôi nổi (floating row) ở top/bottom khi người chơi cuộn ra ngoài màn hình và tự động ẩn khi dòng người chơi hiển thị trong viewport.
- Loại bỏ hoàn toàn các logic cồng kềnh thừa thãi: Season rewards / quà tặng tuần, Season intro, mô phỏng bot phức tạp, popup chờ tìm đối thủ (`FindOpponentPopup`).

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | Tinh gọn Leaderboard: 1 ScrollView, 2 tab Nation/Global, điểm theo level, floating player row, loại bỏ quà tặng | LOW |

## Requirements

| ID | Requirement | ADR coverage |
|---|---|---|
| AC-1 | Logic Leaderboard tinh gọn: quản lý 2 danh sách Nation & Global, điểm theo số level đã vượt qua, bot offline sinh ngẫu nhiên theo phân tầng, phát hiện quốc gia theo hệ điều hành, bỏ toàn bộ luồng quà tặng tuần/mùa | n/a |
| AC-2 | UI Leaderboard 1 ScrollView duy nhất: 2 tab Nation/Global chuyển đổi mượt mà, ScrollView danh sách cuộn mượt (Rank, Cờ quốc gia, Avatar, Tên, Level), item người chơi được highlight | n/a |
| AC-3 | Floating Player Row: Thanh hiển thị vị trí người chơi ở Top (nếu rank cao hơn viewport) hoặc Bottom (nếu rank thấp hơn viewport), tự động ẩn khi dòng người chơi đang nằm trong viewport | n/a |

## Definition of Done

This epic is complete when:
- All stories are implemented, reviewed and closed with `game-done`.
- UI Leaderboard hoạt động mượt mà, chuyển 2 tab tức thì, cuộn mượt, hiển thị đúng cờ/quốc gia/level.
- `unity-harness all` passes (100% compile + EditMode tests).

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | [Logic & Service Leaderboard Tinh gọn (Nation & Global)](story-001-streamlined-leaderboard-logic.md) | Logic | Complete | N/A |
| 002 | [UI Leaderboard 1 ScrollView & 2 Sub-Tabs Nation/Global](story-002-single-scrollview-ui-two-tabs.md) | UI | Complete | N/A |
| 003 | [Floating Player Row (Top/Bottom Sticky Indicator)](story-003-floating-player-row.md) | UI | Complete | N/A |

## Next Step

Epic hoàn tất. Chuyển sang Epic tiếp theo: `ingame-ui-redesign` hoặc `gameflow-popups-redesign`.
