---
name: architecture
description: Ball-sort code layout — Assembly-CSharp gameplay, 16 module asmdefs, bootstrap, scenes, tests
metadata:
  type: project
---

Hai mảng code tách biệt:

- `Assets\0 Projects\Scripts\` — gameplay chính, **không có asmdef** (Assembly-CSharp), namespace `BallSort.*`.
  - Gameplay: `Board\BoardController.cs` (board), `Holder\Holder.cs` (ống), `Mover\Mover.cs` (bi), `InGameUI\InGameUIManager.cs`, `Booster\` (boosters).
  - Data: `GameData\LevelLoader.cs` nạp 314 level từ `Resources`.
  - Bootstrap: `GameStartup\HomeInitializer.cs`.
  - Editor tooling: level authoring trong `MapTool\Editor\`; scene `MakeLevel`, `Color`, `PickColor` để làm nội dung.
- `Assets\Modules\*` — 15 asmdef `Games.Core` + `Games.Modules.{Ads, Iap, GameFlow, Shop, BattlePass, Chest, DailyBonus, DailyReward, Feedback, Journey, Leaderboard, MagicStreak, Monetization, WelcomeBack}` + 4 asmdef test (Ads, BattlePass, GameFlow, DailyReward). Namespace `Games.*`.
  - Ads/Iap có kiến trúc backend: `Backends\Mock\MockAdsBackend.cs`, `MockIapBackend.cs` là đường chạy duy nhất sau khi gỡ SDK.
- Scenes dự án: `Assets\0 Projects\Scenes\` (Play, MakeLevel, Color, PickColor, Loading, Prototype) và `Assets\Scenes\` (Home, PlayScene). Bản `_GameCore` cũ (`Assets\Assets\_GameCore\Scenes\`) vẫn còn, dễ nhầm — code active là `Assets\0 Projects`.
- Tests: EditMode NUnit ở `Assets\Modules\{Ads,BattlePass,GameFlow}\Tests\Editor\` (~406 test pass tính đến 2026-11-02); `DailyReward\Tests\Editor\` mới có asmdef, chưa có test. Gameplay Assembly-CSharp chưa có test assembly.

**Why:** chia ranh giới assembly rõ để module monetization thay backend mà không đụng gameplay; gameplay chưa có asmdef nên không test được từ assembly ngoài.
**How to apply:** code mới cho mechanic/UI vào `Assets\0 Projects\Scripts\`; code backend/service vào module asmdef tương ứng; thêm test thì tạo asmdef test cùng module. See [[current-work]].
