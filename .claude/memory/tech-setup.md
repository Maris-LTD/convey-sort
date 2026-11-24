---
name: tech-setup
description: Ball-sort tooling — Unity 6000.3.11f1, packages chính, harness config, git remote, memory location
metadata:
  type: project
---

- Engine **6000.3.11f1** (commit `be928782` 2026-11-03 chốt về 3.11 theo Editor đang mở; trước đó repo ghi 6000.3.16f1).
- Packages: URP 17.3.0, Input System 1.19.0, uGUI 2.0.0 + TextMeshPro, Addressables 2.9.1, UniTask 2.5.11, UIEffect/UIParticle (Coffee), Timeline, test-framework 1.6.0, Newtonsoft JSON, MCP for Unity. DOTween là asset trong `Assets\Plugins\Demigiant` (không phải package).
- SDK mobile (AppLovin MAX, Adjust, Firebase, Facebook, Google Play, Xsolla, Amobear, LiveOps) đã gỡ khỏi manifest trong commit di trú WebGL `d4198e67` (2026-11-02); còn rác sót — xem [[current-work]].
- `.unity-harness/config.json`: language vi; testAssemblies `Games.Modules.Ads.Tests`, `Games.Modules.BattlePass.Tests`, `Games.Modules.GameFlow.Tests`, `Games.Modules.DailyReward.Tests`, `Games.Modules.DailyTasks.Tests`, `Games.Modules.Leaderboard.Tests`, `Assembly-CSharp-Editor`; rules maxLines 250, noComments, noDebugLog, compareTag, includePaths `Assets/0 Projects/Scripts/` + `Assets/Modules/` (thu hẹp 2026-11-03); smoke scene `Assets/0 Projects/Scenes/Loading.unity`, runInBackground true; stopGate: rules+compile bật, tests tắt.
- Studio settings đã chốt (2026-11-03): rigor=standard (reviewMode lean), automation=guided, stage=concept, unityVersion 6000.3.11f1, renderPipeline URP, inputSystem new, targetPlatforms webgl, 60 fps, drawCallBudget 100, memoryBudgetMb 1024 (dự án 3D trên web).
- WebGL settings: memory 32→2048 MB cap, threads off, decompression fallback off, defined symbol `DOTWEEN`. Chưa có build script/output WebGL nào trong repo.
- Git: branch làm việc `develop`, remote `github.com:Maris-LTD/convey-sort.git`; agent đã push được (2026-11-03). Commit rule: không dòng AI attribution.
- Project memory nằm trong repo tại `.claude/memory/` (gitignore đã chừa folder này).

**Why:** các sự kiện này tốn thời gian dò lại (đặc biệt phiên bản Editor và danh sách SDK đã gỡ).
**How to apply:** đọc khi làm việc với package, harness verify, build WebGL, hoặc trước khi tưởng một SDK vẫn còn. See [[project-overview]], [[architecture]].
