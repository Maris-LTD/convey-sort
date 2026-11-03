---
name: current-work
description: Ball-sort status 2026-11-03 — concept APPROVED (303 level, bug Lv304), SDK leftovers, bước next game-systems
metadata:
  type: project
---

Status 2026-11-03: dự án đã di trú sang **WebGL** và gỡ SDK bên thứ ba (commit `d4198e67`), nền harness đã init (`8379c206`), ProjectVersion chốt 6000.3.11f1 (`be928782`, đã push lên `develop`). Compile sạch, Editor ready.

Studio pipeline: **đã onboard 2026-11-03** — rigor=standard, automation=guided, stage=concept, setup đã ghi. **Concept doc: `Docs/design/gdd/game-concept.md`** — 5 pillars; MVP = WebGL đo được (Lv1/150/300) cho **303 level** + story sửa **bug Lv304** (id 304–314 thiếu file, `LevelLoader` không skip → dead-end mềm). Review: `Docs/design/gdd/reviews/game-concept-review-2026-11-03.md`. ** QUYẾT ĐỊNH LIVEOPS 2026-11-03 (user)**: TẮT TOÀN BỘ module liveops cũ; làm mới **Daily Tasks + Daily Reward + Leaderboard + booster mở khoá bằng rewarded ad/coin** (chưa có trong code; Leaderboard cần backend). Bước tiếp theo: `game-systems` — CHẶN bởi spike ad SDK web (Poki/CrazyGames).

Known gaps / việc tồn:
- Rác SDK cũ còn trong repo: `.csproj` stale ở root (AdjustSdk, Firebase, Xsolla, MaxSdk, Amobear, Google.Play...), `Assets\Firebase\`, `Assets\Editor\DisableBitcode.cs` (namespace Facebook.Unity), `BallSortKeyStore.keystore`, `Tools\upload-crashlytics-symbols.ps1`.
- Asset config cũ còn trong `Assets\Resources` (AdConfig, IAP catalog) — module Mock đang dùng hay cần dọn?
- Chưa có build script/output WebGL; chưa verify game chạy thực tế trên WebGL build.
- Gameplay (Assembly-CSharp) chưa có test assembly.
- Chưa có GDD per-system (concept doc đã có và Approved); số liệu tuning chủ yếu nằm trong code/RemoteConfig mock — ScriptableObject hóa là việc phase architecture.

Verification tricks learned: harness smoke chạy scene `Loading` với `runInBackground: true`, không cần Editor focus.

User preferences: chưa ghi nhận gì thêm (project language: vi).

**How to apply:** update file này mỗi khi milestone xong hoặc user feedback. Related: [[architecture]], [[tech-setup]].
