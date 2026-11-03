# Daily Task List — Tối ưu hiệu năng WebGL

Tạo 2026-11-03. Goal (studio config): 60fps · ≤100 draw calls · ≤1024MB · load <10s cold · không threads.
Quy tắc: mỗi ngày kết thúc bằng **số đo**, không phải cảm nhận. Measurement ghi kèm lệnh/thiết bị. Band đo chuẩn: **Lv1 / Lv150 / Lv300** (60s each).

## Ngày 0 — Baseline (bắt buộc trước mọi tối ưu)
- [ ] Scripted build WebGL + ghi build size (nén gzip/brotli, số raw + số sau CDN nếu có).
- [ ] Frame Debugger: max draw call 3 band (chụp screenshot lưu `Docs/production/qa/evidence/perf/`).
- [ ] Profiler in-browser: fps trung bình + p95 frame time, GC alloc/frame.
- [ ] Memory: total heap 3 band; check WebGL memory 1024MB cap (`ProjectSettings` hiện 32→2048MB cap — chốt lại mức đúng doc).
- [ ] Write baseline report `Docs/production/qa/perf-baseline-<date>.md` (bảng: metric | Lv1 | Lv150 | Lv300 | budget | pass/fail).

## Ngày 1 — Load time
- [ ] Đo cold request → input được trên build thật (bấm đồng hồ + Performance tab).
- [ ] Audit Resources folder: 303 level gzip + font + audio nạp đồng bộ lúc boot → cắt còn cần cho Home.
- [ ] Thử chia scene Loading: preload Home trước, PlayScene async khi chạm Play.

## Ngày 2 — Draw calls
- [ ] Statistics window + Frame Debugger: group draws theo nguyên nhân (material, atlas, shadow, post).
- [ ] Static/dynamic batching audit: tube mesh variants cùng material chưa? 12 màu bi = 12 material hay 1 atlas+UV?
- [ ] Texture atlas cho HUD/UI (currently nhiều sprite separate?).
- [ ] Re-measure 3 band, cập nhật bảng baseline.

## Ngày 3 — Post-processing & shadows (nghi phạm số 1 của web casual)
- [ ] Liệt kê `PostProcessingManager` effects đang bật; tắt từng cái, đo delta fps/draw call.
- [ ] Shadow: on/off/quality theo band — web nên baked-no-shadows.
- [ ] Camera stack (top-UI camera + gameplay): mỗi camera = thêm set pass; gộp được không?

## Ngày 4 — CPU & GC
- [ ] Profiler timeline Lv300 (band nặng): tìm spike khi bi vào ống / ống hoàn thành (Instantiate/Destroy per ball?).
- [ ] DOTween: số tween đang chạy đồng thời, completion allocations.
- [ ] UniTask: audit async paths alloc (grep `.ToUniTask` trong loop).
- [ ] Object pool: MoverViewPool/HolderViewPool đã pool hết chưa (ball 200+/level).

## Ngày 5 — Memory
- [ ] Memory Profiler snapshot Home vs Lv300 in-game: texture/audio/mesh breakdown.
- [ ] Audio: clip load type (Streaming vs Decompress on Load) cho web.
- [ ] Level data: `LevelLoader` decompress gzip→JSON per level — cached hay re-parse mỗi lần?
- [ ] Đối chiếu 1024MB, list top-10 consumers.

## Ngày 6 — Tích hợp Sprint 0 + regression
- [ ] Sau khi tab/module bị ẩn: đo lại (WelcomeBack/Chest UI tắt có giảm draw call + memory không — thường có).
- [ ] `unity-harness all` pass; smoke scene Loading screenshot evidence.
- [ ] Chạy lại toàn bộ bảng đo 3 band, so baseline.

## Ngày 7 — Báo cáo & follow-up
- [ ] Report cuối: metric → budget → còn fail gì → list story tối ưu tiếp theo (đưa vào epic `webgl-build-budget` qua `game-tasks`).
- [ ] Ghi quyết định vào decision log (vd: "tắt bloom", "gộp atlas").

## Definition of "xong 1 ngày"
Bảng baseline cập nhật + evidence folder có screenshot mới + decision log có dòng (nếu có thay đổi). Không có số = chưa xong.
