---
name: project-overview
description: Ball-sort puzzle game (SheepSort) — concept, nền tảng WebGL, cốt lõi gameplay, level, tham chiếu
metadata:
  type: project
---

Ball-sort (repo "sheepsort"/convey-sort), folder `C:\Users\PC\CodingProgram\VCGames\ball-sort`.

- Genre: puzzle xếp bi màu vào ống (tube/ball sort), **dự án 3D**. Platform hiện tại: **WebGL** (di trú từ mobile 2026-11-02).
- Hook: **chạm bi đỉnh ống** → bi rơi xuống road chạy theo spline → **tự nhảy vào ống đủ điều kiện đầu tiên** (màu/ổ/chìa khớp) — không kéo-thả, không chạm đích.
- 303 level đóng gói thực tế (file 1–303; bug dead-end Lv304 do thiếu file 304–314 đã xử lý trong epic `level-content-integrity`).
- Boosters trong `Assets/0 Projects/Scripts/Gameplay/Booster/` (Undo/Shuffle/AddSlot/Remove Color). **Liveops mobile (DailyBonus, MagicStreak, Journey, Chest, BattlePass, Leaderboard, WelcomeBack...) TẮT TOÀN BỘ theo quyết định user 2026-11-03**; các hệ thống liveops/booster/ads mới (`Daily Tasks`, `Daily Reward`, `Leaderboard`, `booster-streamlining`, `ads-flow-and-placements`) đã được triển khai trên nền mock backend.
- Concept doc: `Docs/design/gdd/game-concept.md` (tiếng Việt, Draft 2026-11-03, viết ngược từ code) — pillars, MVP (WebGL ổn định 314 level), Full Vision 2–3 tháng team 1–2. Số liệu tuning chỉ tồn tại trong code, doc phải cập nhật theo khi code đổi.

**Why:** dự án game thương mại đang chuyển sang WebGL để phát hành trên web.
**How to apply:** mọi thay đổi gameplay/balance phải sửa trong code tuning và giữ nhất quán với module mock; tài liệu thiết kế nếu viết mới sẽ đặt ở `Docs/`. See [[tech-setup]], [[architecture]].
