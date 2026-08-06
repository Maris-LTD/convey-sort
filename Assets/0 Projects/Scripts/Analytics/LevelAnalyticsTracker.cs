using System;
using System.Collections.Generic;
using BallSort.GameData;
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
        private string _lossReason;
        private Dictionary<string, object> _lossMaterials;

        // Tổng số màu của level, CHỤP TỪ LevelData lúc level_start. Không đọc từ scene: backlog của
        // Tunnel chưa xuất hiện lúc đầu (đếm live sẽ tăng dần), còn booster RemoveColor thì làm giảm
        // -> mẫu số nhảy trong cùng một lượt chơi và mọi biểu đồ obstacles đều vô nghĩa.
        private int _levelTotalColors;

        public LevelAnalyticsTracker(IEventBus eventBus) => _eventBus = eventBus;

        public void Initialize()
        {
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelStartedEvent>(OnStart));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelCompletedEvent>(OnComplete));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelQuitEvent>(OnQuit));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<GameLostEvent>(OnGameLost));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelRestartEvent>(OnRestart));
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
            _lossReason = MapFailReason(e.ReasonIds);
            _lossMaterials = materials;
            AnalyticsDebug.Log($"GameLostEvent snapshot: pos={_lossPosition} durMs={_lossDurationMs} progressPct={pct:F1} reason={_lossReason}");
        }

        // Lý do thua đi kèm GameLostEvent (GameStatusService publish "no_move"). Trước đây bị bỏ qua
        // và hard-code 'deadlock' -> mọi lượt thua đổ vào một bucket.
        private static string MapFailReason(List<string> reasonIds)
        {
            if (reasonIds == null || reasonIds.Count == 0) return FailReason.Other;

            foreach (var id in reasonIds)
            {
                switch (id)
                {
                    case "no_move": return FailReason.OutOfMoves;
                    case "deadlock": return FailReason.Deadlock;
                    case "out_of_lives": return FailReason.OutOfLives;
                    case "out_of_time": return FailReason.OutOfTime;
                    case "trap": return FailReason.Trap;
                }
            }
            AnalyticsDebug.Log($"MapFailReason: chưa map '{string.Join(",", reasonIds)}' -> other");
            return FailReason.Other;
        }

        // Retry giữa lúc đang chơi (chưa thua) = bỏ lượt -> level_quit(restart). Không có event này
        // thì lượt đó biến mất khỏi funnel: không complete, không fail, không quit.
        private void OnRestart(TrackLevelRestartEvent e)
        {
            if (_lossPending) return; // thua rồi mới retry -> đã là level_fail, không tính quit

            var (pct, materials) = Progress();
            AnalyticsDebug.Log($"level_quit(restart) position={_currentPosition} durMs={DurationMs()} progressPct={pct:F1}");
            LiveOpsAnalytics.Level.Quit(Ref(_currentPosition), DurationMs(), QuitReason.Restart, pct, materials);
        }

        // Log level_fail cho lượt thua đang treo (nếu có). Gọi khi retry (OnStart), thoát sau khi thua,
        // hoặc app bị đưa ra background/tắt (ServiceRegister) — nếu không thì kill app ở màn thua là
        // mất hẳn lượt fail đó.
        public void FlushPendingFail()
        {
            if (!_lossPending) return;
            _lossPending = false;
            AnalyticsDebug.Log($"level_fail position={_lossPosition} durMs={_lossDurationMs} progressPct={_lossPct:F1} reason={_lossReason} boosters={_lossBoosters} revives={_lossRevives}");
            LiveOpsAnalytics.Level.Fail(Ref(_lossPosition), _lossDurationMs, _lossReason ?? FailReason.Other,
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
            _levelTotalColors = CountLevelColors(e.Level);

            var entry = string.IsNullOrEmpty(e.Entry) ? EntryPoint.Map : e.Entry;
            var lvl = Ref(e.Level);
            AnalyticsDebug.Log($"level_start position={lvl.Position} levelId={lvl.LevelId} rev={lvl.Rev} entry={entry} colors={_levelTotalColors}");
            LiveOpsAnalytics.Level.Start(lvl, entry);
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

        /// <summary>
        /// Tổng số MÀU của level, đọc thẳng từ LevelData (đã cache) nên cố định suốt lượt chơi —
        /// kể cả level Tunnel (backlog nằm sẵn trong data dù chưa ra bàn) hay khi dùng RemoveColor.
        /// </summary>
        private static int CountLevelColors(int position)
        {
            var data = LevelLoader.Load(position);
            if (data == null)
            {
                AnalyticsDebug.Log($"CountLevelColors: không load được LevelData cho position={position} -> 0");
                return 0;
            }

            var colors = new HashSet<int>();
            Scan(data.holders, colors);
            Scan(data.continueHolders, colors);
            return colors.Count;

            static void Scan(List<HolderData> holders, HashSet<int> into)
            {
                if (holders == null) return;
                foreach (var h in holders)
                {
                    if (h?.movers == null) continue;
                    foreach (var m in h.movers)
                        if (m != null) into.Add(m.colorId);
                }
            }
        }

        // progress_pct = SỐ MOVER ĐANG NẰM ĐÚNG CHỖ / tổng mover còn trên bàn.
        // "Đúng chỗ" = đoạn liên tiếp cùng màu tính từ đáy holder (movers[0]) — đúng cách người chơi
        // gom, nên chỉ số tăng dần mượt thay vì nhảy bậc.
        //
        // Vì sao KHÔNG dùng lại "số holder IsCompleted / số màu": IsCompleted chỉ bật khi một ống đầy
        // hẳn một màu, mà điều kiện thua là spline đầy + không mover nào vào được — tức người chơi
        // thua CHÍNH VÌ chưa gom xong ống nào. Kết quả: progress_pct = 0 ở gần như mọi lượt fail,
        // không dùng được cho Fail Point. Thêm nữa Tunnel ép IsCompleted = false vô điều kiện và
        // holder revive cũng luôn false, nên đúng những level khó nhất lại bị dìm về 0.
        //
        // Mẫu số lấy LIVE (không phải snapshot) để RemoveColor làm giảm cả tử lẫn mẫu -> pct không
        // bị kẹt trần khi dùng booster.
        // ⚠️ ĐÃ ĐỔI CÔNG THỨC so với v1 -> progress_pct_version phải là 2 (xem HomeInitializer).
        private (float pct, Dictionary<string, object> materials) Progress()
        {
            var holder = Eject.GetService<IHolderService>();
            int total = 0, sorted = 0, remaining = 0;
            float pct = 0f;

            if (holder != null)
            {
                var unsortedColors = new HashSet<int>();

                foreach (var h in holder.Holders)
                {
                    var movers = h.Movers;
                    if (movers == null) continue;

                    int run = 0;
                    bool runOpen = movers.Count > 0 && movers[0] != null;
                    int runColor = runOpen ? movers[0].TrueColorId : -1;

                    foreach (var m in movers)
                    {
                        if (m == null) continue;
                        total++;

                        if (runOpen && m.TrueColorId == runColor) run++;
                        else { runOpen = false; unsortedColors.Add(m.TrueColorId); }
                    }
                    sorted += run;
                }

                foreach (var m in holder.GetMoversOnSplines())
                {
                    if (m == null) continue;
                    total++;                       // trên spline = chưa xếp
                    unsortedColors.Add(m.TrueColorId);
                }

                pct = total > 0 ? 100f * sorted / total : 0f;
                remaining = Mathf.Min(unsortedColors.Count, _levelTotalColors);
                AnalyticsDebug.Log($"Progress(): sorted={sorted}/{total} movers pct={pct:F1} coloursLeft={remaining}");
            }
            else
            {
                AnalyticsDebug.Log("Progress(): IHolderService = NULL (board/scope không còn) -> pct=0");
            }

            var materials = new Dictionary<string, object>
            {
                [ParamName.ObstaclesRemaining] = remaining,            // màu chưa gom xong
                [ParamName.ObstaclesTotal] = _levelTotalColors,  // chụp lúc level_start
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
