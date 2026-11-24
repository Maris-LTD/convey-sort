---
name: current-work
description: Ball-sort status 2026-11-24 — 11/13 epics (40/40 stories) Complete, hoàn thành toàn bộ redesign UI (Ingame, Outgame, GameFlow Popups) theo Penpot UIKit trên nhánh develop
metadata:
  type: project
---

Status 2026-11-24 (mốc hoàn thành gần nhất):
- **Bộ Penpot UIKit Component Prefabs (Sections 1–5):** Chuẩn hóa tại `Assets/0 Projects/UIKit/Prefabs/` (`Buttons/`, `HUD/`, `Popups/`, `Controls/`, `Cards/`) kèm `LilitaOne-Regular` SDF + Material Presets.
- **Epic `ingame-ui-redesign` COMPLETE (3/3 stories):** Top bar, Booster bar và kiểm chứng đa độ phân giải trên `InGameCanvas.prefab` & `BoosterButton.prefab`.
- **Epic `outgame-ui-redesign` COMPLETE (5/5 stories):** Nối UIKit vào `LoadingPopup.prefab`, `HomePage.prefab`, `MainLevel.prefab`, `BottomMenu.prefab`, `OutGameManager.prefab`, `Settings.prefab`, `InfoPopup.prefab`, `EditInfoPopup.prefab`, `Leaderboard.prefab`, `DailyRewardPopup.prefab`, `DailyTasksPopup.prefab`.
- **Epic `gameflow-popups-redesign` COMPLETE (4/4 stories):** Nối UIKit vào `NewWinPopup.prefab`, `WinPopup.prefab`, `NewFeaturePopup.prefab`, `NoMovesPopup.prefab`, `LosePopup.prefab`, `ConfirmFailPopup.prefab`, `RetryPopup.prefab`, `HoldOn.prefab`, `InGameSettings.prefab`, `QuitPopup.prefab`, `MoreLives.prefab`, `AdsConfirmPopup.prefab`, `RewardPopup.prefab`.
- `unity-harness`: rules & compile PASS; `GameFlow.Tests` 19/19, `Ads.Tests` 38/38, `Leaderboard.Tests` 15/15, `DailyReward.Tests` 28/28, `DailyTasks.Tests` 24/24 PASS (4 pre-existing failures trong `Assembly-CSharp-Editor`: `RemainingBoostersIntegrationTests`).

Nền tảng: dự án đã di trú sang **WebGL**, gỡ SDK bên thứ ba, harness đã init, ProjectVersion chốt `6000.3.11f1`. Compile sạch, Editor ready.

Studio pipeline (`rigor=standard`, `automation=guided`, `stage=concept`, **11/13 epics — 40/40 stories Complete**):
- `game-flow-simplification` (4/4 Complete)
- `level-content-integrity` (2/2 Complete)
- `home-navigation-settings` (2/2 Complete)
- `booster-streamlining` (3/3 Complete)
- `daily-reward-system` (5/5 Complete)
- `daily-tasks-system` (4/4 Complete)
- `outgame-ui-leaderboard` (3/3 Complete)
- `ads-flow-and-placements` (5/5 Complete)
- `ingame-ui-redesign` (3/3 Complete)
- `outgame-ui-redesign` (5/5 Complete)
- `gameflow-popups-redesign` (4/4 Complete)

2 epic còn lại chưa chia story:
1. `webgl-build-budget` (Ready — hậu kỳ, bước tiếp theo theo checkpoint `Docs/production/session-state/active.md`)
2. `rewarded-ads-web` (Blocked — chờ chốt ad provider)

User preferences:
- Project language: vi.
- QA & Verification: User tự nghiệm thu trực tiếp trên Editor / Play mode; miễn chụp ảnh evidence; agent chỉ báo cáo kết quả cuối cùng và danh sách thay đổi.

**Why:** Tránh các phiên làm việc sau đọc nhầm tiến độ cũ hoặc làm trùng lại các epic/UIKit đã hoàn thành.
**How to apply:** Đọc trạng thái pipeline và checkpoint `Docs/production/session-state/active.md` trước khi chia story hoặc nhận nhiệm vụ mới; cập nhật file này sau mỗi cột mốc hoặc thay đổi phạm vi.
