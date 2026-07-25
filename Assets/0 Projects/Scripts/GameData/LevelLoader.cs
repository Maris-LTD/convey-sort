using System;
using System.Collections;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using VCGames.LiveOps;

namespace BallSort.GameData
{
    /// <summary>
    /// Nguồn level duy nhất của game: lineup LiveOps (platform) trước,
    /// fallback về level đóng gói trong build (Resources/Levels) khi chưa có lineup.
    ///
    /// LUỒNG GAME LÀ ĐỒNG BỘ — Load() không bao giờ chờ. Mọi việc chờ mạng gom vào EnsureReady():
    /// một cổng coroutine đặt ở biên đã có UI che (vào màn, thắng màn trước khi slide), chạy XONG
    /// rồi luồng dựng board mới bắt đầu. Đừng đưa await vào giữa chuỗi dựng board: LevelSlideController
    /// dựa vào việc onArrived dựng level thật và đặt lại camera NGAY trong frame đó, trước khi visual
    /// transition bị xoá — một await ở giữa làm camera đứng lại ở vị trí visual (lệch nguyên màn hình).
    ///
    /// Cổng chạy trước cũng là thứ giữ cho slide và boostrap không lệch dữ liệu: sau EnsureReady blob
    /// đã nằm trên đĩa, nên mọi Load() cho cùng position đều trả về đúng một level — thay vì kẻ đọc
    /// bundled người đọc platform rồi tính framing camera trên hai kích thước board khác nhau.
    /// </summary>
    public static class LevelLoader
    {
        /// <summary>Level cao nhất có trong build — dùng cho đường fallback bundled và cho trần clamp.</summary>
        public const int MaxLevelIndex = 179;

        /// <summary>
        /// Trần chờ blob ở cổng. Hết giờ thì chơi bằng bundled chứ không treo màn — nhờ prefetch thì
        /// đường chờ thật gần như chỉ xảy ra ở first install / offline.
        /// </summary>
        public const float ReadyTimeoutSeconds = 3f;

        /// <summary>
        /// Bản sync — chỉ đọc cache đĩa (level đang chơi và các level kế luôn sẵn nhờ prefetch),
        /// fallback bundled. Giữ nguyên semantics cũ cho các caller đọc levelType.
        /// </summary>
        public static LevelData Load(int levelIndex)
        {
            int pos = ToPosition(levelIndex);
            if (pos > 0 && LiveOps.Levels.TryGetCached(pos, out LevelData cached) && cached != null)
            {
                return cached;
            }

            return LoadBundled(levelIndex);
        }

        /// <summary>
        /// levelType cho analytics — null-safe. Khi cả cache lẫn bundled đều không có (level thiếu/
        /// hỏng), trả LevelType.Normal (mặc định của LevelData) thay vì để chuỗi Load(i).levelType
        /// ném NullReferenceException.
        /// </summary>
        public static LevelType LoadLevelType(int levelIndex) => Load(levelIndex)?.levelType ?? LevelType.Normal;

        /// <summary>
        /// Báo cho SDK biết player đang đứng ở đâu để prefetch chạy nền, KHÔNG chờ gì cả.
        /// Dùng ở những chỗ biết vị trí nhưng chưa vào màn — điển hình là lúc ngồi Home: không có
        /// lời gọi này thì suốt thời gian ở Home không có gì được tải trước, và cú bấm Play đầu tiên
        /// phải chờ mạng ngay tại cổng.
        /// </summary>
        public static void NotifyPlayerAt(int levelIndex)
        {
            int pos = ToPosition(levelIndex);
            if (pos > 0)
            {
                LiveOps.Levels.SetPlayerPosition(pos);
            }
        }

        /// <summary>
        /// Cổng async duy nhất: bảo đảm blob của level nằm sẵn trên đĩa rồi mới gọi onReady, để phần
        /// còn lại của luồng đọc bằng Load() đồng bộ.
        ///
        /// Blob đã cache (trường hợp thường, nhờ prefetch) thì coroutine không yield lần nào —
        /// StartCoroutine chạy thẳng tới onReady trong cùng frame, tức luồng y hệt khi chưa có SDK.
        /// Chỉ khi thật sự thiếu blob mới có frame chờ, và nơi đặt cổng đều đang có UI che.
        /// </summary>
        public static IEnumerator EnsureReady(int levelIndex, Action onReady)
        {
            int pos = ToPosition(levelIndex);
            if (pos > 0)
            {
                // Báo vị trí Ở CỔNG (sớm) chứ không lúc đọc level: SDK prefetch pos+1..pos+N chạy nền
                // suốt lúc player đang chơi màn này, nên tới lượt màn kế thì blob đã sẵn và cổng không
                // phải chờ. Gọi lúc đọc thì prefetch luôn trễ hơn chính level đang cần.
                LiveOps.Levels.SetPlayerPosition(pos);

                if (!LiveOps.Levels.TryGetCached(pos, out LevelData _))
                {
                    // GetAsync không bao giờ throw (contract SDK): gap/offline/hỏng → default, và
                    // Load() phía sau tự rơi về bundled. Ở đây chỉ cần chờ nó xong hoặc hết giờ.
                    Task<LevelData> fetch = LiveOps.Levels.GetAsync<LevelData>(pos);
                    float deadline = Time.realtimeSinceStartup + ReadyTimeoutSeconds;
                    while (!fetch.IsCompleted && Time.realtimeSinceStartup < deadline)
                    {
                        yield return null;
                    }
                }
            }

            onReady?.Invoke();
        }

        /// <summary>
        /// levelIndex LÀ position lineup — cả hai đều 1-based, không quy đổi. 0 = chưa có lineup.
        ///
        /// Trần clamp = max(lineup, bundled) chứ không phải riêng lineup: nếu lineup công bố ngắn hơn
        /// số level trong build thì player đang ở level cao KHÔNG được kéo tụt về cuối lineup. Position
        /// vượt lineup là gap hợp lệ — TryGetCached/GetAsync trả rỗng và Load() rơi về đúng level bundled.
        /// </summary>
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
