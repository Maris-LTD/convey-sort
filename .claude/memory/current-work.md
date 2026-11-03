---
name: current-work
description: Ball-sort status 2026-11-03 — WebGL migration xong, SDK leftovers, studio chưa onboard, bước tiếp theo
metadata:
  type: project
---

Status 2026-11-03: dự án đã di trú sang **WebGL** và gỡ SDK bên thứ ba (commit `d4198e67`), nền harness đã init (`8379c206`), ProjectVersion chốt 6000.3.11f1 (`be928782`, đã push lên `develop`). Compile sạch, Editor ready.

Studio pipeline: **đã onboard 2026-11-03** — rigor=standard, automation=guided, stage=concept, setup đã ghi. **Concept doc bản nháp viết ngược từ code: `Docs/design/gdd/game-concept.md` (Status Draft)** — 5 pillars chốt với user, MVP = WebGL ổn định cho 314 level, Full Vision 2–3 tháng team 1–2. Bước tiếp theo: `game-design-review` trên concept → `game-systems`.

Known gaps / việc tồn:
- Rác SDK cũ còn trong repo: `.csproj` stale ở root (AdjustSdk, Firebase, Xsolla, MaxSdk, Amobear, Google.Play...), `Assets\Firebase\`, `Assets\Editor\DisableBitcode.cs` (namespace Facebook.Unity), `BallSortKeyStore.keystore`, `Tools\upload-crashlytics-symbols.ps1`.
- Asset config cũ còn trong `Assets\Resources` (AdConfig, IAP catalog) — module Mock đang dùng hay cần dọn?
- Chưa có build script/output WebGL; chưa verify game chạy thực tế trên WebGL build.
- Gameplay (Assembly-CSharp) chưa có test assembly.
- Không có GDD/concept doc; số liệu tuning chỉ nằm trong code.

Verification tricks learned: harness smoke chạy scene `Loading` với `runInBackground: true`, không cần Editor focus.

User preferences: chưa ghi nhận gì thêm (project language: vi).

**How to apply:** update file này mỗi khi milestone xong hoặc user feedback. Related: [[architecture]], [[tech-setup]].
