using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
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
        public const int MaxLevelIndex = -1;
        public const int RepeatMinLevelIndex = 20;
        public const float ReadyTimeoutSeconds = 3f;

        // Property chứ không phải const: dùng const trực tiếp trong if thì mọi nhánh thành hằng số
        // biên dịch và trình biên dịch kêu unreachable code khi cổng tắt.
        private static bool ContentCapped => MaxLevelIndex > 0;

        // Đồng bộ có chủ đích: LevelSlideController cần board dựng xong ngay trong frame onArrived,
        // một await ở giữa làm camera đứng lại ở vị trí visual. Mọi chờ mạng gom vào EnsureReady.
        public static LevelData Load(int levelIndex)
        {
            int playable = ToPlayablePosition(levelIndex);
            int pos = ToPosition(playable);
            if (pos > 0 && LiveOps.Levels.TryGetCached(pos, out LevelData cached) && cached != null)
            {
                return cached;
            }

            WarnIfSilentlyBundled(pos);
            return LoadBundled(playable);
        }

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

        public static void NotifyPlayerAt(int levelIndex)
        {
            int pos = ToPosition(ToPlayablePosition(levelIndex));
            if (pos > 0)
            {
                LiveOps.Levels.SetPlayerPosition(pos);
            }
        }

        // Cổng đặt ở biên có UI che. Blob đã cache thì không yield lần nào — cùng frame, y hệt
        // luồng khi chưa có SDK; hết ReadyTimeoutSeconds thì chơi bundled chứ không treo màn.
        public static IEnumerator EnsureReady(int levelIndex, Action onReady)
        {
            float deadline = Time.realtimeSinceStartup + ReadyTimeoutSeconds;

            // Chờ Init ở ĐÂY chỉ còn một lý do: ToPosition cần trần lineup (LiveOps.Levels.Count) để
            // clamp. Phần chờ thật — Init, activation đang bay, tải blob — nay nằm trong cổng của
            // SDK bên dưới và dùng chung đúng ngân sách này.
            while (!LiveOps.IsInitialized && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            int playable = ToPlayablePosition(levelIndex);
            int pos = ToPosition(playable);
            if (pos <= 0 && playable > 0)
            {
                // ⭐ Count == 0 (lần mở app đầu, mạng chậm: Init trả về bằng default trong code còn
                // lineup thì đang trên đường về). ToPosition trả 0, và TRƯỚC ĐÂY cổng bị bỏ hẳn ở
                // đúng ca cần nó nhất: board dựng từ Resources, rồi vài giây sau activation về và
                // GetInfo bắt đầu khai (level_id, rev) cho một bản player KHÔNG hề chơi — chơi một
                // đằng ghi một nẻo, đúng cái cả cơ chế cam kết sinh ra để đóng.
                // Chốt ở `playable` vì đó chính là vị trí LevelAnalyticsTracker.Ref sẽ hỏi; nếu
                // lineup kịp về trong ngân sách thì ToPosition ở LevelLoader.Load cũng ra đúng số đó
                // (clamp không cắt khi playable ≤ Count).
                pos = playable;
            }
            if (pos > 0)
            {
                // Báo vị trí ở cổng chứ không lúc đọc: prefetch pos+1..pos+N chạy nền suốt màn này
                // nên tới màn kế blob đã sẵn. Gọi lúc đọc thì prefetch luôn trễ hơn level đang cần.
                LiveOps.Levels.SetPlayerPosition(pos);

                // ⭐ Một lời gọi thay cho IsInitialized + TryGetCached + GetAsync ghép tay. Cách ghép
                // tay ăn đúng một cuộc đua: activation của SDK rơi vào khe giữa cổng này và
                // LevelLoader.Load ở GameplayBoostrap thì board dựng từ một lineup, còn level_rev
                // trong analytics stamp theo lineup kia. Cổng của SDK chờ nốt activation đang bay rồi
                // CHỐT vị trí này lại, nên hai bên không thể nói khác nhau nữa.
                float left = deadline - Time.realtimeSinceStartup;
                Task<LevelReadyResult> gate = LiveOps.Levels.EnsureReadyAsync(
                    pos, TimeSpan.FromSeconds(Mathf.Max(left, 0f)));
                while (!gate.IsCompleted)
                {
                    yield return null;
                }
                NoteGate(pos, gate);
            }

            onReady?.Invoke();
        }

        // levelIndex LÀ position lineup, cả hai cùng 1-based. 0 = chưa có lineup. Đầu vào phải đã đi
        // qua ToPlayablePosition — trần nội dung là việc của cổng đó, ở đây chỉ còn trần của lineup.
        // Trần lấy max để lineup ngắn hơn build không kéo tụt player đang ở level cao.
        private static int ToPosition(int levelIndex)
        {
            int count = LiveOps.Levels.Count;
            if (count <= 0) return 0;

            int ceiling = ContentCapped ? Mathf.Max(count, MaxLevelIndex) : count;
            return Mathf.Clamp(levelIndex, 1, ceiling);
        }

        // Rơi về bundled là hành vi ĐÚNG khi lineup chưa có vị trí đó (gap, chưa publish, offline lần
        // mở app đầu). Nhưng khi lineup CÓ vị trí đó mà content chưa về thì player đang chơi một bản
        // khác bản trên console — triệu chứng không thể suy ra từ màn hình.
        //
        // ⚠️ Log này KHÔNG còn là tín hiệu duy nhất: SDK nay tự bắn
        // sdk_diagnostic(level_dropped, "<id>@<rev>:blob_unavailable") cho đúng ca đó, nên ngoài kia
        // cũng đếm được — cái ở đây chỉ để người đang ngồi trước máy dev thấy ngay.
        // ⚠️ Và KHÔNG còn hỏi GetInfo để phân biệt gap nữa: cổng hụt thì SDK cố ý trả null ở đó (nó
        // không khai rev của một bản player không hề chơi), nên hỏi GetInfo là tự bịt miệng mình đúng
        // ca cần nói. Nguồn sự thật nay là status mà cổng đã trả về.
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

        // Kết quả cổng của từng vị trí. Không cần xoá: cam kết của SDK cũng chỉ đổi khi cổng chạy lại
        // cho chính vị trí đó, mà lúc đó dòng này được ghi đè.
        private static readonly Dictionary<int, LevelReadyStatus> _gateStatus =
            new Dictionary<int, LevelReadyStatus>();
        private static readonly HashSet<int> _warnedBundled = new HashSet<int>();

        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        private static void NoteGate(int pos, Task<LevelReadyResult> gate)
        {
            // Cổng không bao giờ throw (contract SDK) — nhưng nếu có, đọc Exception để nó không thành
            // UnobservedTaskException, và coi như "không lấy được".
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
