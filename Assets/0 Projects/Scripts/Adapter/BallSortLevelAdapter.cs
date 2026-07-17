using System.Collections.Generic;
using System.IO;
using System.Linq;
using BallSort.GameData;
using Newtonsoft.Json;
using UnityEngine;
using VCGames.LiveOps;

namespace BallSort.Adapter
{
    /// <summary>
    /// Cầu nối LiveOps SDK ↔ format level của ballsort.
    /// Runtime chỉ dùng Deserialize; EnumerateLevels/WriteLevel chạy trong Editor (Levels Sync).
    /// File local giữ nguyên gzip+base64 (MapTool + fallback bundled vẫn đọc được);
    /// content trên platform là JSON thuần.
    /// </summary>
    public sealed class BallSortLevelAdapter : ILevelAdapter
    {
        private static string LevelsDir => Path.Combine(Application.dataPath, "0 Projects/Resources/Levels");

        public object Deserialize(string content)
            => JsonConvert.DeserializeObject<LevelData>(content);

        public IEnumerable<LocalLevel> EnumerateLevels()
        {
            if (!Directory.Exists(LevelsDir)) yield break;

            // Chỉ lấy file tên số (1.txt … 150.txt) — đúng tập level runtime cũ load được;
            // sort theo số để lineup import lần đầu đúng thứ tự chơi.
            var indexed = new List<(int index, string path)>();
            foreach (string path in Directory.GetFiles(LevelsDir, "*.txt"))
            {
                if (int.TryParse(Path.GetFileNameWithoutExtension(path), out int index))
                {
                    indexed.Add((index, path));
                }
            }

            foreach (var entry in indexed.OrderBy(x => x.index))
            {
                yield return new LocalLevel(entry.index.ToString(), GzipStringHelper.Decompress(File.ReadAllText(entry.path)));
            }
        }

        public void WriteLevel(string localKey, string content)
        {
            Directory.CreateDirectory(LevelsDir);
            File.WriteAllText(Path.Combine(LevelsDir, localKey + ".txt"), GzipStringHelper.Compress(content));
        }
    }
}
