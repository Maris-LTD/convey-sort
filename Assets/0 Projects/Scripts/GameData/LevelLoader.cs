using Newtonsoft.Json;
using UnityEngine;

namespace BallSort.GameData
{
    public static class LevelLoader
    {
        public const int MaxLevelIndex = 150;

        public static LevelData Load(int levelIndex)
        {
            int loadIndex = Mathf.Min(levelIndex, MaxLevelIndex);

            var levelAsset = Resources.Load<TextAsset>($"Levels/{loadIndex}");
            if (levelAsset == null) return null;

            var decompressed = GzipStringHelper.Decompress(levelAsset.text);
            return JsonConvert.DeserializeObject<LevelData>(decompressed);
        }
    }
}
