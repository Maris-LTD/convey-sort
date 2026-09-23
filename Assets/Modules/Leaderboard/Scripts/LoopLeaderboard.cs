using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Leaderboard
{
    public class LoopLeaderboard : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private LeaderboardItem itemPrefab;

        [Header("My Rank")]
        [SerializeField] private LeaderboardItem myRankTop;
        [SerializeField] private LeaderboardItem myRankBottom;

        [Header("Top Rank")]
        [SerializeField] private LeaderboardItem[] top_leaderboard;

        [Header("Debug")]
        [SerializeField] private bool useFakeDataOnStart;

        [Header("Settings")]
        [SerializeField] private float bottomOffset = 0f;

        [Inject] private readonly IAvatarProvider avatars;

        private readonly List<LeaderboardItem> visibleItems = new();
        private List<LeaderboardData> datas;
        private float spacing = 0;
        private float itemHeight;
        private int poolSize;
        private int myRankIndex = -1;
        private bool initialized;
        private LeaderboardData myData;

        private void Start()
        {
            if (useFakeDataOnStart)
                DataProcess(LeaderboardTestData.GenerateFakeData(avatars));
        }

        public void SetData(List<LeaderboardEntry> entries)
        {
            DataProcess(LeaderboardEntryMapper.ToDataList(entries, avatars));
        }

        private void OnDestroy()
        {
            if (scrollRect != null)
            {
                scrollRect.onValueChanged.RemoveListener(OnScroll);
            }
        }

        private void DataProcess(List<LeaderboardData> leaderboardDatas)
        {
            leaderboardDatas.Sort((a, b) => a.Rank.CompareTo(b.Rank));

            myData = leaderboardDatas.Find(d => d.IsMe);

            for (int i = 0; i < top_leaderboard.Length; i++)
            {
                top_leaderboard[i].Setup(leaderboardDatas[0]);
                leaderboardDatas.RemoveAt(0);
            }

            Init(leaderboardDatas);
        }

        public void Init(List<LeaderboardData> leaderboardDatas)
        {
            datas = leaderboardDatas;

            FindMyRank();

            if (!initialized)
            {
                itemHeight = ((RectTransform)itemPrefab.transform).rect.height + spacing;
                float viewportHeight = scrollRect.viewport.rect.height;

                poolSize = Mathf.CeilToInt(viewportHeight / itemHeight) + 4;
                poolSize = Mathf.Min(poolSize, datas.Count);

                CreatePool();

                scrollRect.onValueChanged.AddListener(OnScroll);
                initialized = true;
            }

            scrollRect.content.sizeDelta = new Vector2(
                scrollRect.content.sizeDelta.x,
                datas.Count * itemHeight + bottomOffset);

            for (int i = 0; i < visibleItems.Count; i++)
                visibleItems[i].DataIndex = -1;

            RefreshVisibleItems();
        }

        private void CreatePool()
        {
            itemPrefab.gameObject.SetActive(false);

            for (int i = 0; i < poolSize; i++)
            {
                LeaderboardItem item = Instantiate(itemPrefab, scrollRect.content);
                item.gameObject.SetActive(true);
                item.DataIndex = -1;
                visibleItems.Add(item);
            }
        }

        private void FindMyRank()
        {
            myRankIndex = -1;

            if (myData != null)
            {
                myRankTop.Setup(myData);
                myRankBottom.Setup(myData);

                for (int i = 0; i < datas.Count; i++)
                {
                    if (datas[i].IsMe)
                    {
                        myRankIndex = i;
                        break;
                    }
                }
            }
        }

        private void OnScroll(Vector2 value)
        {
            RefreshVisibleItems();
        }

        private void RefreshVisibleItems()
        {
            float scrollY = Mathf.Max(0, scrollRect.content.anchoredPosition.y);
            int firstVisibleIndex = Mathf.FloorToInt(scrollY / itemHeight);
            firstVisibleIndex = Mathf.Max(0, firstVisibleIndex);

            for (int i = 0; i < visibleItems.Count; i++)
            {
                int dataIndex = firstVisibleIndex + i;
                LeaderboardItem item = visibleItems[i];

                if (dataIndex >= datas.Count)
                {
                    item.gameObject.SetActive(false);
                    continue;
                }

                item.gameObject.SetActive(true);
                item.RectTransform.anchoredPosition = new Vector2(0, -dataIndex * itemHeight);

                if (item.DataIndex != dataIndex)
                {
                    item.DataIndex = dataIndex;
                    item.Setup(datas[dataIndex]);
                }
            }

            UpdateMyRankIndicator();
        }

        private void UpdateMyRankIndicator()
        {
            if (myData == null || myRankIndex < 0)
            {
                myRankTop.gameObject.SetActive(false);
                myRankBottom.gameObject.SetActive(false);
                return;
            }

            float scrollY = scrollRect.content.anchoredPosition.y;
            float viewportHeight = scrollRect.viewport.rect.height;
            float viewportTop = scrollY;
            float viewportBottom = scrollY + viewportHeight;
            float myTop = myRankIndex * itemHeight;
            float myBottom = myTop + itemHeight;

            bool fullyVisible = myTop >= viewportTop && myBottom <= viewportBottom + spacing;

            if (fullyVisible)
            {
                myRankTop.gameObject.SetActive(false);
                myRankBottom.gameObject.SetActive(false);
                return;
            }

            if (myTop < viewportTop)
            {
                myRankTop.gameObject.SetActive(true);
                myRankBottom.gameObject.SetActive(false);
            }
            else
            {
                myRankTop.gameObject.SetActive(false);
                myRankBottom.gameObject.SetActive(true);
            }
        }

        /// <summary>Rank hiện tại của mình trên board (theo data đang hiển thị), -1 nếu chưa có.</summary>
        public int MyRank => myData?.Rank ?? -1;

    
        public RectTransform GetMyChestRect()
        {
            LeaderboardItem item = GetMyChestItem();
            return item != null ? item.ChestRect : null;
        }

        public IChestVisual GetMyChest()
        {
            LeaderboardItem item = GetMyChestItem();
            return item != null ? item.Chest : null;
        }

        private LeaderboardItem GetMyChestItem()
        {
            if (myData == null)
                return null;

            int rank = myData.Rank;
            if (rank >= 1 && rank <= top_leaderboard.Length)
                return top_leaderboard[rank - 1];

            if (myRankIndex >= 0)
            {
                Canvas.ForceUpdateCanvases();
                ScrollToMyRank();
                Canvas.ForceUpdateCanvases();

                for (int i = 0; i < visibleItems.Count; i++)
                {
                    if (visibleItems[i].DataIndex == myRankIndex && visibleItems[i].gameObject.activeSelf)
                        return visibleItems[i];
                }
            }


            if (myRankTop != null && myRankTop.gameObject.activeSelf)
                return myRankTop;
            if (myRankBottom != null && myRankBottom.gameObject.activeSelf)
                return myRankBottom;

            return null;
        }

        public RectTransform GetChestRectForRank(int rank)
        {
            LeaderboardItem item = GetItemForRank(rank);
            return item != null ? item.ChestRect : null;
        }

        public IChestVisual GetChestForRank(int rank)
        {
            LeaderboardItem item = GetItemForRank(rank);
            return item != null ? item.Chest : null;
        }

        private LeaderboardItem GetItemForRank(int rank)
        {
            if (top_leaderboard != null && rank >= 1 && rank <= top_leaderboard.Length)
                return top_leaderboard[rank - 1];

            return null;
        }

        public void ScrollToMyRank()
        {
            if (myRankIndex < 0) return;

            float viewportHeight = scrollRect.viewport.rect.height;
            float targetY = myRankIndex * itemHeight - viewportHeight * 0.5f + itemHeight * 0.5f;
            float maxY = scrollRect.content.rect.height - viewportHeight;

            targetY = Mathf.Clamp(targetY, 0, maxY);
            scrollRect.content.anchoredPosition = new Vector2(0, targetY);

            RefreshVisibleItems();
        }
    }
}