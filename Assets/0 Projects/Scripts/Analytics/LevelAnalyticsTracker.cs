using System;
using System.Collections.Generic;
using System.Linq;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using Electron.Eject;
using UnityEngine;
using VCGames.LiveOps;
using VCGames.LiveOps.Analytics;
using VCGames.LiveOps.Analytics.Game;

namespace BallSort.Analytics
{
    /// <summary>
    /// Cầu nối vòng đời level -> SDK LiveOpsAnalytics.Level. Nghe các event tracking trên EventBus,
    /// gom số booster/revive dùng trong level, đo duration (monotonic) rồi bắn Start/Complete/Fail/Quit
    /// đúng chuẩn SDK (kèm LevelRef có LevelId/Rev, progressPct + materials cho Fail/Quit).
    ///
    /// KHÔNG tự đếm attempt: SDK tự đếm theo level_id, sống qua session-kill.
    /// </summary>
    public class LevelAnalyticsTracker : IDisposable
    {
        private readonly IEventBus _eventBus;
        private readonly List<IDisposable> _subscriptions = new();

        private double _startRealtime;
        private int _boostersUsed;
        private int _revivesUsed;

        public LevelAnalyticsTracker(IEventBus eventBus) => _eventBus = eventBus;

        public void Initialize()
        {
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelStartedEvent>(OnStart));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelCompletedEvent>(OnComplete));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelFailedEvent>(OnFail));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelQuitEvent>(OnQuit));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<BoosterConsumedEvent>(_ => _boostersUsed++));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<ContinueGameEvent>(_ => _revivesUsed++));
        }

        // LevelRef 1-based, kèm LevelId/Rev từ LiveOps (cần cho difficulty khi Console reorder level).
        private static LevelRef Ref(int position)
        {
            var info = LiveOps.Levels.GetInfo(position);
            return new LevelRef(position, info?.LevelId, info?.Rev ?? 0);
        }

        private long DurationMs() => (long)((Time.realtimeSinceStartupAsDouble - _startRealtime) * 1000.0);

        private void OnStart(TrackLevelStartedEvent e)
        {
            _startRealtime = Time.realtimeSinceStartupAsDouble;
            _boostersUsed = 0;
            _revivesUsed = 0;
            // TODO(analytics): entry point thật (map/replay/continue) — tạm Map.
            LiveOpsAnalytics.Level.Start(Ref(e.Level), EntryPoint.Map);
        }

        private void OnComplete(TrackLevelCompletedEvent e)
            => LiveOpsAnalytics.Level.Complete(Ref(e.Level), DurationMs(), _boostersUsed, _revivesUsed);

        private void OnFail(TrackLevelFailedEvent e)
        {
            var (pct, materials) = Progress();
            // ReasonIds của game hiện chỉ phát {"no_move"} => deadlock (splines đầy, hết nước đi).
            LiveOpsAnalytics.Level.Fail(Ref(e.Level), DurationMs(), FailReason.Deadlock,
                _boostersUsed, _revivesUsed, pct, materials);
        }

        private void OnQuit(TrackLevelQuitEvent e)
        {
            var (pct, materials) = Progress();
            LiveOpsAnalytics.Level.Quit(Ref(e.Level), DurationMs(), QuitReason.Home, pct, materials);
        }

        // progressPct = % holder đã hoàn thành; materials = sức chứa spline (thứ duy nhất giống
        // "moves" trong ball-sort). Đủ 1 cặp *_remaining/*_total như SDK yêu cầu cho Fail/Quit.
        private static (float pct, Dictionary<string, object> materials) Progress()
        {
            var holder = Eject.GetService<IHolderService>();
            int movesTotal = 0, movesRemaining = 0;
            float pct = 0f;

            if (holder != null)
            {
                movesTotal = holder.MaxMoversOnSplines;
                movesRemaining = Mathf.Max(0, holder.MaxMoversOnSplines - holder.GetActiveMoversOnSplinesCount());

                int nonEmpty = holder.Holders.Count(h => !h.IsEmpty);
                int completed = holder.Holders.Count(h => h.IsCompleted);
                pct = nonEmpty > 0 ? 100f * completed / nonEmpty : 0f;
            }

            var materials = new Dictionary<string, object>
            {
                [ParamName.MovesRemaining] = movesRemaining,
                [ParamName.MovesTotal] = movesTotal,
            };
            return (pct, materials);
        }

        public void Dispose()
        {
            foreach (var s in _subscriptions) s.Dispose();
            _subscriptions.Clear();
        }
    }
}
