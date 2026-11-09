# Epic: Tối ưu Luồng Ads & Bổ sung Placements Mới

> **Layer**: Feature
> **GDD**: none yet
> **Code area**: `Assets/Modules/Ads/`, `Assets/Modules/GameFlow/`, `Assets/Modules/DailyReward/`, `Assets/Modules/DailyTasks/`, `Assets/0 Projects/`
> **Status**: Complete
> **Stories**: 5 — see table

## Overview

Tinh chỉnh toàn diện hệ thống quảng cáo của game:
1. **Chuẩn hoá Interstitial Ads**: Dời điểm Interstitial `LoseLevel` sang sau khi người chơi thực sự từ chối hồi sinh (Give Up) tại `LosePopup` (không chèn trước Rewarded `PlayOnContinue`), loại bỏ hoàn toàn Interstitial `ResumeLevel` giữa trận khi unpause từ Settings để tuân thủ natural breaks theo chuẩn Web Portal (Poki/CrazyGames) và tôn trọng trải nghiệm người chơi.
2. **Mở rộng Rewarded Ads Outgame & LiveOps**: Bổ sung tính năng nhận x2 quà điểm danh hàng ngày (`DailyRewardDouble`), nhiệm vụ xem ad nhận điểm hoạt động trong `DailyTasks`, và hệ thống Rương quà bay lơ lửng trên màn hình chính (`Floating Ad Chest`) xem ad nhận thưởng coin/booster ngẫu nhiên.

## Governing ADRs

| ADR | Decision summary | Engine risk |
|-----|------------------|-------------|
| none yet | Giữ nguyên kiến trúc port/adapter của `Games.Modules.Ads` (`IGameAds`), kiểm thử trước bằng `MockAdsBackend` trên WebGL | LOW |

## Requirements

| ID | Requirement | ADR coverage |
|----|-------------|--------------|
| AC-1 | Loại bỏ `ResumeLevel` interstitial, dời `LoseLevel` interstitial từ `NoMovesPopup` về hành động Give Up của `LosePopup` | n/a |
| AC-2 | `DailyRewardPopup` có nút Claim x2 qua Rewarded Ad, cấp đúng gấp đôi phần thưởng ngày hiện tại | n/a |
| AC-3 | `DailyTasks` hỗ trợ loại nhiệm vụ `WatchAd`, tự động cập nhật tiến độ khi người chơi xem bất kỳ Rewarded Ad nào | n/a |
| AC-4 | Hệ thống Rương quà bay trên Home: quản lý giới hạn ngày (3–5 lần/ngày), cooldown, cấp quà ngẫu nhiên và hiển thị UI floating đẹp mắt | n/a |

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | Sửa thời điểm Interstitial LoseLevel & loại bỏ ResumeLevel | Logic | Complete | N/A |
| 002 | Nhận gấp đôi quà điểm danh hàng ngày qua Rewarded Ad | UI | Complete | N/A |
| 003 | Nhiệm vụ xem quảng cáo trong Daily Tasks | Logic | Complete | N/A |
| 004 | Logic & Quản lý Rương quà bay xem Ad trên màn hình chính | Logic | Complete | N/A |
| 005 | Giao diện & Hiệu ứng Rương quà bay trên Home | UI | Complete | N/A |

## Definition of Done

This epic is complete when:
- Toàn bộ 5 stories được implement, review và nghiệm thu đóng bằng `game-done`.
- Luồng game Ingame không còn bị ngắt bởi `ResumeLevel` ad, người chơi thua chỉ thấy Interstitial khi từ chối hồi sinh.
- Các tính năng Rewarded Ads mới (Daily Reward x2, Daily Tasks, Floating Ad Chest) hoạt động trơn tru trên `MockAdsBackend` và test EditMode passed.
- `unity-harness all` passes.

## Next Step

Bắt đầu triển khai từ story đầu tiên: `game-dev Docs/production/epics/ads-flow-and-placements/story-001-fix-lose-level-and-remove-resume-interstitial.md`.
