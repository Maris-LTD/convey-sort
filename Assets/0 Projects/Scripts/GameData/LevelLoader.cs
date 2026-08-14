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
        public const int MaxLevelIndex = 189;
        public const float ReadyTimeoutSeconds = 3f;

        // Đồng bộ có chủ đích: LevelSlideController cần board dựng xong ngay trong frame onArrived,
        // một await ở giữa làm camera đứng lại ở vị trí visual. Mọi chờ mạng gom vào EnsureReady.
        public static LevelData Load(int levelIndex)
        {
            int pos = ToPosition(levelIndex);
            if (pos > 0 && LiveOps.Levels.TryGetCached(pos, out LevelData cached) && cached != null)
            {
                return cached;
            }

            WarnIfSilentlyBundled(pos);
            return LoadBundled(levelIndex);
        }

        public static LevelType LoadLevelType(int levelIndex) => Load(levelIndex)?.levelType ?? LevelType.Normal;

        public static void NotifyPlayerAt(int levelIndex)
        {
            int pos = ToPosition(levelIndex);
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

            // Init chưa xong thì Count == 0 và cổng tự vô hiệu — player nhận bundled dù lineup đang
            // trên đường về. Chỉ xảy ra ở lần mở app đầu tiên, khi Play scene load nhanh hơn Init.
            while (!LiveOps.IsInitialized && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            int pos = ToPosition(levelIndex);
            if (pos > 0)
            {
                MarkGated(pos);

                // Báo vị trí ở cổng chứ không lúc đọc: prefetch pos+1..pos+N chạy nền suốt màn này
                // nên tới màn kế blob đã sẵn. Gọi lúc đọc thì prefetch luôn trễ hơn level đang cần.
                LiveOps.Levels.SetPlayerPosition(pos);

                if (!LiveOps.Levels.TryGetCached(pos, out LevelData _))
                {
                    Task<LevelData> fetch = LiveOps.Levels.GetAsync<LevelData>(pos);
                    while (!fetch.IsCompleted && Time.realtimeSinceStartup < deadline)
                    {
                        yield return null;
                    }
                }
            }

            onReady?.Invoke();
        }

        // levelIndex LÀ position lineup, cả hai cùng 1-based. 0 = chưa có lineup.
        // Trần lấy max để lineup ngắn hơn build không kéo tụt player đang ở level cao.
        private static int ToPosition(int levelIndex)
        {
            int count = LiveOps.Levels.Count;
            if (count <= 0) return 0;

            return Mathf.Clamp(levelIndex, 1, Mathf.Max(count, MaxLevelIndex));
        }

        // Rơi về bundled là hành vi ĐÚNG khi lineup chưa có vị trí đó (gap, chưa publish, offline lần
        // mở app đầu). Nhưng khi lineup CÓ vị trí đó mà blob chưa nằm trên đĩa thì player đang chơi
        // một bản khác bản trên console — triệu chứng không thể suy ra từ màn hình, nên phải nói ra
        // ở dev build: TryGetCached trả false hoàn toàn im lặng.
        // Tách đúng HAI nguyên nhân vì cách xử lý ngược nhau: chưa từng qua cổng = lỗi code ở đường
        // vào màn, phải sửa; đã qua cổng = hết ReadyTimeoutSeconds, lỗi mạng/CDN, code không sai.
        // Mỗi vị trí chỉ kêu một lần: Home đọc lại levelType liên tục, không lọc thì log thành rác.
        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        private static void WarnIfSilentlyBundled(int pos)
        {
            if (pos <= 0 || !LiveOps.IsInitialized) return;
            if (LiveOps.Levels.GetInfo(pos) == null) return;   // gap thật — bundled là đúng
            if (!_warnedBundled.Add(pos)) return;

            string cause = _gatedPositions.Contains(pos)
                ? $"cổng đã chạy nhưng hết {ReadyTimeoutSeconds}s vẫn chưa tải xong — nghi mạng/CDN."
                : "đường vào màn này đã bỏ qua cổng LevelLoader.EnsureReady.";

            Debug.LogWarning($"[LevelLoader] position {pos} CÓ trong lineup nhưng blob chưa cache → " +
                             $"đang chơi level bundled trong project, không phải bản trên console. Vì {cause}");
        }

        // Vị trí đã đi qua cổng ít nhất một lần. Không cần xoá khỏi set: BlobStore không evict trong
        // phiên, nên "đã gate" luôn đồng nghĩa "đã có cơ hội tải" và không bị cũ đi giữa chừng.
        private static readonly HashSet<int> _gatedPositions = new HashSet<int>();
        private static readonly HashSet<int> _warnedBundled = new HashSet<int>();

        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        private static void MarkGated(int pos) => _gatedPositions.Add(pos);

        // Domain reload tắt trong Editor thì static sống xuyên các lần bấm Play → reset tường minh,
        // nếu không lần Play thứ hai sẽ im lặng đúng cái nó sinh ra để nói.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _warnedBundled.Clear();
            _gatedPositions.Clear();
        }

        private static LevelData LoadBundled(int levelIndex)
        {
            int loadIndex = Mathf.Min(levelIndex, MaxLevelIndex);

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
