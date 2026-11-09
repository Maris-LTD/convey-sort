using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.Leaderboard
{
    public partial class LoopLeaderboard
    {
        public RectTransform GetMyChestRect() => GetMyChestItem()?.ChestRect;
        public IChestVisual GetMyChest() => GetMyChestItem()?.Chest;

        private LeaderboardItem GetMyChestItem()
        {
            if (myData == null) return null;
            if (myRankIndex >= 0)
            {
                Canvas.ForceUpdateCanvases();
                ScrollToMyRank(false);
                Canvas.ForceUpdateCanvases();
                for (int i = 0; i < visibleItems.Count; i++)
                {
                    if (visibleItems[i].DataIndex == myRankIndex && visibleItems[i].gameObject.activeSelf)
                        return visibleItems[i];
                }
            }
            if (myRankTop != null && myRankTop.gameObject.activeSelf) return myRankTop;
            if (myRankBottom != null && myRankBottom.gameObject.activeSelf) return myRankBottom;
            return null;
        }

        public RectTransform GetChestRectForRank(int rank) => GetItemForRank(rank)?.ChestRect;
        public IChestVisual GetChestForRank(int rank) => GetItemForRank(rank)?.Chest;

        private LeaderboardItem GetItemForRank(int rank)
        {
            if (datas == null) return null;
            for (int i = 0; i < visibleItems.Count; i++)
            {
                int idx = visibleItems[i].DataIndex;
                if (idx >= 0 && idx < datas.Count && datas[idx].Rank == rank) return visibleItems[i];
            }
            return null;
        }
    }
}
