using System.Collections.Generic;
using System.IO;
using System.Linq;
using BallSort.GameData;
using Games.Core.Utils;
using Newtonsoft.Json;
using UnityEngine;
using VCGames.LiveOps;

namespace BallSort.Adapter
{
    // Cầu nối LiveOps SDK ↔ format level của game. Platform lưu nguyên chuỗi gzip+base64,
    // không bóc lớp — giải nén chỉ xảy ra ở Deserialize, bằng codec của game.
    public sealed class BallSortLevelAdapter : ILevelAdapter
    {
        private static string LevelsDir => Path.Combine(Application.dataPath, "0 Projects/Resources/Levels");

        public object Deserialize(string content)
            => JsonConvert.DeserializeObject<LevelData>(GzipStringHelper.Decompress(content));

        public IEnumerable<LocalLevel> EnumerateLevels()
        {
            if (!Directory.Exists(LevelsDir)) yield break;

            // Chỉ lấy file tên số từ 1 trở lên: 0.txt không phải level chơi được, đẩy lên platform
            // sẽ chiếm position 1 và làm cả lineup lệch một bậc. Sort để position = số level.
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
