using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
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

        private readonly List<LeaderboardItem> visibleItems =
            new();

        private List<LeaderboardData> datas;

        private float spacing = 0;

        private float itemHeight;

        private int poolSize;

        private int myRankIndex = -1;

        private bool initialized;

        private const float VisibleMargin = 50f;

        private void Start()
        {
            if (useFakeDataOnStart)
                DataProcess(GenerateFakeData());
        }

        public void SetData(List<LeaderboardEntry> entries)
        {
            DataProcess(LeaderboardEntryMapper.ToDataList(entries));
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
            // Sort descending by score
            leaderboardDatas.Sort((a, b) => b.Score.CompareTo(a.Score));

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
                itemHeight =
                    ((RectTransform)itemPrefab.transform).rect.height + spacing;

                float viewportHeight =
                    scrollRect.viewport.rect.height;

                poolSize =
                    Mathf.CeilToInt(viewportHeight / itemHeight) + 4;

                poolSize =
                    Mathf.Min(poolSize, datas.Count);

                CreatePool();

                scrollRect.onValueChanged.AddListener(OnScroll);

                initialized = true;
            }

            scrollRect.content.sizeDelta =
                new Vector2(
                    scrollRect.content.sizeDelta.x,
                    datas.Count * itemHeight);

            // Force re-Setup on next refresh (scores/ranks may have changed since last open)
            for (int i = 0; i < visibleItems.Count; i++)
                visibleItems[i].DataIndex = -1;

            RefreshVisibleItems();
        }

        private void CreatePool()
        {
            itemPrefab.gameObject.SetActive(false);

            for (int i = 0; i < poolSize; i++)
            {
                LeaderboardItem item =
                    Instantiate(
                        itemPrefab,
                        scrollRect.content);

                item.gameObject.SetActive(true);

                item.DataIndex = -1;

                visibleItems.Add(item);
            }
        }

        private void FindMyRank()
        {
            myRankIndex = -1;

            for (int i = 0; i < datas.Count; i++)
            {
                if (datas[i].IsMe)
                {
                    myRankIndex = i;

                    myRankTop.Setup(datas[i]);
                    myRankBottom.Setup(datas[i]);

                    break;
                }
            }
        }

        private void OnScroll(Vector2 value)
        {
            RefreshVisibleItems();
        }

        private void RefreshVisibleItems()
        {
            float scrollY =
                Mathf.Max(
                    0,
                    scrollRect.content.anchoredPosition.y);

            int firstVisibleIndex =
                Mathf.FloorToInt(scrollY / itemHeight);

            firstVisibleIndex =
                Mathf.Max(0, firstVisibleIndex);

            for (int i = 0; i < visibleItems.Count; i++)
            {
                int dataIndex =
                    firstVisibleIndex + i;

                LeaderboardItem item =
                    visibleItems[i];

                if (dataIndex >= datas.Count)
                {
                    item.gameObject.SetActive(false);
                    continue;
                }

                item.gameObject.SetActive(true);

                item.RectTransform.anchoredPosition =
                    new Vector2(
                        0,
                        -dataIndex * itemHeight);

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
            if (myRankIndex < 0) return;

            float scrollY = scrollRect.content.anchoredPosition.y;

            float viewportHeight = scrollRect.viewport.rect.height;

            float viewportTop = scrollY;

            float viewportBottom = scrollY + viewportHeight;

            float myTop = myRankIndex * itemHeight;

            float myBottom = myTop + itemHeight;

            // User rank nằm hoàn toàn trong viewport
            bool fullyVisible = myTop >= viewportTop && myBottom <= viewportBottom + spacing;

            if (fullyVisible)
            {
                myRankTop.gameObject.SetActive(false);
                myRankBottom.gameObject.SetActive(false); return;
            }

            // Item bắt đầu vượt khỏi mép trên
            if (myTop < viewportTop)
            {
                myRankTop.gameObject.SetActive(true);
                myRankBottom.gameObject.SetActive(false);
            }

            // Item bắt đầu vượt khỏi mép dưới
            else
            {
                myRankTop.gameObject.SetActive(false);
                myRankBottom.gameObject.SetActive(true);
            }
        }                                                                                                                                                                                                                                                                                                      // }

        public void ScrollToMyRank()
        {
            if (myRankIndex < 0)
                return;

            float viewportHeight =
                scrollRect.viewport.rect.height;

            float targetY =
                myRankIndex * itemHeight
                - viewportHeight * 0.5f
                + itemHeight * 0.5f;

            float maxY =
                scrollRect.content.rect.height
                - viewportHeight;

            targetY =
                Mathf.Clamp(
                    targetY,
                    0,
                    maxY);

            scrollRect.content.anchoredPosition =
                new Vector2(
                    0,
                    targetY);

            RefreshVisibleItems();
        }

        private List<LeaderboardData> GenerateFakeData()
        {
            List<LeaderboardData> list = new();

            for (int i = 0; i < 1000; i++)
            {
                list.Add(new LeaderboardData
                {
                    UserName = $"Player {i + 1}",
                    Score = Random.Range(0, 100000),
                    Avatar = AvatarDatabase.GetAvatar(Random.Range(1, 11))
                });
            }

            // Sort descending by score
            list.Sort((a, b) => b.Score.CompareTo(a.Score));

            // Recalculate rank
            for (int i = 0; i < list.Count; i++)
            {
                list[i].Rank = i + 1;
            }

            // Me
            list[49].IsMe = true;
            list[49].UserName = "Me";

            return list;
        }
    }
}