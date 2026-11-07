---
name: current-work
description: Ball-sort status 2026-11-03 — concept APPROVED (303 level, bug Lv304), SDK leftovers, bước next game-systems
metadata:
  type: project
---

Status 2026-11-03: dự án đã di trú sang **WebGL** và gỡ SDK bên thứ ba (commit `d4198e67`), nền harness đã init (`8379c206`), ProjectVersion chốt 6000.3.11f1 (`be928782`, đã push lên `develop`). Compile sạch, Editor ready.

Studio pipeline: **đã onboard 2026-11-03** — rigor=standard, automation=guided, stage=concept, setup đã ghi. **Concept doc APPROVED (5 rounds): `Docs/design/gdd/game-concept.md`** — 5 pillars; MVP = WebGL đo được (Lv1/150/300) cho **303 level** + story sửa **bug Lv304** (id 304–314 thiếu file, `LevelLoader` không skip → dead-end mềm). Review: `Docs/design/gdd/reviews/game-concept-review-2026-11-03.md`. **QUYẾT ĐỊNH LIVEOPS (user 2026-11-03)**: TẮT TOÀN BỘ module liveops cũ; liveops mới = **Daily Tasks + Daily Reward + Leaderboard + booster mở khoá bằng rewarded ad/coin** (chưa có code; Leaderboard cần backend).

## Sprint 0 — ĐƠN GIẢN HÓA LUỒNG (HOÀN THÀNH 2026-11-04)
1. Ẩn tab Shop/Journey/Other (`PageIds.cs`), giữ Home(Play) + Leaderboard (mock placeholder); ẩn bằng disabled, không xóa scene/code. [Hoàn thành Story 002 ngày 2026-11-04 qua HomeTabsGate + HomeTabsGateTests]
2. `ModuleInstaller.cs:10–16` flag-off WelcomeBack/MagicStreak/Journey/DailyBonus/Chest/BattlePass; giữ Leaderboard. [Hoàn thành Story 001]
3. Luồng phẳng Home→Play→in-game→Home, hết popup chặn. [Hoàn thành Story 004]
4. Tab Leaderboard hoạt động offline không backend. [Hoàn thành Story 003]
5. Booster giữ nguyên mốc Lv4/8/15/18 + giá coin/ad (`GameConfigAdapter.cs:43–81`).
6. Không đụng core loop/economy/303 level.
Trạng thái: Epic `game-flow-simplification` đã COMPLETE (4/4 stories). Epic `level-content-integrity` đã COMPLETE (2/2 stories: sửa bug Lv304 + 9/9 unit tests pass). Đã tạo 7 Epics mới theo chỉ thị user (2026-11-04): home-navigation-settings, booster-streamlining, outgame-ui-leaderboard, ingame-ui-redesign, gameflow-popups-redesign, daily-reward-system, daily-tasks-system. Sẵn sàng bóc tách stories cho Epic đầu tiên: home-navigation-settings.

2026-11-07: Scaffold module **DailyReward** tại `Assets\Modules\DailyReward\` (asmdef `Games.Modules.DailyReward`, module + save owner, `DailyRewardConfig` SO, `DailyRewardSaveData`, ids, test asmdef, README), đã thêm vào `ModuleInstaller.cs`; `Install/Uninstall` đang rỗng chờ code logic/UI.

Known gaps / việc tồn:
- Rác SDK cũ còn trong repo: `.csproj` stale ở root (AdjustSdk, Firebase, Xsolla, MaxSdk, Amobear, Google.Play...), `Assets\Firebase\`, `Assets\Editor\DisableBitcode.cs` (namespace Facebook.Unity), `BallSortKeyStore.keystore`, `Tools\upload-crashlytics-symbols.ps1`.
- Asset config cũ còn trong `Assets\Resources` (AdConfig, IAP catalog) — module Mock đang dùng hay cần dọn?
- Chưa có build script/output WebGL; chưa verify game chạy thực tế trên WebGL build.
- Gameplay (Assembly-CSharp) chưa có test assembly.
- Chưa có GDD per-system (concept doc đã có và Approved); số liệu tuning chủ yếu nằm trong code/RemoteConfig mock — ScriptableObject hóa là việc phase architecture.

Verification tricks learned: harness smoke chạy scene `Loading` với `runInBackground: true`, không cần Editor focus.

User preferences:
- Project language: vi.
- QA & Verification: User tự nghiệm thu trực tiếp trên Editor / Play mode; miễn chụp ảnh evidence; agent chỉ báo cáo kết quả cuối cùng và danh sách thay đổi.

**How to apply:** update file này mỗi khi milestone xong hoặc user feedback. Related: [[architecture]], [[tech-setup]].
