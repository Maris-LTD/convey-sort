using System;
using System.Collections.Generic;
using System.Text;
using BallSort;
using BallSort.GameData;
using BallSort.Gameplay;
using BallSort.Gameplay.Events;
using Electron.Eject;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor.Tests
{
    /// <summary>
    /// Test cho hệ lớp che màu (Camouflage bọc Hidden bọc màu thật).
    ///
    /// Không dùng Unity Test Framework được: gameplay code nằm trong Assembly-CSharp (predefined
    /// assembly), mà asmdef của test không thể reference predefined assembly. Nên đây là editor
    /// harness chạy bằng menu, dựng Mover/Holder thật rồi assert — cùng code path với runtime.
    /// </summary>
    public static class ColorMaskLayerTests
    {
        private const int TrueColor = 5;
        private const int CamoColor = 3;
        private const int OtherTrueColor = 7;

        // public để chạy được cả bằng menu và bằng CLI:
        // Unity.exe -batchmode -quit -projectPath . -executeMethod BallSort.MapTool.Editor.Tests.ColorMaskLayerTests.Run
        [MenuItem("VcGame/Tests/Color Mask Layers (Camouflage + Hidden)")]
        public static void Run()
        {
            var log = new StringBuilder();
            int passed = 0, failed = 0;

            var previousBus = Eject.GetService<IEventBus>();
            EjectService<IEventBus>.Register(new TestEventBus());

            try
            {
                foreach (var test in AllTests())
                {
                    try
                    {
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
            }

            string header = failed == 0
                ? $"[ColorMaskLayerTests] ALL {passed} PASSED"
                : $"[ColorMaskLayerTests] {passed} passed, {failed} FAILED";

            if (failed == 0) Debug.Log($"{header}\n{log}");
            else Debug.LogError($"{header}\n{log}");
        }

        private static IEnumerable<KeyValuePair<string, Action>> AllTests()
        {
            yield return T("Camo alone: hiện màu giả, lột ra màu thật", CamoAlone);
            yield return T("Camo hỏng metaData: fallback về màu thật, không phải màu 0", CamoBrokenMetaFallsBackToTrueColor);
            yield return T("Hidden alone: -1, reveal ra màu thật", HiddenAlone);
            yield return T("3 lớp (camo primary): camo -> hidden -> màu thật", ThreeLayersCamoFirst);
            yield return T("3 lớp ĐẢO THỨ TỰ: kết quả không đổi", ThreeLayersOrderIndependent);
            yield return T("3 lớp: Hidden không chặn click khi còn camo", HiddenDoesNotBlockClickWhileCamouflaged);
            yield return T("3 lớp: Hidden không tự reveal khi còn camo", HiddenDoesNotRevealWhileCamouflaged);
            yield return T("Park camo-complete: lột, không complete, không publish event", ParkPeelSwallowsCompletion);
            yield return T("Park camo-complete + countsAsCompletion: vẫn publish event", ParkPeelWithCountsAsCompletionPublishes);
            yield return T("Park camo-complete 3 lớp: lột xong lộ Hidden, park không complete", ParkPeelRevealsHiddenLayer);
            yield return T("Park không có camo: complete bình thường, publish event", NormalParkStillCompletes);
        }

        private static KeyValuePair<string, Action> T(string name, Action body) => new(name, body);

        // ===================== Mover-level =====================

        private static void CamoAlone()
        {
            var mover = BuildMover(TrueColor, Camo(CamoColor));

            AreEqual(CamoColor, mover.ColorId, "màu hiển thị lúc còn ngụy trang");
            AreEqual(TrueColor, mover.TrueColorId, "TrueColorId luôn là màu thật");

            Peel(mover);
            AreEqual(TrueColor, mover.ColorId, "màu sau khi lột");
        }

        private static void CamoBrokenMetaFallsBackToTrueColor()
        {
            var mover = BuildMover(TrueColor, Entry(MechanicType.Camouflage, ""));
            AreEqual(TrueColor, mover.ColorId, "metaData rỗng phải trả màu thật");

            var mover2 = BuildMover(TrueColor, Camo(-1));
            AreEqual(TrueColor, mover2.ColorId, "camoColorId = -1 phải trả màu thật");
        }

        private static void HiddenAlone()
        {
            var mover = BuildMover(TrueColor, Entry(MechanicType.Hidden, ""));
            AreEqual(-1, mover.ColorId, "Hidden chưa reveal");

            mover.SetClickable(true);
            IsFalse(mover.CanClick, "Hidden chưa reveal thì không click được");

            RevealHidden(mover);
            AreEqual(TrueColor, mover.ColorId, "reveal ra màu thật");
            mover.SetClickable(true);
            IsTrue(mover.CanClick, "reveal xong thì click được");
        }

        private static void ThreeLayersCamoFirst()
        {
            var mover = BuildMover(TrueColor, Camo(CamoColor), Entry(MechanicType.Hidden, ""));

            AreEqual(CamoColor, mover.ColorId, "lớp 1: thấy màu giả");

            Peel(mover);
            AreEqual(-1, mover.ColorId, "lớp 2: lột camo ra thấy Hidden");

            RevealHidden(mover);
            AreEqual(TrueColor, mover.ColorId, "lớp 3: reveal Hidden ra màu thật");
        }

        private static void ThreeLayersOrderIndependent()
        {
            // Hidden đứng TRƯỚC camo trong metaData — trước khi có hệ MaskLayer thì case này cho kết
            // quả ngược lại (camo bị Hidden đè hoặc ngược lại, tuỳ thứ tự fold).
            var mover = BuildMover(TrueColor, Entry(MechanicType.Hidden, ""), Camo(CamoColor));

            AreEqual(CamoColor, mover.ColorId, "camo vẫn là lớp ngoài dù đứng sau Hidden");

            Peel(mover);
            AreEqual(-1, mover.ColorId, "lột camo ra vẫn thấy Hidden");

            RevealHidden(mover);
            AreEqual(TrueColor, mover.ColorId, "reveal ra màu thật");
        }

        private static void HiddenDoesNotBlockClickWhileCamouflaged()
        {
            var mover = BuildMover(TrueColor, Camo(CamoColor), Entry(MechanicType.Hidden, ""));
            mover.SetClickable(true);
            IsTrue(mover.CanClick, "còn camo thì Hidden phải nằm im, ball vẫn di chuyển được");

            Peel(mover);
            mover.SetClickable(true);
            IsFalse(mover.CanClick, "lột camo xong Hidden mới chặn click");
        }

        private static void HiddenDoesNotRevealWhileCamouflaged()
        {
            // Điều kiện reveal của Hidden là "index < 2 hoặc ô cách 2 slot phía trước đang trống".
            // Park 2x2 với slot 0 trống => ball ở slot 2 thoả điều kiện NGAY LÚC NÀY.
            // Nếu Hidden không nằm im dưới lớp camo, nó sẽ reveal ở bước LevelSetUp; sau đó slot 0 được
            // lấp đầy làm điều kiện sai đi, nên lột camo ra phải vẫn còn lớp Hidden.
            var holder = BuildHolder(2, 2,
                null,
                MoverDataOf(OtherTrueColor, Camo(CamoColor)),
                MoverDataOf(TrueColor, Camo(CamoColor), Entry(MechanicType.Hidden, "")),
                MoverDataOf(OtherTrueColor, Camo(CamoColor)));

            var probe = holder.Movers[2];
            Eject.GetService<IEventBus>().Publish(new LevelSetUpEvent());
            AreEqual(CamoColor, probe.ColorId, "còn camo thì vẫn thấy màu giả");

            // Lấp slot 0 => điều kiện vị trí của Hidden không còn đúng nữa.
            holder.ReceiveMover(BuildMover(OtherTrueColor, Camo(CamoColor)), 0);
            holder.CompleteReceive();

            AreEqual(-1, probe.ColorId,
                "Hidden phải nằm im dưới lớp camo, lột ra vẫn còn che vì slot phía trước đã bị lấp");
        }

        // ===================== Holder-level =====================

        private static void ParkPeelSwallowsCompletion()
        {
            // Park 2x2: 3 camo ball cùng màu giả + 1 slot trống, rồi nhận ball camo thứ 4.
            var holder = BuildHolder(2, 2,
                null,
                MoverDataOf(TrueColor, Camo(CamoColor)),
                MoverDataOf(OtherTrueColor, Camo(CamoColor)),
                MoverDataOf(TrueColor, Camo(CamoColor)));

            var completed = CaptureCompletions();
            var incoming = BuildMover(OtherTrueColor, Camo(CamoColor));

            holder.ReceiveMover(incoming, 0);
            IsTrue(holder.IsCompleted, "đủ 4 ball cùng màu giả => completed theo màu giả");

            holder.CompleteReceive();

            AreEqual(0, completed.Count, "hoàn thành giả không được publish HolderCompletedEvent");
            IsFalse(holder.IsCompleted, "lột xong màu thật lẫn nhau => park không còn complete");
            AreEqual(TrueColor, holder.Movers[1].ColorId, "ball trong park đã lộ màu thật");
        }

        private static void ParkPeelWithCountsAsCompletionPublishes()
        {
            var holder = BuildHolder(2, 2,
                null,
                MoverDataOf(TrueColor, Camo(CamoColor, countsAsCompletion: true)),
                MoverDataOf(OtherTrueColor, Camo(CamoColor, countsAsCompletion: true)),
                MoverDataOf(TrueColor, Camo(CamoColor, countsAsCompletion: true)));

            var completed = CaptureCompletions();
            holder.ReceiveMover(BuildMover(OtherTrueColor, Camo(CamoColor, countsAsCompletion: true)), 0);
            holder.CompleteReceive();

            AreEqual(1, completed.Count, "bật countsAsCompletion thì vẫn tick như park thường");
        }

        private static void ParkPeelRevealsHiddenLayer()
        {
            // 4 ball 3 lớp: camo ngoài, Hidden trong. Lột camo => 2 ball đầu (index < 2) reveal ra màu
            // thật, 2 ball sau vẫn Hidden (-1) => park chắc chắn không complete.
            var holder = BuildHolder(2, 2,
                null,
                MoverDataOf(TrueColor, Camo(CamoColor), Entry(MechanicType.Hidden, "")),
                MoverDataOf(OtherTrueColor, Camo(CamoColor), Entry(MechanicType.Hidden, "")),
                MoverDataOf(TrueColor, Camo(CamoColor), Entry(MechanicType.Hidden, "")));

            var completed = CaptureCompletions();
            holder.ReceiveMover(BuildMover(OtherTrueColor, Camo(CamoColor), Entry(MechanicType.Hidden, "")), 0);
            IsTrue(holder.IsCompleted, "còn camo thì park complete theo màu giả");

            holder.CompleteReceive();

            AreEqual(0, completed.Count, "hoàn thành giả không publish event");
            IsFalse(holder.IsCompleted, "lột camo ra lớp Hidden => park không complete");
            AreEqual(OtherTrueColor, holder.Movers[0].ColorId, "slot 0 (index < 2) reveal ra màu thật");
            AreEqual(-1, holder.Movers[3].ColorId, "slot 3 vẫn còn lớp Hidden");
        }

        private static void NormalParkStillCompletes()
        {
            var holder = BuildHolder(2, 2, null, MoverDataOf(TrueColor), MoverDataOf(TrueColor), MoverDataOf(TrueColor));

            var completed = CaptureCompletions();
            holder.ReceiveMover(BuildMover(TrueColor), 0);
            holder.CompleteReceive();

            AreEqual(1, completed.Count, "park thường vẫn publish HolderCompletedEvent");
            AreEqual(TrueColor, completed[0].CompletedColor, "màu hoàn thành đúng");
            IsTrue(holder.IsCompleted, "park thường giữ trạng thái complete");
        }

        // ===================== Helpers =====================

        private static MechanicEntry Entry(MechanicType type, string data) =>
            new() { mechanicType = (int)type, mechanicData = data };

        private static MechanicEntry Camo(int camoColorId, bool countsAsCompletion = false) =>
            Entry(MechanicType.Camouflage, JsonUtility.ToJson(new CamouflageMetaData
            {
                camoColorId = camoColorId,
                countsAsCompletion = countsAsCompletion
            }));

        private static MoverData MoverDataOf(int trueColorId, params MechanicEntry[] mechanics)
        {
            return new MoverData
            {
                colorId = trueColorId,
                metaData = mechanics == null || mechanics.Length == 0
                    ? string.Empty
                    : Newtonsoft.Json.JsonConvert.SerializeObject(mechanics)
            };
        }

        private static Mover BuildMover(int trueColorId, params MechanicEntry[] mechanics)
        {
            var mover = new Mover(MoverDataOf(trueColorId, mechanics), null);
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

        private static List<HolderCompletedEvent> CaptureCompletions()
        {
            var captured = new List<HolderCompletedEvent>();
            Eject.GetService<IEventBus>().Subscribe<HolderCompletedEvent>(e => captured.Add(e));
            return captured;
        }

        private static void Peel(Mover mover)
        {
            foreach (var mod in mover.Modifiers)
            {
                if (mod is CamouflageMoverModifier camo) camo.Peel();
            }
            mover.NotifyOuterMaskRemoved();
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
