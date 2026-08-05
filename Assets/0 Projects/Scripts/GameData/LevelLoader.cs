using System;
using System.Collections;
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
