using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.Adapter;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;

namespace BallSort.Analytics.Amore
{

    public class AmoreAnalyticsAdapter : MonoBehaviour
    {
        // BallSort không có vòng loop level (chơi hết là hết), nên is_loop luôn 0.
        private const bool IsLoop = false;

        private readonly List<IDisposable> _subs = new();

        private float _startRealtime;
        private bool _failLogged;   // chặn đếm trùng fail trong 1 lượt
        private bool _levelRunning;
        private bool _diagnosticRelogged;   // diagnostic lần 2, sau khi đã sang scene Play

        private int _totalBlock;
        private int _totalBlockUnsolve;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (!AmoreCoreBridge.IsInitialized)
                return;

            var go = new GameObject("AmoreAnalyticsAdapter");
            DontDestroyOnLoad(go);
            go.AddComponent<AmoreAnalyticsAdapter>();
        }

        private void Start()
        {
            var bus = EventBusAdapter.Instance;
            _subs.Add(bus.SubscribeAsDisposable<TrackLevelStartedEvent>(OnLevelStart));
            _subs.Add(bus.SubscribeAsDisposable<TrackLevelCompletedEvent>(OnLevelComplete));
            _subs.Add(bus.SubscribeAsDisposable<GameLostEvent>(_ => LogFail(AmoreFailReason.Normal)));
            _subs.Add(bus.SubscribeAsDisposable<GameRetryEvent>(_ => LogFail(AmoreFailReason.Replay)));
            _subs.Add(bus.SubscribeAsDisposable<TrackLevelQuitEvent>(_ => LogFail(AmoreFailReason.BackToHome)));
            _subs.Add(bus.SubscribeAsDisposable<BoosterConsumedEvent>(OnBoosterUsed));
            _subs.Add(bus.SubscribeAsDisposable<ContinueGameEvent>(OnRevive));

            AmoreCoreLog.ProfileStartGame();
            LogSetupDiagnostic("bootstrap");
        }


        private static void LogSetupDiagnostic(string phase)
        {
            AmoreCoreLog.IsDebug = AmoreDebug.Enabled;

            AmoreDebug.Log($"── Amore setup ({phase}) ──" +
                $"\n  Core ready      : {(AmoreCoreLog.IsReady ? "OK" : "CHƯA -> kéo prefab AnalyticManager làm CON của GameObject 'Services' trong Loading.unity")}" +
                $"\n  Bridge          : {AmoreCoreBridge.IsInitialized}" +
                $"\n  Amobear license : {AmoreCoreLog.IsLicensed} (bundle={Application.identifier})" +
                $" — false = MỌI event AppMetrica bị nuốt, gửi bundle id cho Amobear" +
                $"\n  AppMetrica key  : bake trong Amobear.Core.dll (Constant.SDK.APPMETRICA_KEY_*)" +
                $"\n  days_played={AmoreCoreLog.DayPlayed} firstOpenUtc={AmoreSession.FirstOpenUtc:u}");
        }

        // Kill app giữa level: báo core snapshot lại, phiên sau core tự bắn LevelFail(ResetProcess).
        private void OnApplicationPause(bool pause)
        {
            if (pause) ReportGameplayPause();
            AmoreAdsCounters.Flush();
        }

        private void OnApplicationQuit()
        {
            ReportGameplayPause();
            AmoreAdsCounters.Flush();
        }

        private void ReportGameplayPause()
        {
            if (!_levelRunning) return;

            SnapshotBlocks();
            AmoreCoreLog.GameplayPause(TimePlaySeconds(), _totalBlock, _totalBlockUnsolve);
        }

        private void OnDestroy()
        {
            foreach (var s in _subs) s.Dispose();
            _subs.Clear();
        }

        // ── LEVEL ─────────────────────────────────────────────────────────────

        private void OnLevelStart(TrackLevelStartedEvent e)
        {
            if (!_diagnosticRelogged)
            {
                _diagnosticRelogged = true;
                LogSetupDiagnostic("in-game");   // đã qua scene Play -> mới biết manager còn sống không
            }

            _startRealtime = Time.realtimeSinceStartup;
            _failLogged = false;
            _levelRunning = true;
            SnapshotBlocks();

            var levelMax = Mathf.Max(0, MNV.UserData.Level - 1);
            AmoreDebug.Log($"Profile level_max={levelMax} level_display={MNV.UserData.Level}");
            AmoreCoreLog.ProfileLevel(levelMax, MNV.UserData.Level);

            // is_first: level này chưa fail lần nào (counter core reset khi qua level).
            var isFirst = AmoreCoreLog.LevelFailed == 0;

            AmoreDebug.Event("LevelStart",
                ("is_life_infinity", MNV.UserData.IsUnlimitedLife), ("is_loop", IsLoop), ("is_first", isFirst),
                ("bc_1..4", AmoreBoosterMap.Counts()),
                ("coin_balance", MNV.UserData.Data.coin), ("life_balance", MNV.UserData.Data.life));
            AmoreCoreLog.LevelStart();
        }

        private void OnLevelComplete(TrackLevelCompletedEvent e)
        {
            if (!_levelRunning) return;
            _levelRunning = false;

            var timePlay = TimePlaySeconds();
            var coinReward = CoinReward(e.Type);

            AmoreDebug.Event("LevelComplete",
                ("is_loop", IsLoop), ("but_1..4", AmoreBoosterMap.UsedUntilEndLevel()),
                ("bu_1..4", AmoreBoosterMap.UsedInLevel()),
                ("revive_ads_total", AmoreCoreLog.ReviveAdsUsedUntilWin),
                ("revive_coin_total", AmoreCoreLog.ReviveCoinUsedUntilWin),
                ("revive_ads", AmoreCoreLog.ReviveAdsUsedInAttempt),
                ("revive_coin", AmoreCoreLog.ReviveCoinUsedInAttempt),
                ("time_play", timePlay), ("total_time_play", AmoreCoreLog.TotalTimePlayInLevel(timePlay)),
                ("level_attempt", AmoreCoreLog.LevelFailed + 1), ("coin_reward", coinReward));
            AmoreCoreLog.LevelComplete(coinReward, (int)timePlay);
        }

        private void LogFail(AmoreFailReason reason)
        {
            if (!_levelRunning || _failLogged) return;
            _failLogged = true;
            // Thua do hết chỗ (Normal) thì vẫn có thể revive -> coi như còn trong level.
            _levelRunning = reason == AmoreFailReason.Normal;

            var timePlay = TimePlaySeconds();
            SnapshotBlocks();

            AmoreDebug.Event("LevelFail",
                ("fail_reason", reason), ("is_loop", IsLoop), ("bu_1..4", AmoreBoosterMap.UsedInLevel()),
                ("revive_ads", AmoreCoreLog.ReviveAdsUsedInAttempt),
                ("revive_coin", AmoreCoreLog.ReviveCoinUsedInAttempt),
                ("time_play", timePlay),
                ("object_total", _totalBlock),
                ("object_unsolve", _totalBlockUnsolve));

            AmoreCoreLog.LevelFail(reason, timePlay, _totalBlock, _totalBlockUnsolve);
        }

        // ── Counter core (bu_/but_/revive) ────────────────────────────────────

        private void OnBoosterUsed(BoosterConsumedEvent e)
        {
            var slot = AmoreBoosterMap.IndexOf(e.type);   // index theo THỨ TỰ UNLOCK
            if (slot < 0) return;

            AmoreCoreLog.BoosterUsed(slot);
        }

        private void OnRevive(ContinueGameEvent e)
        {
            AmoreCoreLog.ReviveUsed(e.isReward);
            _failLogged = false;   // revive rồi chơi tiếp -> lần thua sau vẫn được log
            _levelRunning = true;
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
        private void SnapshotBlocks()
        {
            var holder = Eject.GetService<IHolderService>();
            if (holder == null) return;

            var total = holder.TotalMoversCount;
            var solved = holder.Holders.Where(h => h.IsCompleted).Sum(h => h.Movers.Count(m => m != null));
            _totalBlock = total;
            _totalBlockUnsolve = Mathf.Max(0, total - solved);
        }
    }
}
