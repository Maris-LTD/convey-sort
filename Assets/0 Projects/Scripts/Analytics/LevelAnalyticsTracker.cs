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
// Amobear.Core.dll khai một type `FailReason` ở global namespace -> global THẮNG using-directive,
// nên phải gọi FailReason của schema qua alias này (nếu không: CS0117 'Deadlock' không tồn tại).
using LoaGame = VCGames.LiveOps.Analytics.Game;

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

        private int _currentPosition = -1;
        private double _startRealtime;
        private int _boostersUsed;
        private int _revivesUsed;

        // "Lượt thua đang treo": chụp TẠI GameLostEvent (board còn nguyên). level_fail chỉ được LOG khi
        // lượt chơi thực sự kết thúc bằng thua = lúc bắt đầu màn mới (retry) hoặc thoát về home.
        // Lý do: TrackLevelFailedEvent bắn MUỘN — trên đường Retry, GameRetryEvent chạy StartLevel
        // (reset board + state) TRƯỚC nó, nên đo tại đó ra progress=0 & duration ~vài chục ms.
        private bool _lossPending;
        private int _lossPosition;
        private long _lossDurationMs;
        private int _lossBoosters;
        private int _lossRevives;
        private float _lossPct;
        private Dictionary<string, object> _lossMaterials;

        public LevelAnalyticsTracker(IEventBus eventBus) => _eventBus = eventBus;

        public void Initialize()
        {
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelStartedEvent>(OnStart));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelCompletedEvent>(OnComplete));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelQuitEvent>(OnQuit));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<GameLostEvent>(OnGameLost));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<BoosterConsumedEvent>(_ => _boostersUsed++));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<ContinueGameEvent>(_ => _revivesUsed++));
            // KHÔNG dùng TrackLevelFailedEvent (bắn muộn, sau restart) — fail suy từ GameLostEvent + flush.
            AnalyticsDebug.Log("LevelAnalyticsTracker: đã subscribe EventBus (start/complete/quit/lost).");
        }

        // Chụp toàn bộ dữ liệu fail đúng lúc thua (board nguyên, IHolderService còn đăng ký). CHƯA log —
        // vì user có thể Continue (revive) chơi tiếp. Lần thua sau ghi đè; thắng thì huỷ; retry/quit thì flush.
        private void OnGameLost(GameLostEvent e)
        {
            var (pct, materials) = Progress();
            _lossPending = true;
            _lossPosition = _currentPosition;
            _lossDurationMs = DurationMs();
            _lossBoosters = _boostersUsed;
            _lossRevives = _revivesUsed;
            _lossPct = pct;
            _lossMaterials = materials;
            AnalyticsDebug.Log($"GameLostEvent snapshot: pos={_lossPosition} durMs={_lossDurationMs} progressPct={pct:F1}");
        }

        // Log level_fail cho lượt thua đang treo (nếu có). Gọi khi retry (OnStart) hoặc thoát sau khi thua.
        private void FlushPendingFail()
        {
            if (!_lossPending) return;
            _lossPending = false;
            AnalyticsDebug.Log($"level_fail position={_lossPosition} durMs={_lossDurationMs} progressPct={_lossPct:F1} boosters={_lossBoosters} revives={_lossRevives}");
            LiveOpsAnalytics.Level.Fail(Ref(_lossPosition), _lossDurationMs, LoaGame.FailReason.Deadlock,
                _lossBoosters, _lossRevives, _lossPct, _lossMaterials);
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
            // Bắt đầu màn mới trong khi còn lượt thua treo = RETRY -> chốt level_fail cho lượt cũ trước.
            FlushPendingFail();

            _currentPosition = e.Level;
            _startRealtime = Time.realtimeSinceStartupAsDouble;
            _boostersUsed = 0;
            _revivesUsed = 0;
            var lvl = Ref(e.Level);
            AnalyticsDebug.Log($"level_start position={lvl.Position} levelId={lvl.LevelId} rev={lvl.Rev}");
            // TODO(analytics): entry point thật (map/replay/continue) — tạm Map.
            LiveOpsAnalytics.Level.Start(lvl, EntryPoint.Map);
        }

        private void OnComplete(TrackLevelCompletedEvent e)
        {
            _lossPending = false; // thắng (kể cả sau revive) -> không tính fail
            AnalyticsDebug.Log($"level_complete position={e.Level} durMs={DurationMs()} boosters={_boostersUsed} revives={_revivesUsed}");
            LiveOpsAnalytics.Level.Complete(Ref(e.Level), DurationMs(), _boostersUsed, _revivesUsed);
        }

        private void OnQuit(TrackLevelQuitEvent e)
        {
            if (_lossPending)
            {
                // Thua rồi bấm về Home -> tính là FAIL (dùng snapshot lúc thua).
                FlushPendingFail();
                return;
            }

            // Thoát giữa lúc đang chơi (chưa thua) -> level_quit, đo trực tiếp (board còn sống).
            var (pct, materials) = Progress();
            AnalyticsDebug.Log($"level_quit position={e.Level} durMs={DurationMs()} progressPct={pct:F1}");
            LiveOpsAnalytics.Level.Quit(Ref(e.Level), DurationMs(), QuitReason.Home, pct, materials);
        }

        // progress_pct = số holder ĐÃ HOÀN THÀNH / SỐ MÀU có trong scene (mỗi màu = 1 mục tiêu gom xong).
        // Số màu = distinct TrueColorId của mọi mover (trong holder + trên spline).
        // materials = SỐ LIỆU THÔ suy ra công thức (docs: để server replay được): obstacles_* = màu-chưa-xong/tổng-màu.
        // ⚠️ Đổi công thức so với trước => nếu v1 đã phát hành thì phải BUMP progress_pct_version ở registry.
        private static (float pct, Dictionary<string, object> materials) Progress()
        {
            var holder = Eject.GetService<IHolderService>();
            int colors = 0, remaining = 0;
            float pct = 0f;

            if (holder != null)
            {
                int completed = holder.Holders.Count(h => h.IsCompleted);

                colors = holder.Holders
                    .SelectMany(h => h.Movers)
                    .Concat(holder.GetMoversOnSplines())
                    .Where(m => m != null)
                    .Select(m => m.TrueColorId)
                    .Distinct()
                    .Count();

                remaining = Mathf.Max(0, colors - completed);
                pct = colors > 0 ? 100f * completed / colors : 0f;
                AnalyticsDebug.Log($"Progress(): completed={completed}/{colors} colors pct={pct:F1}");
            }
            else
            {
                AnalyticsDebug.Log("Progress(): IHolderService = NULL (board/scope không còn) -> pct=0");
            }

            var materials = new Dictionary<string, object>
            {
                [ParamName.ObstaclesRemaining] = remaining,  // màu chưa gom xong
                [ParamName.ObstaclesTotal] = colors,         // tổng số màu trong scene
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
