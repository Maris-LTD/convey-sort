---
name: current-work
description: Ball-sort status 2026-11-24 — 9/13 epics (31/31 stories) Complete, Penpot UIKit & ingame-ui-redesign xong (539/539 EditMode tests pass) trên nhánh develop
metadata:
  type: project
---

Status 2026-11-24 (mốc hoàn thành gần nhất 2026-11-18, commit `9ecf4ce8` trên nhánh `develop`):
- **Bộ Penpot UIKit Component Prefabs (Sections 1–5):** Đã chuẩn hóa tại `Assets/0 Projects/UIKit/Prefabs/` (`Buttons/`, `HUD/`, `Popups/`, `Controls/`, `Cards/`), kèm `LilitaOne-Regular` SDF + Material Presets outline/shadow và các nested prefab (`Button_Icon_Plus`, `Control_Toggle`, `HUD_Avatar_Frame`, `Level_Node`, `Progress_Loading_Bar`, v.v.).
- **Epic `ingame-ui-redesign` đã COMPLETE (3/3 stories):**
  - Story 001: Nối `Button_Icon_Settings.prefab` & Level Pill vào `InGameCanvas.prefab`.
  - Story 002: Nối UIKit `Booster_Button` vào `BoosterButton.prefab` & `BoosterButtonView.cs`.
  - Story 003: Kiểm chứng `SafeArea/Top/Bottom` trong `InGameCanvas.prefab` trên 3 độ phân giải (`1080×2340`, `1080×1920`, `1536×2048`).
- `unity-harness all`: PASS (539/539 EditMode tests pass).

Nền tảng: dự án đã di trú sang **WebGL**, gỡ SDK bên thứ ba, harness đã init, ProjectVersion chốt `6000.3.11f1`. Compile sạch, Editor ready.

Studio pipeline (đã onboard: `rigor=standard`, `automation=guided`, `stage=concept`, **9/13 epics — 31/31 stories Complete**):
- `game-flow-simplification` (4/4 Complete)
- `level-content-integrity` (2/2 Complete)
- `home-navigation-settings` (2/2 Complete)
- `booster-streamlining` (3/3 Complete)
- `daily-reward-system` (5/5 Complete)
- `daily-tasks-system` (4/4 Complete)
- `outgame-ui-leaderboard` (3/3 Complete)
- `ads-flow-and-placements` (5/5 Complete — bỏ interstitial `ResumeLevel`, dời `LoseLevel` sang Give Up, x2 DailyReward, DailyTasks ad quest, Floating Ad Chest)
- `ingame-ui-redesign` (3/3 Complete)

4 epic còn lại chưa chia story:
1. `gameflow-popups-redesign` (Ready — bước tiếp theo theo checkpoint `Docs/production/session-state/active.md`: chạy `game-tasks Docs/production/epics/gameflow-popups-redesign/EPIC.md`)
2. `outgame-ui-redesign` (Ready — reskin Outgame & LiveOps theo Penpot UIKit)
3. `webgl-build-budget` (Ready — hậu kỳ)
4. `rewarded-ads-web` (Blocked — chờ chốt ad provider)

User preferences:
- Project language: vi.
- QA & Verification: User tự nghiệm thu trực tiếp trên Editor / Play mode; miễn chụp ảnh evidence; agent chỉ báo cáo kết quả cuối cùng và danh sách thay đổi.

**Why:** Tránh các phiên làm việc sau đọc nhầm tiến độ cũ hoặc làm trùng lại các epic/UIKit đã hoàn thành.
**How to apply:** Đọc trạng thái pipeline và checkpoint `Docs/production/session-state/active.md` trước khi chia story hoặc nhận nhiệm vụ mới; cập nhật file này sau mỗi cột mốc hoặc thay đổi phạm vi.
