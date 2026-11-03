---
name: project-overview
description: Ball-sort puzzle game (SheepSort) — concept, nền tảng WebGL, cốt lõi gameplay, level, tham chiếu
metadata:
  type: project
---

Ball-sort (repo "sheepsort"/convey-sort), folder `C:\Users\PC\CodingProgram\VCGames\ball-sort`.

- Genre: puzzle xếp bi màu vào ống (tube/ball sort), **dự án 3D**. Platform hiện tại: **WebGL** (di trú từ mobile 2026-11-02).
- Hook: kéo bi giữa các ống, xếp mỗi ống một màu để thắng level.
- 314 level nạp từ Resources qua `LevelLoader.cs`.
- Boosters trong `Assets/0 Projects/Scripts/Gameplay/Booster/`; các module monetization (Ads, Iap, Shop, BattlePass, Chest, DailyBonus...) đang chạy backend Mock sau khi gỡ SDK.
- Chưa có GDD/concept doc trong repo (không có folder `Docs/`); số liệu tuning chỉ tồn tại trong code.

**Why:** dự án game thương mại đang chuyển sang WebGL để phát hành trên web.
**How to apply:** mọi thay đổi gameplay/balance phải sửa trong code tuning và giữ nhất quán với module mock; tài liệu thiết kế nếu viết mới sẽ đặt ở `Docs/`. See [[tech-setup]], [[architecture]].
