using System;
using System.Collections;
using Games.Core.Utils;
using Newtonsoft.Json;
using UnityEngine;

namespace BallSort.GameData
{
    public static class LevelLoader
    {
        public const int MaxBundledLevels = 303;
        public const int RepeatMinLevelIndex = 20;

        public static LevelData Load(int levelIndex)
        {
            int playable = ToPlayablePosition(levelIndex);
            var data = LoadBundled(playable);
            if (data == null && playable != 1)
            {
                data = LoadBundled(1);
            }
            return data;
        }

        public static int ToPlayablePosition(int levelIndex)
        {
            if (levelIndex <= 0) return 1;
            if (levelIndex <= MaxBundledLevels) return levelIndex;

            int span = MaxBundledLevels - RepeatMinLevelIndex + 1;
            if (span <= 1) return MaxBundledLevels;

            uint h = (uint)levelIndex * 2654435761u;
            h ^= h >> 15;
            h *= 2246822519u;
            h ^= h >> 13;
            return RepeatMinLevelIndex + (int)(h % (uint)span);
        }

        public static LevelType LoadLevelType(int levelIndex)
        {
            return Load(levelIndex)?.levelType ?? LevelType.Normal;
        }

        public static LevelType PeekLevelType(int levelIndex)
        {
            return LoadLevelType(levelIndex);
        }

        public static void NotifyPlayerAt(int levelIndex)
        {
        }

        public static IEnumerator EnsureReady(int levelIndex, Action onReady)
        {
            onReady?.Invoke();
            yield break;
        }

        private static LevelData LoadBundled(int levelIndex)
        {
            var levelAsset = Resources.Load<TextAsset>($"Levels/{levelIndex}");
            if (levelAsset == null)
            {
                return null;
            }

            try
            {
                var decompressed = GzipStringHelper.Decompress(levelAsset.text);
                return JsonConvert.DeserializeObject<LevelData>(decompressed);
            }
            catch
            {
                return null;
            }
        }
    }
}
