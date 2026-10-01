using System.Collections.Generic;

namespace Games.Modules.GameFlow
{
    public class RewardTargetRegistry : IRewardTargetRegistry
    {
        private readonly Dictionary<RewardTargetId, List<RewardTargetAnchor>> _anchors = new();

        public void Register(RewardTargetId id, RewardTargetAnchor anchor)
        {
            if (id == RewardTargetId.None || anchor == null)
                return;

            List<RewardTargetAnchor> list = GetList(id);
            list.Remove(anchor);
            list.Add(anchor);
        }

        public void Unregister(RewardTargetId id, RewardTargetAnchor anchor)
        {
            if (_anchors.TryGetValue(id, out var list))
                list.Remove(anchor);
        }

        // Cùng một id có thể có nhiều anchor cùng tồn tại (Coin/Life prefab dùng ở cả Home,
        // Shop và popup in-game). Giữ danh sách rồi lấy anchor còn sống gần nhất, nếu chỉ giữ
        // một slot thì popup đóng lại sẽ xoá luôn anchor của Home và fly mất đích im lặng.
        public bool TryGet(RewardTargetId id, out RewardTargetAnchor anchor)
        {
            anchor = null;

            if (!_anchors.TryGetValue(id, out var list))
                return false;

            for (int i = list.Count - 1; i >= 0; i--)
            {
                RewardTargetAnchor candidate = list[i];
                if (candidate == null)
                {
                    list.RemoveAt(i);
                    continue;
                }

                if (!candidate.gameObject.activeInHierarchy)
                    continue;

                anchor = candidate;
                return true;
            }

            return false;
        }

        private List<RewardTargetAnchor> GetList(RewardTargetId id)
        {
            if (!_anchors.TryGetValue(id, out var list))
            {
                list = new List<RewardTargetAnchor>();
                _anchors[id] = list;
            }

            return list;
        }
    }
}
