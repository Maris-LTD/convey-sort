using System;
using System.Collections.Generic;
using System.Linq;
using Amobear.Core;
using BallSort.Adapter;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using Electron.Eject;
using UnityEngine;
using AmoreData = global::GameData;   // GameData của Amobear (global) — tránh trùng namespace BallSort.GameData

namespace BallSort.Analytics.Amore
{
    /// <summary>
    /// Hệ log THỨ HAI (Amore / Amobear Core -> AppMetrica), ĐỘC LẬP hoàn toàn với log LiveOps:
    /// file này chỉ ĐỌC event trên EventBus rồi gọi API Amobear.Core — không sửa, không phụ thuộc
    /// bất kỳ dòng nào của hệ LiveOps.
    ///
    /// Chỉ log event có Status = 1 (sheet Event của file yêu cầu). Status = 0 (LoStart/LoMilestone/
    /// LoEnd) KHÔNG log. Profile Status = 1: level_max + level_display.
    ///
    /// Bản này wire nhóm LEVEL + Profile + counter cho bridge (bc_/bu_/but_, revive, block, time).
    /// </summary>
    public class AmoreAnalyticsAdapter : MonoBehaviour
    {
        private const string KeyLevelInProgress = "AMORE_LEVEL_IN_PROGRESS"; // phát hiện kill app giữa level

        // BallSort không có vòng loop level (chơi hết là hết), nên is_loop luôn 0.
        private const bool IsLoop = false;

        private readonly List<IDisposable> _subs = new();

        private int _level;
        private float _startRealtime;
        private bool _failLogged;   // chặn đếm trùng fail trong 1 lượt
        private bool _levelRunning;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            var go = new GameObject("AmoreAnalyticsAdapter");
            DontDestroyOnLoad(go);
            go.AddComponent<AmoreAnalyticsAdapter>();
        }

        private void Start()
        {
            AmoreSession.TouchOpenApp();
            AmoreCounters.Load();      // GameData của Amobear không persist -> tự nạp lại counter

            var bus = EventBusAdapter.Instance;
            _subs.Add(bus.SubscribeAsDisposable<TrackLevelStartedEvent>(OnLevelStart));
            _subs.Add(bus.SubscribeAsDisposable<TrackLevelCompletedEvent>(OnLevelComplete));
            _subs.Add(bus.SubscribeAsDisposable<GameLostEvent>(_ => LogFail(FailReason.Normal)));
            _subs.Add(bus.SubscribeAsDisposable<GameRetryEvent>(_ => LogFail(FailReason.Replay)));
            _subs.Add(bus.SubscribeAsDisposable<TrackLevelQuitEvent>(_ => LogFail(FailReason.BackToHome)));
            _subs.Add(bus.SubscribeAsDisposable<BoosterConsumedEvent>(OnBoosterUsed));
            _subs.Add(bus.SubscribeAsDisposable<ContinueGameEvent>(OnRevive));

            // Kill app giữa level ở phiên trước -> gửi LevelFail(ResetProcess) ở lần mở tiếp theo.
            if (PlayerPrefs.GetInt(KeyLevelInProgress, 0) == 1)
            {
                PlayerPrefs.SetInt(KeyLevelInProgress, 0);
                PlayerPrefs.Save();
                var resetCtx = AmoreContext.Current;
                AmoreDebug.Event("LevelFail", resetCtx,
                    ("fail_reason", FailReason.ResetProcess), ("note", "kill app giữa level phiên trước"));
                AnalyticManager.Instance?.LogLevelFail(resetCtx, 0, FailReason.ResetProcess,
                    0, 0, IsLoop, AmoreBoosterMap.UsedInLevel(),
                    AmoreData.reviveAdsUsedInLevel, AmoreData.reviveCoinUsedInLevel);
            }

            LogSetupDiagnostic();
        }

        /// <summary>
        /// Hai lỗi setup hay gặp đều biểu hiện là "im lặng không có event": (1) AnalyticManager
        /// prefab bị destroy khi rời scene Loading, (2) quên add AmbAdjust vào GameObject Services
        /// nên 3 event Adjust không có listener. In rõ ra Console để không phải đoán.
        /// </summary>
        private static void LogSetupDiagnostic()
        {
            var manager = AnalyticManager.Instance;
            if (manager != null) manager.IsDebug = AmoreDebug.Enabled;

            var ambAdjust = FindAnyObjectByType<AmbAdjust>() != null;

            AmoreDebug.Log("── Amore setup ──" +
                $"\n  AnalyticManager : {(manager != null ? "OK" : "NULL  -> kéo prefab AnalyticManager làm CON của GameObject 'Services' trong Loading.unity")}" +
                $"\n  AmbAdjust       : {(ambAdjust ? "OK" : "THIẾU -> Add Component AmbAdjust vào GameObject 'Services' trong Loading.unity")}" +
                $"\n  AppMetrica key  : xem AppMetricaActivator (log Amore đi vào app của key đó)" +
                $"\n  days_played={AmoreSession.DaysPlayed} firstOpenUtc={AmoreSession.FirstOpenUtc:u}");
        }

        private void OnDestroy()
        {
            foreach (var s in _subs) s.Dispose();
            _subs.Clear();
        }

        // ── LEVEL ─────────────────────────────────────────────────────────────

        private void OnLevelStart(TrackLevelStartedEvent e)
        {
            _level = e.Level;
            _startRealtime = Time.realtimeSinceStartup;
            _failLogged = false;
            _levelRunning = true;

            // Reset counter theo LƯỢT chơi (bu_1..4 + revive trong lượt).
            AmoreData.booster_1_UsedInLevel = 0;
            AmoreData.booster_2_UsedInLevel = 0;
            AmoreData.booster_3_UsedInLevel = 0;
            AmoreData.booster_4_UsedInLevel = 0;
            AmoreData.reviveAdsUsedInLevel = 0;
            AmoreData.reviveCoinUsedInLevel = 0;
            AmoreData.playIndex += 1;
            SnapshotBlocks();

            PlayerPrefs.SetInt(KeyLevelInProgress, 1);
            PlayerPrefs.Save();
            AmoreCounters.Save();

            // Profile Status=1: level_max + level_display.
            // level_max = level lớn nhất ĐÃ HOÀN THÀNH. UserData.Level là level đang chơi (bắt đầu
            // từ 1, ++ mỗi lần win) nên đã hoàn thành = Level - 1.
            var levelMax = Mathf.Max(0, MNV.UserData.Level - 1);
            AmoreDebug.Log($"Profile level_max={levelMax} level_display={MNV.UserData.Level}");
            AppMetricaProfile.LogProfile(levelMax, MNV.UserData.Level);
            AnalyticManager.Instance?.LogProfileLevel(MNV.UserData.Level, MNV.UserData.Level);

            // is_first: level này chưa fail lần nào (counter `failed` chỉ reset khi qua level).
            var isFirst = AmoreData.failed == 0;
            var bc = AmoreBoosterMap.Counts();
            var infinity = MNV.UserData.IsUnlimitedLife;
            var ctx = AmoreContext.Current;

            AmoreDebug.Event("LevelStart", ctx,
                ("is_life_infinity", infinity), ("is_loop", IsLoop), ("is_first", isFirst),
                ("bc_1..4", bc),
                ("coin_balance", MNV.UserData.Data.coin), ("life_balance", MNV.UserData.Data.life));
            AnalyticManager.Instance?.LogLevelStart(ctx, infinity, IsLoop, isFirst, bc,
                MNV.UserData.Data.coin, MNV.UserData.Data.life);
        }

        private void OnLevelComplete(TrackLevelCompletedEvent e)
        {
            if (!_levelRunning) return;
            _levelRunning = false;
            PlayerPrefs.SetInt(KeyLevelInProgress, 0);
            PlayerPrefs.Save();

            var timePlay = TimePlaySeconds();
            var coinReward = CoinReward(e.Type);
            AmoreData.timePlayLevel = timePlay;
            AmoreData.totalTimePlayInLevel += timePlay;   // API mới nhận GIÂY, không phải ms

            var but = AmoreBoosterMap.UsedUntilEndLevel();
            var bu = AmoreBoosterMap.UsedInLevel();

            var ctx = AmoreContext.Current;
            AmoreDebug.Event("LevelComplete", ctx,
                ("is_loop", IsLoop), ("but_1..4", but), ("bu_1..4", bu),
                ("revive_ads_total", AmoreData.reviveAdsUsedUntilEndLevel),
                ("revive_coin_total", AmoreData.reviveCoinUsedUntilInLevel),
                ("revive_ads", AmoreData.reviveAdsUsedInLevel),
                ("revive_coin", AmoreData.reviveCoinUsedInLevel),
                ("time_play", timePlay), ("total_time_play", AmoreData.totalTimePlayInLevel),
                ("level_attempt", AmoreData.failed + 1), ("coin_reward", coinReward));
            AnalyticManager.Instance?.LogLevelComplete(ctx, coinReward, (int)timePlay,
                (int)AmoreData.totalTimePlayInLevel, IsLoop, but, bu,
                AmoreData.reviveAdsUsedUntilEndLevel, AmoreData.reviveCoinUsedUntilInLevel,
                AmoreData.reviveAdsUsedInLevel, AmoreData.reviveCoinUsedInLevel,
                AmoreData.failed, AmoreData.failed + 1);

            // Qua level -> reset counter tích luỹ "đến khi hết level".
            AmoreData.booster_1_UsedUntilEndLevel = 0;
            AmoreData.booster_2_UsedUntilEndLevel = 0;
            AmoreData.booster_3_UsedUntilEndLevel = 0;
            AmoreData.booster_4_UsedUntilEndLevel = 0;
            AmoreData.reviveAdsUsedUntilEndLevel = 0;
            AmoreData.reviveCoinUsedUntilInLevel = 0;
            AmoreData.failed = 0;
            AmoreData.totalTimePlayInLevel = 0;
            AmoreCounters.Save();
        }

        private void LogFail(FailReason reason)
        {
            if (!_levelRunning || _failLogged) return;
            _failLogged = true;
            // Thua do hết chỗ (Normal) thì vẫn có thể revive -> coi như còn trong level.
            _levelRunning = reason == FailReason.Normal;

            if (reason != FailReason.Normal)
            {
                PlayerPrefs.SetInt(KeyLevelInProgress, 0);
                PlayerPrefs.Save();
            }

            var timePlay = TimePlaySeconds();
            AmoreData.timePlayLevel = timePlay;
            AmoreData.totalTimePlayInLevel += timePlay;
            AmoreData.failed += 1;
            SnapshotBlocks();

            var bu = AmoreBoosterMap.UsedInLevel();

            var ctx = AmoreContext.Current;
            AmoreDebug.Event("LevelFail", ctx,
                ("fail_reason", reason), ("is_loop", IsLoop), ("bu_1..4", bu),
                ("revive_ads", AmoreData.reviveAdsUsedInLevel),
                ("revive_coin", AmoreData.reviveCoinUsedInLevel),
                ("time_play", timePlay),
                ("object_total", AmoreData.totalBlockInLevel),
                ("object_unsolve", AmoreData.totalBlockUnsolveInLevel));
            // Tham số 5 tên là totalBlockResolve nhưng doc chỉ có object_total + object_unsolve
            // => truyền object_unsolve. Cần Amobear xác nhận lúc remote-check.
            AnalyticManager.Instance?.LogLevelFail(ctx, timePlay, reason,
                AmoreData.totalBlockInLevel, AmoreData.totalBlockUnsolveInLevel, IsLoop, bu,
                AmoreData.reviveAdsUsedInLevel, AmoreData.reviveCoinUsedInLevel);
            AmoreCounters.Save();
        }

        // ── Counter cho bridge (bu_/but_/revive) ──────────────────────────────

        private void OnBoosterUsed(BoosterConsumedEvent e)
        {
            switch (AmoreBoosterMap.IndexOf(e.type)) // index theo THỨ TỰ UNLOCK
            {
                case 0: AmoreData.booster_1_UsedInLevel++; AmoreData.booster_1_UsedUntilEndLevel++; break;
                case 1: AmoreData.booster_2_UsedInLevel++; AmoreData.booster_2_UsedUntilEndLevel++; break;
                case 2: AmoreData.booster_3_UsedInLevel++; AmoreData.booster_3_UsedUntilEndLevel++; break;
                case 3: AmoreData.booster_4_UsedInLevel++; AmoreData.booster_4_UsedUntilEndLevel++; break;
            }
            AmoreCounters.Save();
        }

        private void OnRevive(ContinueGameEvent e)
        {
            if (e.isReward)
            {
                AmoreData.reviveAdsUsedInLevel++;
                AmoreData.reviveAdsUsedUntilEndLevel++;
            }
            else
            {
                AmoreData.reviveCoinUsedInLevel++;
                AmoreData.reviveCoinUsedUntilInLevel++;
            }
            _failLogged = false;   // revive rồi chơi tiếp -> lần thua sau vẫn được log
            _levelRunning = true;
            AmoreCounters.Save();
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private long TimePlaySeconds() => (long)Mathf.Max(0f, Time.realtimeSinceStartup - _startRealtime);

        private static int CoinReward(BallSort.GameData.LevelType type)
        {
            var multiplier = type switch
            {
                BallSort.GameData.LevelType.Hard => GameConfigAdapter.HardMultiplier,
                BallSort.GameData.LevelType.SuperHard => GameConfigAdapter.SuperHardMultiplier,
                _ => 1,
            };
            return GameConfigAdapter.WinCoin * multiplier;
        }

        /// <summary>object_total / object_unsolve của ball-sort: tổng mover và số mover chưa vào ống hoàn thành.</summary>
        private static void SnapshotBlocks()
        {
            var holder = Eject.GetService<IHolderService>();
            if (holder == null) return;

            var total = holder.TotalMoversCount;
            var solved = holder.Holders.Where(h => h.IsCompleted).Sum(h => h.Movers.Count(m => m != null));
            AmoreData.totalBlockInLevel = total;
            AmoreData.totalBlockUnsolveInLevel = Mathf.Max(0, total - solved);
        }
    }
}
