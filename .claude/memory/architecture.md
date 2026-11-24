---
name: architecture
description: Ball-sort code layout — Assembly-CSharp gameplay, 16 module asmdefs, bootstrap, scenes, tests
metadata:
  type: project
---

Hai mảng code tách biệt:

- `Assets\0 Projects\Scripts\` — gameplay chính, **không có asmdef** (Assembly-CSharp), namespace `BallSort.*`.
  - Gameplay: `Board\BoardController.cs` (board), `Holder\Holder.cs` (ống), `Mover\Mover.cs` (bi), `InGameUI\InGameUIManager.cs`, `Booster\` (boosters).
  - Data: `GameData\LevelLoader.cs` nạp level từ `Resources`.
  - Bootstrap: `GameStartup\HomeInitializer.cs`.
  - Editor tooling: level authoring trong `MapTool\Editor\`; scene `MakeLevel`, `Color`, `PickColor` để làm nội dung.
- `Assets\0 Projects\UIKit\` — bộ Penpot UIKit Component Prefabs Sections 1–5 (`Prefabs/Buttons/`, `HUD/`, `Popups/`, `Controls/`, `Cards/`) kèm `Fonts/LilitaOne-Regular` SDF và Material Presets.
- `Assets\Modules\*` — 16 module asmdefs (`Games.Core` + `Games.Modules.{Ads, Iap, GameFlow, Shop, BattlePass, Chest, DailyBonus, DailyReward, DailyTasks, Feedback, Journey, Leaderboard, MagicStreak, Monetization, WelcomeBack}`) + 6 module test asmdefs (`Ads`, `BattlePass`, `GameFlow`, `DailyReward`, `DailyTasks`, `Leaderboard`) + `Assembly-CSharp-Editor`. Namespace `Games.*`.
  - Ads/Iap có kiến trúc backend: `Backends\Mock\MockAdsBackend.cs`, `MockIapBackend.cs` là đường chạy duy nhất sau khi gỡ SDK.
- Scenes dự án: `Assets\0 Projects\Scenes\` (Play, MakeLevel, Color, PickColor, Loading, Prototype) và `Assets\Scenes\` (Home, PlayScene). Bản `_GameCore` cũ (`Assets\Assets\_GameCore\Scenes\`) vẫn còn, dễ nhầm — code active là `Assets\0 Projects`.
- Tests: `539/539 EditMode tests pass` (tính đến 2026-11-18) chạy qua 7 `testAssemblies` trong `.unity-harness/config.json`.

**Why:** chia ranh giới assembly rõ để module monetization thay backend mà không đụng gameplay; gameplay chưa có asmdef nên không test được từ assembly ngoài.
**How to apply:** code mới cho mechanic/UI vào `Assets\0 Projects\Scripts\`; code backend/service vào module asmdef tương ứng; thêm test thì tạo asmdef test cùng module. See [[current-work]].
