using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Leaderboard.Tests
{
    public class FloatingPlayerRowTests
    {
        private GameObject rootGo;
        private LoopLeaderboard loop;
        private ScrollRect scrollRect;
        private LeaderboardItem itemPrefab;
        private LeaderboardItem topItem;
        private LeaderboardItem bottomItem;

        [SetUp]
        public void SetUp()
        {
            rootGo = new GameObject("LeaderboardRoot", typeof(RectTransform), typeof(Canvas));
            loop = rootGo.AddComponent<LoopLeaderboard>();

            var scrollGo = new GameObject("ScrollRect", typeof(RectTransform));
            scrollGo.transform.SetParent(rootGo.transform);
            scrollRect = scrollGo.AddComponent<ScrollRect>();

            var viewportGo = new GameObject("Viewport", typeof(RectTransform));
            viewportGo.transform.SetParent(scrollGo.transform);
            var viewportRect = (RectTransform)viewportGo.transform;
            viewportRect.sizeDelta = new Vector2(400, 500);
            scrollRect.viewport = viewportRect;

            var contentGo = new GameObject("Content", typeof(RectTransform));
            contentGo.transform.SetParent(viewportGo.transform);
            var contentRect = (RectTransform)contentGo.transform;
            contentRect.sizeDelta = new Vector2(400, 2000);
            scrollRect.content = contentRect;

            var itemPrefabGo = new GameObject("ItemPrefab", typeof(RectTransform));
            itemPrefabGo.transform.SetParent(rootGo.transform);
            var itemPrefabRect = (RectTransform)itemPrefabGo.transform;
            itemPrefabRect.sizeDelta = new Vector2(400, 100);
            itemPrefab = itemPrefabGo.AddComponent<LeaderboardItem>();

            var topGo = new GameObject("TopItem", typeof(RectTransform));
            topGo.transform.SetParent(rootGo.transform);
            ((RectTransform)topGo.transform).sizeDelta = new Vector2(400, 100);
            topItem = topGo.AddComponent<LeaderboardItem>();

            var bottomGo = new GameObject("BottomItem", typeof(RectTransform));
            bottomGo.transform.SetParent(rootGo.transform);
            ((RectTransform)bottomGo.transform).sizeDelta = new Vector2(400, 100);
            bottomItem = bottomGo.AddComponent<LeaderboardItem>();

            var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            typeof(LoopLeaderboard).GetField("scrollRect", flags)?.SetValue(loop, scrollRect);
            typeof(LoopLeaderboard).GetField("itemPrefab", flags)?.SetValue(loop, itemPrefab);
            typeof(LoopLeaderboard).GetField("myRankTop", flags)?.SetValue(loop, topItem);
            typeof(LoopLeaderboard).GetField("myRankBottom", flags)?.SetValue(loop, bottomItem);
        }

        [TearDown]
        public void TearDown()
        {
            if (rootGo != null)
                Object.DestroyImmediate(rootGo);
        }

        private List<LeaderboardData> CreateTestData(int myIndex)
        {
            var list = new List<LeaderboardData>();
            for (int i = 0; i < 20; i++)
            {
                list.Add(new LeaderboardData
                {
                    Rank = i + 1,
                    UserName = i == myIndex ? "Me" : $"Bot_{i + 1}",
                    Score = 100 - i,
                    CountryCode = "VN",
                    IsMe = i == myIndex
                });
            }
            return list;
        }

        [Test]
        public void FloatingRow_WhenPlayerBelowViewport_ShowsBottomOnly()
        {
            var data = CreateTestData(15);
            loop.Init(data);

            scrollRect.content.anchoredPosition = new Vector2(0, 0);
            typeof(LoopLeaderboard).GetMethod("RefreshVisibleItems", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.Invoke(loop, null);

            Assert.IsFalse(topItem.gameObject.activeSelf);
            Assert.IsTrue(bottomItem.gameObject.activeSelf);
        }

        [Test]
        public void FloatingRow_WhenPlayerAboveViewport_ShowsTopOnly()
        {
            var data = CreateTestData(2);
            loop.Init(data);

            scrollRect.content.anchoredPosition = new Vector2(0, 600);
            typeof(LoopLeaderboard).GetMethod("RefreshVisibleItems", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.Invoke(loop, null);

            Assert.IsTrue(topItem.gameObject.activeSelf);
            Assert.IsFalse(bottomItem.gameObject.activeSelf);
        }

        [Test]
        public void FloatingRow_WhenPlayerPartiallyOrFullyVisible_HidesBoth()
        {
            var data = CreateTestData(8);
            loop.Init(data);

            scrollRect.content.anchoredPosition = new Vector2(0, 600);
            typeof(LoopLeaderboard).GetMethod("RefreshVisibleItems", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.Invoke(loop, null);

            Assert.IsFalse(topItem.gameObject.activeSelf);
            Assert.IsFalse(bottomItem.gameObject.activeSelf);

            scrollRect.content.anchoredPosition = new Vector2(0, 850);
            typeof(LoopLeaderboard).GetMethod("RefreshVisibleItems", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.Invoke(loop, null);

            Assert.IsFalse(topItem.gameObject.activeSelf);
            Assert.IsFalse(bottomItem.gameObject.activeSelf);

            scrollRect.content.anchoredPosition = new Vector2(0, 450);
            typeof(LoopLeaderboard).GetMethod("RefreshVisibleItems", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.Invoke(loop, null);

            Assert.IsFalse(topItem.gameObject.activeSelf);
            Assert.IsFalse(bottomItem.gameObject.activeSelf);
        }

        [Test]
        public void FloatingRow_Click_ScrollsToCenterPlayer()
        {
            var data = CreateTestData(10);
            loop.Init(data);

            scrollRect.content.anchoredPosition = new Vector2(0, 0);
            loop.ScrollToMyRank(false);

            float expectedY = 10 * 100f - 500f * 0.5f + 100f * 0.5f;
            Assert.AreEqual(expectedY, scrollRect.content.anchoredPosition.y, 0.1f);
        }
    }
}
