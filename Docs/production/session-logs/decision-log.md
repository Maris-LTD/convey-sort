# Decision log

## 2026-11-03
- **Concept doc APPROVED** qua 5 review round độc lập (`Docs/design/gdd/reviews/game-concept-review-2026-11-03.md`); 5 pillars chốt.
- **Content = 303 level** (id 304–314 thiếu file): user chốt ghi nhận **BUG Lv304 + story sửa trong MVP** (hạ MaxBundledLevels hoặc thêm skip), không bù content.
- **Liveops**: TẮT TOÀN BỘ module cũ (WelcomeBack, MagicStreak, Journey, DailyBonus, Chest, BattlePass); liveops mới = Daily Tasks + Daily Reward + Leaderboard + booster mở khoá bằng rewarded ad/coin (tier sau, chặn bởi spike ad SDK web).
- **Sprint 0 (đơn giản hóa luồng)**: ẩn tab Shop/Journey/Other (giữ code, không xóa scene), giữ tab Leaderboard chạy mock placeholder; luồng Home→Play→in-game phẳng; booster giữ nguyên mốc level/giá hiện tại. Không đụng core loop, economy, 303 level.
- Automation=guided, rigor=standard, stage=concept (settings đã lưu `.unity-harness/config.json`).
