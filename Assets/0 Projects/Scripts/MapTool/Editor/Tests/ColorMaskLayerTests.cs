using System;
using System.Collections.Generic;
using System.Text;
using BallSort;
using BallSort.GameData;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Modifiers;
using Electron.Eject;
using Games.Core.Events;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor.Tests
{
    /// <summary>
    /// Test cho màu ball khi có mechanic can thiệp: Hidden (lớp che, màu thật nằm dưới) và Camouflage
    /// (không che gì — ball chơi như ball thường mang màu ngụy trang, khi được lột thì nhận màu mới từ
    /// hàng đợi cấp level).
    ///
    /// Không dùng Unity Test Framework được: gameplay code nằm trong Assembly-CSharp (predefined
    /// assembly), mà asmdef của test không thể reference predefined assembly. Nên đây là editor
    /// harness chạy bằng menu, dựng Mover/Holder thật rồi assert — cùng code path với runtime.
    /// </summary>
    public static class ColorMaskLayerTests
    {
        private const int CamoColor = 3;
        private const int RevealA = 5;
        private const int RevealB = 7;
        private const int PlainColor = 9;

        // public để chạy được cả bằng menu và bằng CLI:
        // Unity.exe -batchmode -quit -projectPath . -executeMethod BallSort.MapTool.Editor.Tests.ColorMaskLayerTests.Run
        [MenuItem("VcGame/Tests/Color Mask Layers (Camouflage + Hidden)")]
        public static void Run()
        {
            var log = new StringBuilder();
            int passed = 0, failed = 0;

            var previousBus = Eject.GetService<IEventBus>();
            var previousReveal = Eject.GetService<ICamouflageRevealService>();
            var previousReservation = Eject.GetService<IColorReservationService>();
            EjectService<IEventBus>.Register(new TestEventBus());
            // MoverReceptionValidator đọc service này, không đăng ký thì test reception ném NRE.
            EjectService<IColorReservationService>.Register(new ColorReservationService());

            try
            {
                foreach (var test in AllTests())
                {
                    try
                    {
                        // Mỗi test tự nạp hàng đợi của nó; đăng ký lại service để con trỏ FIFO về 0.
                        EjectService<ICamouflageRevealService>.Register(new CamouflageRevealService());
                        test.Value();
                        passed++;
                        log.AppendLine($"  PASS  {test.Key}");
                    }
                    catch (Exception ex)
                    {
                        failed++;
                        log.AppendLine($"  FAIL  {test.Key}\n          {ex.Message}");
                    }
                }
            }
            finally
            {
                EjectService<IEventBus>.Register(previousBus);
                EjectService<ICamouflageRevealService>.Register(previousReveal);
                EjectService<IColorReservationService>.Register(previousReservation);
            }

            string header = failed == 0
                ? $"[ColorMaskLayerTests] ALL {passed} PASSED"
                : $"[ColorMaskLayerTests] {passed} passed, {failed} FAILED";

            if (failed == 0) Debug.Log($"{header}\n{log}");
            else Debug.LogError($"{header}\n{log}");
        }

        private static IEnumerable<KeyValuePair<string, Action>> AllTests()
        {
            yield return T("Camo chưa lột: hiện đúng màu của chính nó", CamoShowsOwnColorBeforeReveal);
            yield return T("Camo lột: đổi cả ColorId lẫn TrueColorId", CamoRevealChangesTrueColor);
            yield return T("Camo lột với hàng đợi cạn: giữ nguyên màu, không kẹt", CamoRevealWithEmptyQueue);
            yield return T("Camo lột ra Hidden: mechanic mới được gắn vào", CamoRevealAttachesHidden);
            yield return T("Camo không chặn click", CamoDoesNotBlockClick);
            yield return T("Camo và ball thường cùng colorId là hai nhóm màu khác nhau", CamoColorIsSeparateNamespace);
            yield return T("Camo lột ra đúng màu ngụy trang: tách khỏi camo chưa lột", RevealedToCamoColorLeavesCamoGroup);
            yield return T("Hidden alone: -1, reveal ra màu thật", HiddenAlone);
            yield return T("Holder camo-complete: lột, không complete, không publish", HolderPeelSwallowsCompletion);
            yield return T("Holder camo-complete + countsAsCompletion: vẫn publish", HolderPeelWithCountsAsCompletion);
            yield return T("Holder camo-complete lộ ra cùng màu: complete thật, publish", HolderPeelRevealsSingleColor);
            yield return T("Holder không nhận ball thường lên camo ball cùng màu", PlainBallCannotStackOnCamo);
            yield return T("Holder trộn camo + ball thường: KHÔNG lột, KHÔNG hoàn thành", MixedHolderDoesNotPeel);
            yield return T("Lộ ra Star trong park thường: park không được tính là xong", StarRevealBlocksNormalHolderCompletion);
            yield return T("Hai holder camo: tiêu thụ hàng đợi theo FIFO", TwoHoldersConsumeQueueInOrder);
            yield return T("Holder thường: complete bình thường, publish event", NormalHolderStillCompletes);
        }

        private static KeyValuePair<string, Action> T(string name, Action body) => new(name, body);

        // ===================== Mover-level =====================

        private static void CamoShowsOwnColorBeforeReveal()
        {
            var mover = BuildMover(CamoColor, Camo());

            AreEqual(CamoColor, mover.ColorId, "camo ball hiển thị đúng màu của nó");
            AreEqual(CamoColor, mover.TrueColorId, "chưa lột thì màu thật cũng là màu camo");
        }

        private static void CamoRevealChangesTrueColor()
        {
            var mover = BuildMover(CamoColor, Camo());
            Reveal(mover, RevealA);

            AreEqual(RevealA, mover.ColorId, "màu hiển thị sau khi lột");
            AreEqual(RevealA, mover.TrueColorId,
                "màu THẬT phải đổi theo, nếu không Remove Color booster sẽ ăn nhầm màu");
        }

        private static void CamoRevealWithEmptyQueue()
        {
            var mover = BuildMover(CamoColor, Camo());
            RevealRaw(mover, null);

            AreEqual(CamoColor, mover.ColorId, "thiếu data thì giữ nguyên màu đang mang");
            IsFalse(CamouflageMoverModifier.IsCamouflagedMover(mover),
                "vẫn phải lột, nếu không holder kẹt ở trạng thái hoàn thành giả vĩnh viễn");
        }

        private static void CamoRevealAttachesHidden()
        {
            var mover = BuildMover(CamoColor, Camo());
            RevealRaw(mover, new BallRevealData { colorId = RevealA, mechanicType = MechanicType.Hidden });

            AreEqual(-1, mover.ColorId, "Hidden vừa gắn vào phải che màu mới");
            AreEqual(RevealA, mover.TrueColorId, "màu thật nằm dưới lớp Hidden");

            RevealHidden(mover);
            AreEqual(RevealA, mover.ColorId, "reveal Hidden ra màu đã cấu hình");
        }

        private static void CamoDoesNotBlockClick()
        {
            var mover = BuildMover(CamoColor, Camo());
            mover.SetClickable(true);
            IsTrue(mover.CanClick, "camo ball di chuyển được như ball thường");
        }

        // Màu ngụy trang là màu BÊN NGOÀI: nó không được lẫn với màu thật cùng số, nếu không ball thường
        // xếp chồng lên camo ball và holder "hoàn thành" mà không lột được.
        private static void CamoColorIsSeparateNamespace()
        {
            var camo = BuildMover(CamoColor, Camo());
            var plain = BuildMover(CamoColor);
            var otherCamo = BuildMover(CamoColor, Camo());

            AreEqual(CamoColor, camo.ColorId, "màu hiển thị vẫn là màu ngụy trang");
            IsTrue(camo.ColorMatchId != plain.ColorMatchId,
                "camo ball và ball thường cùng colorId không được coi là cùng màu");
            AreEqual(otherCamo.ColorMatchId, camo.ColorMatchId,
                "hai camo ball cùng màu ngụy trang vẫn phải khớp nhau");
        }

        private static void RevealedToCamoColorLeavesCamoGroup()
        {
            var stillCamo = BuildMover(CamoColor, Camo());
            var peeled = BuildMover(CamoColor, Camo());
            Reveal(peeled, CamoColor);

            AreEqual(CamoColor, peeled.ColorMatchId, "lột xong thì về đúng nhóm màu thật");
            IsTrue(peeled.ColorMatchId != stillCamo.ColorMatchId,
                "ball đã lột không được gộp với camo ball chưa lột dù trùng số màu");
        }

        private static void HiddenAlone()
        {
            var mover = BuildMover(RevealA, Entry(MechanicType.Hidden, ""));
            AreEqual(-1, mover.ColorId, "Hidden chưa reveal");

            mover.SetClickable(true);
            IsFalse(mover.CanClick, "Hidden chưa reveal thì không click được");

            RevealHidden(mover);
            AreEqual(RevealA, mover.ColorId, "reveal ra màu thật");
            mover.SetClickable(true);
            IsTrue(mover.CanClick, "reveal xong thì click được");
        }

        // ===================== Holder-level =====================

        private static void HolderPeelSwallowsCompletion()
        {
            LoadQueue(CamoColor, false, RevealA, RevealB, RevealA, RevealB);

            var holder = BuildCamoHolder();
            var completed = CaptureCompletions();

            holder.ReceiveMover(BuildMover(CamoColor, Camo()), 0);
            IsTrue(holder.IsCompleted, "đủ 4 camo ball cùng màu => completed theo màu camo");

            holder.CompleteReceive();

            AreEqual(0, completed.Count, "hoàn thành giả không được publish HolderCompletedEvent");
            IsFalse(holder.IsCompleted, "lột ra hai màu khác nhau => holder không còn complete");
            AreEqual(RevealA, holder.Movers[0].ColorId, "slot 0 nhận entry #0");
            AreEqual(RevealB, holder.Movers[1].ColorId, "slot 1 nhận entry #1");
        }

        private static void HolderPeelWithCountsAsCompletion()
        {
            LoadQueue(CamoColor, true, RevealA, RevealB, RevealA, RevealB);

            var holder = BuildCamoHolder();
            var completed = CaptureCompletions();

            holder.ReceiveMover(BuildMover(CamoColor, Camo()), 0);
            holder.CompleteReceive();

            AreEqual(1, completed.Count, "bật countsAsCompletion thì vẫn tick như holder thường");
        }

        private static void HolderPeelRevealsSingleColor()
        {
            LoadQueue(CamoColor, false, RevealA, RevealA, RevealA, RevealA);

            var holder = BuildCamoHolder();
            var completed = CaptureCompletions();

            holder.ReceiveMover(BuildMover(CamoColor, Camo()), 0);
            holder.CompleteReceive();

            IsTrue(holder.IsCompleted, "lột ra toàn một màu => holder complete thật");
            AreEqual(1, completed.Count, "và phải publish đúng một lần");
            AreEqual(RevealA, completed[0].CompletedColor, "màu hoàn thành là màu sau khi lột");
        }

        // Luật nhận ball phải chặn ngay từ đầu, nếu không người chơi tự tay dựng ra holder trộn.
        private static void PlainBallCannotStackOnCamo()
        {
            var holder = BuildHolder(2, 2, null, null, null, MoverDataOf(CamoColor, Camo()));

            IsFalse(holder.CanReceiveMover(BuildMover(CamoColor), out _),
                "ball thường cùng colorId không được xếp lên camo ball");
            IsTrue(holder.CanReceiveMover(BuildMover(CamoColor, Camo()), out _),
                "camo ball cùng màu ngụy trang thì vẫn nhận bình thường");
        }

        private static void MixedHolderDoesNotPeel()
        {
            LoadQueue(CamoColor, false, RevealA, RevealB, RevealA, RevealB);

            // 3 camo ball + 1 ball THƯỜNG cùng màu camo (map cũ author sai — luật nhận ball không cho
            // dựng trạng thái này nữa): hai nhóm màu khác nhau nên holder không hoàn thành, không lột.
            var holder = BuildHolder(2, 2,
                null,
                MoverDataOf(CamoColor, Camo()),
                MoverDataOf(CamoColor),
                MoverDataOf(CamoColor, Camo()));

            var completed = CaptureCompletions();
            holder.ReceiveMover(BuildMover(CamoColor, Camo()), 0);
            holder.CompleteReceive();

            IsFalse(holder.IsCompleted, "holder trộn camo + ball thường không được tính là xong");
            AreEqual(0, completed.Count, "và không publish HolderCompletedEvent");
            IsTrue(CamouflageMoverModifier.IsCamouflagedMover(holder.Movers[0]),
                "không ball nào được lột khi holder còn ball thường");
            AreEqual(CamoColor, holder.Movers[0].ColorId, "màu giữ nguyên");
        }

        private static void StarRevealBlocksNormalHolderCompletion()
        {
            LoadQueue(CamoColor, false, MechanicType.Star, RevealA, RevealA, RevealA, RevealA);

            var holder = BuildCamoHolder();
            var completed = CaptureCompletions();

            holder.ReceiveMover(BuildMover(CamoColor, Camo()), 0);
            holder.CompleteReceive();

            AreEqual(RevealA, holder.Movers[0].ColorId, "ball đã lộ ra đúng màu cấu hình");
            IsFalse(holder.IsCompleted,
                "star ball chỉ thuộc về Star holder nên park thường không được tính là xong");
            AreEqual(0, completed.Count, "và không publish HolderCompletedEvent");
        }

        private static void TwoHoldersConsumeQueueInOrder()
        {
            LoadQueue(CamoColor, false, RevealA, RevealA, RevealA, RevealA, RevealB, RevealB, RevealB, RevealB);

            var first = BuildCamoHolder();
            first.ReceiveMover(BuildMover(CamoColor, Camo()), 0);
            first.CompleteReceive();

            var second = BuildCamoHolder();
            second.ReceiveMover(BuildMover(CamoColor, Camo()), 0);
            second.CompleteReceive();

            AreEqual(RevealA, first.Movers[3].ColorId, "holder hoàn thành trước nhận block đầu");
            AreEqual(RevealB, second.Movers[0].ColorId, "holder hoàn thành sau nhận block kế tiếp");
        }

        private static void NormalHolderStillCompletes()
        {
            var holder = BuildHolder(2, 2, null,
                MoverDataOf(PlainColor), MoverDataOf(PlainColor), MoverDataOf(PlainColor));

            var completed = CaptureCompletions();
            holder.ReceiveMover(BuildMover(PlainColor), 0);
            holder.CompleteReceive();

            AreEqual(1, completed.Count, "holder thường vẫn publish HolderCompletedEvent");
            AreEqual(PlainColor, completed[0].CompletedColor, "màu hoàn thành đúng");
            IsTrue(holder.IsCompleted, "holder thường giữ trạng thái complete");
        }

        // ===================== Helpers =====================

        private static MechanicEntry Entry(MechanicType type, string data) =>
            new() { mechanicType = (int)type, mechanicData = data };

        private static MechanicEntry Camo() => Entry(MechanicType.Camouflage, string.Empty);

        private static void LoadQueue(int camoColorId, bool countsAsCompletion, params int[] revealColors)
            => LoadQueue(camoColorId, countsAsCompletion, MechanicType.None, revealColors);

        private static void LoadQueue(int camoColorId, bool countsAsCompletion, MechanicType mechanic,
            params int[] revealColors)
        {
            var reveals = new List<BallRevealData>();
            foreach (int colorId in revealColors)
            {
                reveals.Add(new BallRevealData { colorId = colorId, mechanicType = mechanic });
            }

            Eject.GetService<ICamouflageRevealService>().LoadLevel(new List<CamouflageData>
            {
                new()
                {
                    colorId = camoColorId,
                    countsAsCompletion = countsAsCompletion,
                    ballRevealData = reveals,
                }
            });
        }

        private static MoverData MoverDataOf(int colorId, params MechanicEntry[] mechanics)
        {
            return new MoverData
            {
                colorId = colorId,
                metaData = mechanics == null || mechanics.Length == 0
                    ? string.Empty
                    : Newtonsoft.Json.JsonConvert.SerializeObject(mechanics)
            };
        }

        private static Mover BuildMover(int colorId, params MechanicEntry[] mechanics)
        {
            var mover = new Mover(MoverDataOf(colorId, mechanics), null);
            ModifierFactory.AttachMoverModifiers(mover);
            return mover;
        }

        private static Holder BuildHolder(int width, int height, params MoverData[] movers)
        {
            var data = new HolderData
            {
                width = width,
                height = height,
                movers = new List<MoverData>()
            };
            foreach (var m in movers)
            {
                data.movers.Add(m ?? new MoverData { colorId = -1, metaData = string.Empty });
            }
            return new Holder(data, null, null);
        }

        // Holder 2x2 với 3 camo ball và slot 0 trống, sẵn sàng nhận ball camo thứ tư.
        private static Holder BuildCamoHolder()
        {
            return BuildHolder(2, 2,
                null,
                MoverDataOf(CamoColor, Camo()),
                MoverDataOf(CamoColor, Camo()),
                MoverDataOf(CamoColor, Camo()));
        }

        private static List<HolderCompletedEvent> CaptureCompletions()
        {
            var captured = new List<HolderCompletedEvent>();
            Eject.GetService<IEventBus>().Subscribe<HolderCompletedEvent>(e => captured.Add(e));
            return captured;
        }

        private static void Reveal(Mover mover, int colorId)
        {
            RevealRaw(mover, new BallRevealData { colorId = colorId, mechanicType = MechanicType.None });
        }

        private static void RevealRaw(Mover mover, BallRevealData reveal)
        {
            foreach (var mod in mover.Modifiers)
            {
                if (mod is CamouflageMoverModifier camo)
                {
                    camo.Reveal(reveal);
                    return;
                }
            }
            throw new Exception("mover không có CamouflageMoverModifier");
        }

        // Hidden reveal chỉ chạy qua event/vị trí. Ở test cấp Mover không có holder nên bơm trực tiếp
        // qua MoverRemovedFromGameEvent — đúng đường mà HiddenMoverModifier đã lắng nghe.
        private static void RevealHidden(Mover mover)
        {
            Eject.GetService<IEventBus>().Publish(new MoverRemovedFromGameEvent { Mover = mover });
        }

        private static void AreEqual(int expected, int actual, string what)
        {
            if (expected != actual) throw new Exception($"{what}: mong đợi {expected}, thực tế {actual}");
        }

        private static void IsTrue(bool value, string what)
        {
            if (!value) throw new Exception($"{what}: mong đợi true");
        }

        private static void IsFalse(bool value, string what)
        {
            if (value) throw new Exception($"{what}: mong đợi false");
        }

        /// <summary>EventBus tối giản cho test: EventBusAdapter là MonoBehaviour singleton, không dựng
        /// được ở edit mode.</summary>
        private class TestEventBus : IEventBus
        {
            private readonly Dictionary<Type, Delegate> _handlers = new();

            public void Publish<T>(T evt) where T : struct
            {
                if (_handlers.TryGetValue(typeof(T), out var d)) (d as Action<T>)?.Invoke(evt);
            }

            public void Subscribe<T>(Action<T> handler) where T : struct
            {
                _handlers.TryGetValue(typeof(T), out var d);
                _handlers[typeof(T)] = Delegate.Combine(d, handler);
            }

            public void Unsubscribe<T>(Action<T> handler) where T : struct
            {
                if (!_handlers.TryGetValue(typeof(T), out var d)) return;
                _handlers[typeof(T)] = Delegate.Remove(d, handler);
            }

            public IDisposable SubscribeAsDisposable<T>(Action<T> listener) where T : struct
            {
                Subscribe(listener);
                return new Sub(() => Unsubscribe(listener));
            }

            public void Clear() => _handlers.Clear();

            private class Sub : IDisposable
            {
                private Action _dispose;
                public Sub(Action dispose) => _dispose = dispose;
                public void Dispose()
                {
                    _dispose?.Invoke();
                    _dispose = null;
                }
            }
        }
    }
}
