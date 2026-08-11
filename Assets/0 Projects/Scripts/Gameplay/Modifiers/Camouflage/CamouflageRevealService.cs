using System.Collections.Generic;
using BallSort.GameData;
using UnityEngine;

namespace BallSort.Gameplay
{
    /// <summary>
    /// Bảng lộ diện tra theo màu ngụy trang, cộng một con trỏ vị trí cho mỗi màu (danh sách trong data là
    /// thứ tự cố định, con trỏ chỉ đánh dấu đã cấp tới đâu). Trạng thái tiêu thụ sống ở đây chứ không ghi vào
    /// <see cref="CamouflageData"/>: <c>LevelLoader.Load</c> trả về instance nằm trong cache của LiveOps
    /// và <c>DontChangeLevelStrategy</c> không clone, nên sửa data sẽ rò rỉ sang lần chơi lại.
    /// <see cref="LoadLevel"/> được gọi mỗi lần dựng board nên mọi lần vào màn đều bắt đầu từ entry 0.
    /// </summary>
    public class CamouflageRevealService : ICamouflageRevealService
    {
        private readonly Dictionary<int, CamouflageData> _groups = new();
        private readonly Dictionary<int, int> _cursor = new();

        public void LoadLevel(List<CamouflageData> data)
        {
            _groups.Clear();
            _cursor.Clear();
            if (data == null) return;

            foreach (var group in data)
            {
                if (group == null) continue;
                if (!_groups.TryAdd(group.colorId, group))
                {
                    Debug.LogError($"[CamouflageRevealService] Trùng camouflageData cho màu {group.colorId}, " +
                                   "chỉ dùng nhóm đầu tiên.");
                    continue;
                }
                _cursor[group.colorId] = 0;
            }
        }

        public bool TryDequeue(int camoColorId, out BallRevealData reveal)
        {
            reveal = null;
            if (!_groups.TryGetValue(camoColorId, out var group)) return false;

            var queue = group.ballRevealData;
            int index = _cursor.TryGetValue(camoColorId, out int c) ? c : 0;

            if (queue == null || index >= queue.Count)
            {
                Debug.LogError($"[CamouflageRevealService] Hàng đợi màu {camoColorId} đã cạn ở entry {index} — " +
                               "ballRevealData ít hơn số camo ball trên map.");
                return false;
            }

            reveal = queue[index];
            _cursor[camoColorId] = index + 1;
            return reveal != null;
        }

        public bool CountsAsCompletion(int camoColorId)
        {
            return _groups.TryGetValue(camoColorId, out var group) && group.countsAsCompletion;
        }
    }
}
