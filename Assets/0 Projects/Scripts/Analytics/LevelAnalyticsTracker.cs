using System;
using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;
using VCGames.LiveOps;
using VCGames.LiveOps.Analytics;
using VCGames.LiveOps.Analytics.Game;
// Amobear.Core.dll khai một type `FailReason` ở global namespace -> global THẮNG using-directive,
// nên phải gọi FailReason của schema qua alias này (nếu không: CS0117 'Deadlock' không tồn tại).
using LoaGame = VCGames.LiveOps.Analytics.Game;

namespace BallSort.Analytics
{
    public class LevelAnalyticsTracker : IDisposable
    {
        private readonly IEventBus _eventBus;
        private readonly List<IDisposable> _subscriptions = new();

        private int _currentPosition = -1;
        private double _startRealtime;
        private int _boostersUsed;
        private int _revivesUsed;


        private bool _lossPending;
        // Chụp cả LevelRef chứ không chỉ position: level_fail flush TRỄ (ở level_start của lượt
        // retry), lúc đó Ref() có thể trả rev mới cho một lượt chơi bản cũ. Các field _loss* khác
        // đã là snapshot lúc thua rồi.
        private LevelRef _lossRef;
        private long _lossDurationMs;
        private int _lossBoosters;
        private int _lossRevives;
        private float _lossPct;
        private string _lossReason;
        private Dictionary<string, object> _lossMaterials;

        // Tổng số màu của level, CHỤP TỪ LevelData lúc level_start.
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


        private void OnGameLost(GameLostEvent e)
        {
            var (pct, materials) = Progress();
            _lossPending = true;
            _lossRef = Ref(_currentPosition);
            _lossDurationMs = DurationMs();
            _lossBoosters = _boostersUsed;
            _lossRevives = _revivesUsed;
            _lossPct = pct;
            _lossReason = MapFailReason(e.ReasonIds);
            _lossMaterials = materials;
            AnalyticsDebug.Log(
                $"GameLostEvent snapshot: pos={_lossRef.Position} levelId={_lossRef.LevelId} rev={_lossRef.Rev} durMs={_lossDurationMs} progressPct={pct:F1} reason={_lossReason}");
        }

        private static string MapFailReason(List<string> reasonIds)
        {
            if (reasonIds == null || reasonIds.Count == 0) return LoaGame.FailReason.Other;

            // Không return ở nhánh default: id lạ phải ĐI TIẾP sang phần tử sau, nếu không
            // reasonIds = [<id lạ>, "no_move"] bị gom hết về `other` và mất lý do thật.
            foreach (var id in reasonIds)
            {
                switch (id)
                {
                    case "no_move": return LoaGame.FailReason.OutOfMoves;
                    case "deadlock": return LoaGame.FailReason.Deadlock;
                    case "out_of_lives": return LoaGame.FailReason.OutOfLives;
                    case "trap": return LoaGame.FailReason.Trap;
                    default:
                        return LoaGame.FailReason.Other;
                }
            }

            AnalyticsDebug.Log($"MapFailReason: chưa map '{string.Join(",", reasonIds)}' -> other");
            return LoaGame.FailReason.Other;
        }

      
        private void OnRestart(TrackLevelRestartEvent e)
        {
            if (_lossPending) return; // thua rồi mới retry -> đã là level_fail, không tính quit

            var (pct, materials) = Progress();
            AnalyticsDebug.Log(
                $"level_quit(restart) position={_currentPosition} durMs={DurationMs()} progressPct={pct:F1}");
            LiveOpsAnalytics.Level.Quit(Ref(_currentPosition), DurationMs(), QuitReason.Restart, pct, materials);
        }


        public void FlushPendingFail()
        {
            if (!_lossPending) return;
            _lossPending = false;
            AnalyticsDebug.Log(
                $"level_fail position={_lossRef.Position} rev={_lossRef.Rev} durMs={_lossDurationMs} progressPct={_lossPct:F1} reason={_lossReason} boosters={_lossBoosters} revives={_lossRevives}");
            LiveOpsAnalytics.Level.Fail(_lossRef, _lossDurationMs, _lossReason ?? LoaGame.FailReason.Other,
                _lossBoosters, _lossRevives, _lossPct, _lossMaterials);
        }

        // LevelRef 1-based, kèm LevelId/Rev từ LiveOps (cần cho difficulty khi Console reorder level).
        // Position LUÔN là level người chơi thấy. Theo slot SDK đã chốt: lượt vượt trần lineup (luật loop của
        // Console) không mang LevelId — dữ liệu của level 400 không bao giờ trộn vào level nội dung nó mượn.
        // Unmanaged = mapping cũ của game: như trước, LevelId đọc theo position LevelLoader bốc lại.
        private static LevelRef Ref(int position)
        {
            var slot = LevelLoader.SlotFor(position);
            if (slot.Kind != LevelSlotKind.Unmanaged) return LevelRef.From(slot);

            var info = LiveOps.Levels.GetInfo(LevelLoader.ToPlayablePosition(position));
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
            AnalyticsDebug.Log(
                $"level_start position={lvl.Position} levelId={lvl.LevelId} rev={lvl.Rev} entry={entry} colors={_levelTotalColors}");
            LiveOpsAnalytics.Level.Start(lvl, entry);
        }

        private void OnComplete(TrackLevelCompletedEvent e)
        {
            _lossPending = false; // thắng (kể cả sau revive) -> không tính fail
            AnalyticsDebug.Log(
                $"level_complete position={e.Level} durMs={DurationMs()} boosters={_boostersUsed} revives={_revivesUsed}");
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
        /// Tổng số MÀU của level, đọc thẳng từ LevelData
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
                    {
                        // colorId < 0 = SLOT TRỐNG, không phải một màu: MoverFactory trả null cho nó
                        // và LevelImportService bỏ qua ("skip empty slots"). Không lọc thì mọi level
                        // có ống chưa đầy đều dôi đúng 1 vào obstacles_total — 246/252 level bundled.
                        if (m != null && m.colorId >= 0) into.Add(m.colorId);
                    }
                }
            }
        }

        // progress_pct = SỐ MOVER ĐANG NẰM ĐÚNG CHỖ / tổng mover còn trên bàn.
        // "Đúng chỗ" = đoạn liên tiếp cùng màu tính từ ĐÁY holder — đúng cách người chơi gom, nên
        // chỉ số tăng dần mượt thay vì nhảy bậc.
        private (float pct, Dictionary<string, object> materials) Progress()
        {
            var holder = Eject.GetService<IHolderService>();
            int total = 0, sorted = 0, remaining = 0;
            float pct = 0f;

            if (holder != null)
            {
                // obstacles_remaining = số màu CHƯA gom xong. "Xong" = mọi mover còn lại của màu đó
                // nằm trong CÙNG một đoạn đáy — nên phải đếm theo MÀU chứ không theo holder: một màu
                // chia đôi hai ống thì chưa xong, dù mỗi ống đều có đoạn đáy đẹp.
                var colorTotal = new Dictionary<int, int>(); // màu -> số mover còn trên bàn
                var colorBestRun = new Dictionary<int, int>(); // màu -> đoạn đáy DÀI NHẤT của nó

                foreach (var h in holder.Holders)
                {
                    var movers = h.Movers;
                    if (movers == null) continue;

                    int run = 0, runColor = -1;
                    bool runOpen = true; // chưa gặp mover nào -> vẫn mở được run ở đáy

                    // Quét NGƯỢC: từ đáy (index cuối) lên miệng (index 0).
                    for (int i = movers.Count - 1; i >= 0; i--)
                    {
                        var m = movers[i];
                        if (m == null)
                        {
                            // Lỗ GIỮA dải (booster RemoveColor để lại) cắt run; slot trống ở đáy khi
                            // chưa gom được mover nào thì bỏ qua.
                            if (run > 0) runOpen = false;
                            continue;
                        }

                        total++;
                        Bump(colorTotal, m.TrueColorId);

                        if (runOpen && (run == 0 || m.TrueColorId == runColor))
                        {
                            runColor = m.TrueColorId;
                            run++;
                        }
                        else
                        {
                            runOpen = false;
                        }
                    }

                    sorted += run;
                    if (run > 0)
                    {
                        colorBestRun.TryGetValue(runColor, out int best);
                        if (run > best) colorBestRun[runColor] = run;
                    }
                }

                foreach (var m in holder.GetMoversOnSplines())
                {
                    if (m == null) continue;
                    total++; // trên spline = chưa xếp
                    Bump(colorTotal, m.TrueColorId);
                }

                int done = 0;
                foreach (var kv in colorTotal)
                    if (colorBestRun.TryGetValue(kv.Key, out int best) && best == kv.Value)
                        done++;

                pct = total > 0 ? 100f * sorted / total : 0f;
                // Clamp phòng hờ: mẫu số obstacles_total là snapshot lúc level_start, còn số này live.
                remaining = Mathf.Min(colorTotal.Count - done, _levelTotalColors);
                AnalyticsDebug.Log($"Progress(): sorted={sorted}/{total} movers pct={pct:F1} coloursLeft={remaining}");
            }
            else
            {
                AnalyticsDebug.Log("Progress(): IHolderService = NULL (board/scope không còn) -> pct=0");
            }

            var materials = new Dictionary<string, object>
            {
                [ParamName.ObstaclesRemaining] = remaining, // màu chưa gom xong
                [ParamName.ObstaclesTotal] = _levelTotalColors, // chụp lúc level_start
            };
            return (pct, materials);
        }

        private static void Bump(Dictionary<int, int> counts, int key)
        {
            counts.TryGetValue(key, out int n);
            counts[key] = n + 1;
        }

        public void Dispose()
        {
            foreach (var s in _subscriptions) s.Dispose();
            _subscriptions.Clear();
        }
    }
}