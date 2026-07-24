using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using VCGames.LiveOps;

namespace BallSort.GameData
{
    /// <summary>
    /// Nguồn level duy nhất của game: lineup LiveOps (platform) trước,
    /// fallback về level đóng gói trong build (Resources/Levels) khi chưa có lineup.
    /// </summary>
    public static class LevelLoader
    {
        /// <summary>Level cao nhất có trong build — chỉ dùng cho đường fallback bundled.</summary>
        public const int MaxLevelIndex = 179;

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

        /// <summary>Bản async — blob chưa cache thì tải on-demand; lái prefetch theo vị trí player.</summary>
        public static async Task<LevelData> LoadAsync(int levelIndex)
        {
            int pos = ToPosition(levelIndex);
            if (pos > 0)
            {
                LiveOps.Levels.SetPlayerPosition(pos);

                if (LiveOps.Levels.TryGetCached(pos, out LevelData cached) && cached != null)
                {
                    return cached;
                }

                LevelData remote = await LiveOps.Levels.GetAsync<LevelData>(pos);
                if (remote != null)
                {
                    return remote;
                }
            }

            return LoadBundled(levelIndex);
        }

        /// <summary>
        /// levelIndex LÀ position lineup — cả hai đều 1-based, không quy đổi. Chỉ còn clamp về level
        /// cuối platform có (player vượt quá lineup thì chơi lại level cuối); 0 = chưa có lineup.
        /// </summary>
        private static int ToPosition(int levelIndex)
        {
            int count = LiveOps.Levels.Count;
            if (count <= 0) return 0;

            return Mathf.Clamp(levelIndex, 1, count);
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
