# Review — game-concept — 2026-11-03 — Verdict: APPROVED (final, round 5)
> Round 1: NEEDS REVISION (3 blockers) · Round 2: NEEDS REVISION (1 new blocker: claim "hash-loop skip an toàn" trái code) · Round 3: **APPROVED** — mọi blocker đã sửa, 2 RECOMMENDED cuối đã áp. Document hash round 3: c8ac472250663c8a0e812d3043cf81204f8ce814 (+ sửa nhỏ sau review, chưa hash lại).
> BUG ghi nhận có chủ đích: id 304–314 thiếu file, LevelLoader không skip → dead-end Lv304 — user chốt "ghi bug + story sửa" 2026-11-03; file mồ côi 340–344 (Chained), 360, 374 + hard-variants đưa vào Open Question.

# Review — game-concept — 2026-11-03 — Verdict: APPROVED (round 5, final)
Document hash cuối: b77bc51afcd9717f28d19b19ee58ded473f70499 (Status: Approved trong header doc)
> Round 5: APPROVED — a/b/c/d đều Yes; 2 RECOMMENDED cuối (chú thích DailyBonus ở Session-Level, trỏ venue hash-loop về OQ#4) đã áp. Scope signal S.

> Round 4 (doc hash ed90c9f9, sau 2 fix round 3): **NEEDS REVISION** — 1 blocker mới: MVP#4 "liveops không phù hợp" phụ thuộc danh sách chưa chốt trong khi OQ ghi "không chặn". **Đã giải quyết bằng quyết định user 2026-11-03**: TẮT TOÀN BỘ liveops cũ (flag OFF trong ModuleInstaller); liveops MỚI = Daily Tasks + Daily Reward + Leaderboard + booster mở khoá bằng rewarded ad/coin. 6 RECOMMENDED đã áp: 0.txt vào danh sách mồ côi; Chained chỉ 340–343; speed 7.0–8.0; MVP#1 nêu Lv1/Lv150/Lv300 + định nghĩa load/fps đo được; Pillar 3 mở rộng "mọi trạng thái không chơi tiếp được" (phủ bug Lv304); thêm market risk tên SheepSort/羊了个羊; memory sync 303 + hook chạm-thả.

## Lịch sử round 1 (giữ nguyên findings bên dưới)
Document: Docs/design/gdd/game-concept.md (git hash-object a38c83ec2bb4dc36ccdf5712f78b295eceea94f6)
Registry: Docs/design/registry/entities.yaml (absent)
Scope signal: M
Specialists: none (lean review; reviewer là sub-agent độc lập, không kế thừa phiên viết doc)
Blocking items: 3 | Recommended: 5
Prior verdict resolved: First review
Summary: Đủ 8/8 section REQUIRED và 5 advisory. Nội dung viết ngược từ code nhưng sai số liệu thực tế: content chỉ có file level 1–303 (doc khai 314), bản đồ mechanic theo level sai mốc và "13 mechanics" over-claim (Chained có 0 level), Core Loop mô tả auto-capture không rõ cơ chế. Sau khi xác nhận với user: chốt 303, auto-capture là cơ chế thật (HolderReceiveScanner + MoverReceptionValidator).
Findings:
- [BLOCKING] Core Identity/MVP/Tiers: "314 level" không khớp file thật (1–303; 304–314 thiếu) — ĐÃ SỬA: chốt 303 (user 2026-11-03), ghi rõ id ảo + hash-loop bỏ qua an toàn
- [BLOCKING] MDA/Content: mốc mechanic sai (Hidden/Locked ~Lv50...) và 13 mechanics over-claim — ĐÃ SỬA: mốc đo được (Hidden Lv5, SameColor Lv20, GlassRoom Lv30, Locked Lv60, Frozen Lv110, Camouflage Lv290), 12 + Chained ngủ
- [BLOCKING] Core Loop: "chờ auto nếu ống đang nhận đúng màu" không có cơ chế rõ — ĐÃ SỬA: auto-capture xác nhận qua HolderReceiveScanner.cs + MoverReceptionValidator.CanReceive; viết lại Core Hook/Loop/Mechanics
- [RECOMMENDED] Session Length 10–30 (Core Identity) vs 30–120 (Session-Level) — ĐÃ SỬA: thống nhất 10–30
- [RECOMMENDED] Scope Risks "reskin 1 band → Small" mâu thuẫn Vertical Slice — ĐÃ SỬA
- [RECOMMENDED] MVP #1 "đo được bằng harness" chưa định nghĩa cách đo — ĐÃ SỬA: Frame Debugger/Profiler/build size + ghi harness chưa có tool
- [RECOMMENDED] Pillar không quyết chọn ad SDK — ĐÃ SỬA: Open Questions đánh dấu CHẶN game-systems + owner từng OQ
- [RECOMMENDED] Số nhỏ: 1557 script (→~1.800 cs, 493 thuộc 0 Projects), Lv9 6 màu (→7), "Play vẽ lại khi LevelsReady" (flag hard-code true, LevelSessionAdapter.cs:47) — ĐÃ SỬA
