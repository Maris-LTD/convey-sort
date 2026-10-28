using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Games.Core.Utils;
using Newtonsoft.Json;
using UnityEngine;
using VCGames.LiveOps;

namespace BallSort.GameData
{
    public static class LevelLoader
    {
        // Trần content: level từ MaxLevelIndex + 1 trở lên chưa được kiểm logic nên không phát ra.
        // ĐẶT -1 (hay bất kỳ giá trị ≤ 0) = TẮT HẲN: không bốc lại màn, không kẹp bundled, trần
        // position trả hoàn toàn về LevelProvider.Count. Đó là công tắc chính thức, không phải hack.
        // Bật lại thì game tự chọn nội dung cho MỌI level như trước SDK 2.7.0 — không hỏi luật loop của Console.
        public const int MaxLevelIndex = -1;
        public const int RepeatMinLevelIndex = 20;
        public const float ReadyTimeoutSeconds = 3f;

        // Property chứ không phải const: dùng const trực tiếp trong if thì mọi nhánh thành hằng số
        // biên dịch và trình biên dịch kêu unreachable code khi cổng tắt.
        private static bool ContentCapped => MaxLevelIndex > 0;

        // levelIndex = level người chơi THẤY (số trên màn, số lưu tiến độ) — không kẹp, không tự loop:
        // vượt trần lineup thì chơi nội dung nào là luật loop của Console (SlotFor).
        // Đồng bộ có chủ đích: LevelSlideController cần board dựng xong ngay trong frame onArrived,
        // một await ở giữa làm camera đứng lại ở vị trí visual. Mọi chờ mạng gom vào EnsureReady.
        public static LevelData Load(int levelIndex)
        {
            LevelSlot slot = SlotFor(levelIndex);
            int pos = PositionOf(slot);
            if (pos > 0 && LiveOps.Levels.TryGetCached(pos, out LevelData cached) && cached != null)
            {
                return cached;
            }

            WarnIfSilentlyBundled(pos);
            return slot.Kind == LevelSlotKind.Unmanaged
                ? LoadBundled(ToPlayablePosition(levelIndex))
                // Có slot thì lấy file bundled của chính position đó. Build không mang file ấy (lượt loop vào
                // level Console có mà bộ bundled chưa có, offline chưa tải) ⇒ mapping cũ của game, CHỈ làm fallback.
                : LoadBundled(pos) ?? LoadLegacy(levelIndex);
        }

        /// <summary>
        /// Slot SDK của level hiển thị — CHỈ HỎI (Resolve không khoá, không ghi đĩa), gọi bao nhiêu lần cũng
        /// được (Home đọc levelType, InGameUI, analytics, slide preview). Trong lineup ⇒ chính level đó; vượt
        /// trần ⇒ luật loop đặt trên Console. Unmanaged (chưa có lineup, Console chưa đặt luật, hoặc cổng tạm
        /// MaxLevelIndex đang bật) ⇒ mapping cũ của game.
        /// </summary>
        public static LevelSlot SlotFor(int levelIndex)
            => ContentCapped
                ? new LevelSlot(levelIndex, levelIndex, LevelSlotKind.Unmanaged)
                : LiveOps.Levels.Resolve(levelIndex);

        // Position lineup của nội dung sẽ chơi: slot SDK đã chọn, Unmanaged ⇒ mapping cũ. 0 = chưa có lineup.
        private static int PositionOf(LevelSlot slot)
            => slot.Kind == LevelSlotKind.Unmanaged
                ? ToPosition(ToPlayablePosition(slot.DisplayLevel))
                : slot.Position;

        // CỔNG TẠM: content từ MaxLevelIndex + 1 trở lên chưa được kiểm tra logic nên không được phát,
        // kể cả khi console đã publish tới đó. Clamp trong ToPosition KHÔNG chặn được: Count trả max
        // order của lineup (không phải số lượng), lớn hơn trần nên nhánh LiveOps đi thẳng tới position
        // thật. Vượt trần thì bốc lại một màn đã kiểm trong [RepeatMinLevelIndex, MaxLevelIndex].
        // GỠ CỔNG: đặt MaxLevelIndex = -1 (tắt hẳn, trần về đúng LevelProvider.Count) hoặc nâng lên ≥
        // position cao nhất trên console. Cả hai đều làm nhánh này thành no-op, không phải sửa gì thêm.
        public static int ToPlayablePosition(int levelIndex)
        {
            if (!ContentCapped || levelIndex <= MaxLevelIndex) return levelIndex;

            int span = MaxLevelIndex - RepeatMinLevelIndex + 1;
            if (span <= 1) return MaxLevelIndex;

            // Tất định theo levelIndex, KHÔNG dùng Random: cùng một màn bị Load lại nhiều lần (Home đọc
            // levelType, InGameUI, analytics, slide preview) và cả khi thua chơi lại — random thật thì
            // mỗi lần ra một board khác. Băm để dải 190, 191, 192... không ra thứ tự 20, 21, 22...
            uint h = (uint)levelIndex * 2654435761u;
            h ^= h >> 15;
            h *= 2246822519u;
            h ^= h >> 13;
            return RepeatMinLevelIndex + (int)(h % (uint)span);
        }

        public static LevelType LoadLevelType(int levelIndex) => Load(levelIndex)?.levelType ?? LevelType.Normal;

        /// <summary>
        /// levelType cho UI đứng NGOÀI màn chơi (nút Play ở Home) — KHÔNG lấy level ra chơi. Load ở đây là
        /// TryGetCached, tức bắn exposure + báo SDK người chơi đã vào lineup (đóng van giữa phiên): Home đọc lúc Init
        /// còn chờ mạng thì config/A-B mới về sau đó phải chờ phiên sau.
        /// Phân giải position y như Load (SlotFor → PositionOf, chỉ hỏi). Thứ tự: Levels.TryPeekCached (content mà cổng
        /// KẾ TIẾP sẽ chọn: lineup đang sống, gồm nội dung Console chọn riêng cho máy này nếu blob đã về; không side
        /// effect, không mạng) > đoán theo file bundled như nhánh fallback của Load. Không ưu tiên content cổng đã chốt:
        /// Home không dựng board nào, và nút Play nói về lượt SẮP chơi — cổng của lượt đó phân giải lại từ đầu (sau một
        /// lượt thua, Console có thể đã chọn nội dung khác cho chính level này). Kết quả chỉ để hiển thị.
        /// </summary>
        public static LevelType PeekLevelType(int levelIndex)
        {
            LevelSlot slot = SlotFor(levelIndex);
            int pos = PositionOf(slot);
            if (pos > 0 && LiveOps.Levels.TryPeekCached(pos, out LevelData peeked) && peeked != null) return peeked.levelType;

            // Nhánh LoadLegacy chỉ còn phần bundled: phần TryGetCached của nó cũng là đọc content.
            LevelData bundled = slot.Kind == LevelSlotKind.Unmanaged
                ? LoadBundled(ToPlayablePosition(levelIndex))
                : LoadBundled(pos) ?? LoadBundled(ToPlayablePosition(levelIndex));
            return bundled?.levelType ?? LevelType.Normal;
        }

        // Điểm vào level (Home, vào màn, chơi lại): báo SDK người chơi đang ở level này — prefetch quanh nội
        // dung, và slot có ý kiến thì KHOÁ theo level (Home và màn chơi cùng một board; level lớn hơn lần trước
        // = level trước đã thắng). Chỉ gọi cho level người chơi sắp chơi, không cho ô xem trước.
        public static void NotifyPlayerAt(int levelIndex)
        {
            SetPlayerPosition(SlotFor(levelIndex));
        }

        // Unmanaged = SDK không có ý kiến ⇒ position cũ của game, như trước SDK 2.7.0.
        private static void SetPlayerPosition(LevelSlot slot)
        {
            if (slot.Kind != LevelSlotKind.Unmanaged)
            {
                LiveOps.Levels.SetPlayerPosition(slot);
                return;
            }

            int pos = PositionOf(slot);
            if (pos > 0)
            {
                LiveOps.Levels.SetPlayerPosition(pos);
            }
        }

        // Cổng đặt ở biên có UI che. Blob đã cache thì không yield lần nào — cùng frame, y hệt
        // luồng khi chưa có SDK; hết ReadyTimeoutSeconds thì chơi bundled chứ không treo màn.
        // Một lời gọi cổng SDK thay cho IsInitialized + TryGetCached + GetAsync ghép tay: cách cũ để
        // activation chen vào khe giữa cổng và Load, board dựng bằng lineup này còn level_rev stamp theo
        // lineup kia. Cổng SDK chờ nốt activation rồi CHỐT nội dung của position đó lại.
        // Mỗi lần gọi phân giải LẠI từ đầu trên lineup đang sống (SDK 2.11) — chơi lại cũng phải qua đây mới nhận
        // bản mới. Board luôn dựng SAU cổng (Load lúc PlayLevelEvent), nên luôn là bản vừa chốt.
        public static IEnumerator EnsureReady(int levelIndex, Action onReady)
        {
            float deadline = Time.realtimeSinceStartup + ReadyTimeoutSeconds;

            LevelSlot slot = SlotFor(levelIndex);
            if (!ContentCapped)
            {
                // Cổng theo slot TRƯỚC, kể cả khi slot là Unmanaged: SDK chờ Init (cùng ngân sách) rồi CHỐT level
                // này — khoá slot theo level, level lớn hơn lần trước = level trước đã thắng, ghi nhận máy đã vượt
                // trần lúc Console chưa đặt luật (luật lên sau không bỏ qua level nào của họ) — và phân giải lại
                // nếu lineup vừa về. Báo vị trí ở cổng chứ không lúc đọc: prefetch chạy nền suốt màn này.
                SetPlayerPosition(slot);
                Task<LevelReadyResult> gate = LiveOps.Levels.EnsureReadyAsync(slot, Remaining(deadline));
                while (!gate.IsCompleted)
                {
                    yield return null;
                }

                if (gate.Status == TaskStatus.RanToCompletion)
                {
                    slot = gate.Result.Slot;
                }
                if (slot.Kind != LevelSlotKind.Unmanaged)
                {
                    NoteGate(slot.Position, gate);
                }
            }
            else
            {
                // Cổng tạm đang bật: chờ Init chỉ để ToPosition có trần lineup (Count) mà clamp.
                while (!LiveOps.IsInitialized && Time.realtimeSinceStartup < deadline)
                {
                    yield return null;
                }
            }

            if (slot.Kind == LevelSlotKind.Unmanaged)
            {
                // SDK không có ý kiến ⇒ trọn cổng cũ theo position cũ, trong phần còn lại của CÙNG trần.
                int playable = ToPlayablePosition(levelIndex);
                int pos = ToPosition(playable);
                if (pos <= 0 && playable > 0)
                {
                    // Count == 0 (lần mở app đầu, lineup chưa về): ToPosition trả 0 nên cổng bị bỏ đúng
                    // ca cần nhất — board dựng từ Resources, rồi activation về sau lại khai (level_id,
                    // rev) cho bản player không hề chơi. Chốt ở `playable` vì đó là vị trí Ref() sẽ hỏi.
                    pos = playable;
                }
                if (pos > 0)
                {
                    LiveOps.Levels.SetPlayerPosition(pos);
                    Task<LevelReadyResult> legacy = LiveOps.Levels.EnsureReadyAsync(pos, Remaining(deadline));
                    while (!legacy.IsCompleted)
                    {
                        yield return null;
                    }
                    NoteGate(pos, legacy);
                }
            }

            // Gọi LẠI sau cổng: lần trên có thể rơi vào lúc chưa có lineup → cửa sổ prefetch màn kế không mở.
            SetPlayerPosition(slot);

            onReady?.Invoke();
        }

        private static TimeSpan Remaining(float deadline)
            => TimeSpan.FromSeconds(Mathf.Max(0f, deadline - Time.realtimeSinceStartup));

        // levelIndex LÀ position lineup, cả hai cùng 1-based. 0 = chưa có lineup. Đầu vào phải đã đi
        // qua ToPlayablePosition — trần nội dung là việc của cổng đó, ở đây chỉ còn trần của lineup.
        // Trần lấy max để lineup ngắn hơn build không kéo tụt player đang ở level cao.
        // Đây là mapping CŨ (vượt trần lineup = chơi mãi level cuối): chỉ còn chạy khi SDK trả Unmanaged,
        // và làm fallback cho lượt loop mà build không mang file bundled của position đó.
        private static int ToPosition(int levelIndex)
        {
            int count = LiveOps.Levels.Count;
            if (count <= 0) return 0;

            int ceiling = ContentCapped ? Mathf.Max(count, MaxLevelIndex) : count;
            return Mathf.Clamp(levelIndex, 1, ceiling);
        }

        // Luồng đọc của mapping cũ, cho lượt có slot mà build không mang file bundled của position đó.
        private static LevelData LoadLegacy(int levelIndex)
        {
            int playable = ToPlayablePosition(levelIndex);
            int pos = ToPosition(playable);
            if (pos > 0 && LiveOps.Levels.TryGetCached(pos, out LevelData cached) && cached != null)
            {
                return cached;
            }

            return LoadBundled(playable);
        }

        // Rơi về bundled là ĐÚNG khi lineup không có vị trí đó (gap, chưa publish, offline lần mở app
        // đầu). Nhưng lineup CÓ mà content chưa về thì player đang chơi khác bản trên console —
        // không nhìn màn hình mà suy ra được. Ngoài log này, SDK cũng bắn
        // sdk_diagnostic(level_dropped, "<id>@<rev>:blob_unavailable") cho đúng ca đó.
        // Phân biệt gap bằng status của cổng, KHÔNG hỏi GetInfo: cổng hụt thì SDK cố ý trả null ở đó.
        // Mỗi vị trí chỉ kêu một lần: Home đọc lại levelType liên tục, không lọc thì log thành rác.
        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        private static void WarnIfSilentlyBundled(int pos)
        {
            if (pos <= 0 || !LiveOps.IsInitialized) return;

            bool gated = _gateStatus.TryGetValue(pos, out LevelReadyStatus status);
            if (gated && status == LevelReadyStatus.NoContent) return;      // gap thật — bundled là đúng
            if (!gated && LiveOps.Levels.GetInfo(pos) == null) return;      // chưa qua cổng: gap thật
            if (!_warnedBundled.Add(pos)) return;

            string cause;
            if (!gated)
            {
                cause = "đường vào màn này đã bỏ qua cổng LevelLoader.EnsureReady.";
            }
            else if (status == LevelReadyStatus.NotInitialized)
            {
                cause = $"LiveOps.Init chưa xong trong {ReadyTimeoutSeconds}s.";
            }
            else
            {
                cause = $"cổng đã chạy nhưng hết {ReadyTimeoutSeconds}s vẫn chưa lấy được content — " +
                        "nghi mạng/CDN (soi sdk_diagnostic level_dropped:blob_unavailable trên Analytics).";
            }

            Debug.LogWarning($"[LevelLoader] position {pos} CÓ trong lineup nhưng content chưa về → " +
                             $"đang chơi level bundled trong project, không phải bản trên console. Vì {cause}");
        }

        // Kết quả cổng theo vị trí. Không cần xoá: cam kết SDK chỉ đổi khi cổng chạy lại cho chính
        // vị trí đó, và lúc ấy dòng này bị ghi đè.
        private static readonly Dictionary<int, LevelReadyStatus> _gateStatus =
            new Dictionary<int, LevelReadyStatus>();
        private static readonly HashSet<int> _warnedBundled = new HashSet<int>();

        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        private static void NoteGate(int pos, Task<LevelReadyResult> gate)
        {
            // Cổng không throw (contract SDK), nhưng vẫn đọc Exception để khỏi thành
            // UnobservedTaskException — và coi như "không lấy được".
            LevelReadyStatus status = LevelReadyStatus.Unavailable;
            if (gate.Status == TaskStatus.RanToCompletion) status = gate.Result.Status;
            else if (gate.Exception != null) Debug.LogError($"[LevelLoader] cổng lỗi: {gate.Exception}");

            _gateStatus[pos] = status;
            _warnedBundled.Remove(pos); // cổng chạy lại = tình huống mới, cho phép kêu lại một lần
        }

        // Domain reload tắt trong Editor thì static sống xuyên các lần bấm Play → reset tường minh,
        // nếu không lần Play thứ hai sẽ im lặng đúng cái nó sinh ra để nói.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _warnedBundled.Clear();
            _gateStatus.Clear();
        }

        private static LevelData LoadBundled(int levelIndex)
        {
            int loadIndex = ContentCapped ? Mathf.Min(levelIndex, MaxLevelIndex) : levelIndex;

            var levelAsset = Resources.Load<TextAsset>($"Levels/{loadIndex}");
            if (levelAsset == null) return null;

            try
            {
                var decompressed = GzipStringHelper.Decompress(levelAsset.text);
                return JsonConvert.DeserializeObject<LevelData>(decompressed);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[LevelLoader] Failed to decompress/deserialize bundled level {loadIndex}: {ex.Message}");
                return null;
            }
        }
    }
}
