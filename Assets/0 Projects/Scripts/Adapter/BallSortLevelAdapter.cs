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
    ///
    /// PASSTHROUGH: format level của ballsort là gzip+base64 (GzipStringHelper) — đó là quyết định
    /// của game, nên platform lưu ĐÚNG text đó, không bóc lớp nào. File trong project, file export
    /// ra để upload tay, content trên Console và blob trên CDN đều là cùng một chuỗi. Giải nén chỉ
    /// xảy ra ở Deserialize, tức trong game, bằng codec của game.
    /// </summary>
    public sealed class BallSortLevelAdapter : ILevelAdapter
    {
        private static string LevelsDir => Path.Combine(Application.dataPath, "0 Projects/Resources/Levels");

        public object Deserialize(string content)
            => JsonConvert.DeserializeObject<LevelData>(GzipStringHelper.Decompress(content));

        public IEnumerable<LocalLevel> EnumerateLevels()
        {
            if (!Directory.Exists(LevelsDir)) yield break;

            // Chỉ lấy file tên số TỪ 1 TRỞ LÊN — đúng tập level runtime load được (LevelLoader đọc
            // Levels/{levelIndex}, levelIndex 1-based), nên 0.txt không phải level chơi được: đẩy nó
            // lên platform sẽ chiếm mất position 1 và làm cả lineup lệch một bậc so với số level game.
            // Sort theo số để lineup import lần đầu rơi đúng position = số level.
            var indexed = new List<(int index, string path)>();
            foreach (string path in Directory.GetFiles(LevelsDir, "*.txt"))
            {
                if (int.TryParse(Path.GetFileNameWithoutExtension(path), out int index) && index >= 1)
                {
                    indexed.Add((index, path));
                }
            }

            foreach (var entry in indexed.OrderBy(x => x.index))
            {
                yield return new LocalLevel(entry.index.ToString(), File.ReadAllText(entry.path));
            }
        }

        public void WriteLevel(string localKey, string content)
        {
            Directory.CreateDirectory(LevelsDir);
            File.WriteAllText(Path.Combine(LevelsDir, localKey + ".txt"), content);
        }
    }
}
