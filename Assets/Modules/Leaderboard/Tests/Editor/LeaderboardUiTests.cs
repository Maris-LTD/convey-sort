using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Services;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Leaderboard.Tests
{
    public class LeaderboardUiTests
    {
        private sealed class DummyLeaderboardService : ILeaderboardService
        {
            public LeaderboardScope LastScopeLoaded;
            public int LoadCallCount;

            public string PlayerCountry { get; set; } = "US";
            public int PlayerScore => 10;
            public void SetPlayerScore(int score) { }

            public UniTask<List<LeaderboardEntry>> LoadBoardAsync(LeaderboardScope scope = LeaderboardScope.Global)
            {
                LastScopeLoaded = scope;
                LoadCallCount++;
                var list = new List<LeaderboardEntry>
                {
                    new LeaderboardEntry { Rank = 1, UserName = "P1", Score = 15, CountryCode = "US", IsMe = false },
                    new LeaderboardEntry { Rank = 2, UserName = "P2", Score = 12, CountryCode = "JP", IsMe = false },
                    new LeaderboardEntry { Rank = 3, UserName = "Me", Score = 10, CountryCode = "VN", IsMe = true }
                };
                return UniTask.FromResult(list);
            }

            public UniTask<int> GetMyRankAsync(LeaderboardScope scope = LeaderboardScope.Global) => UniTask.FromResult(3);
            public SeasonInfo CurrentSeason => new SeasonInfo();
            public UniTask<SeasonIntro> PrepareSeasonAsync() => UniTask.FromResult(new SeasonIntro());
            public void ClaimSeasonReward(Games.Core.Economy.RewardData[] rewards) { }
            public UniTask<List<LeaderboardEntry>> FindOpponentsAsync() => LoadBoardAsync(LeaderboardScope.Global);
            public UniTask<List<LeaderboardEntry>> LoadEndedBoardAsync() => LoadBoardAsync(LeaderboardScope.Global);
        }

        private sealed class DummyUserData : IGameUserData
        {
            public string UserName => "TestPlayer";
            public int Level => 20;
            public int AvatarId => 0;
            public string WinRate => "100%";
            public int FirstTryWinRate => 100;
            public int HighestWinStreak => 5;
            public int WinStreakCount => 5;
            public void LevelResult(bool isWin, bool firstTryWin) { }
            public bool IsAvatarUnlocked(int avatarId) => true;
            public void ChangeProfile(int avatarId, Sprite avatar, string userName) { }
            public event System.Action<Sprite> OnAvatarChange { add { } remove { } }
            public event System.Action<string> OnNameChange { add { } remove { } }
            public bool HasGoldenProfile => false;
            public void SetGoldenProfile(System.DateTime endTime) { }
            public event System.Action OnProfileStyleChange { add { } remove { } }
        }

        [Test]
        public void CountryFlagHelper_ReturnsKnownFlags()
        {
            var usFlag = CountryFlagHelper.GetFlag("US");
            Assert.IsNotNull(usFlag);
            Assert.AreEqual("Icon_Flag_usa", usFlag.name);

            var jpFlag = CountryFlagHelper.GetFlag("JP");
            Assert.IsNotNull(jpFlag);
            Assert.AreEqual("Icon_Flag_jpn", jpFlag.name);

            var fallback = CountryFlagHelper.GetFlag("NON_EXISTING");
            Assert.IsNull(fallback);
        }

        [Test]
        public void LeaderboardItem_Setup_ConfiguresVisualsAndHighlights()
        {
            var go = new GameObject("TestItem");
            var item = go.AddComponent<LeaderboardItem>();

            var txtRankGo = new GameObject("Rank", typeof(TextMeshProUGUI));
            txtRankGo.transform.SetParent(go.transform);
            var txtRank = txtRankGo.GetComponent<TextMeshProUGUI>();

            var txtNameGo = new GameObject("Name", typeof(TextMeshProUGUI));
            txtNameGo.transform.SetParent(go.transform);
            var txtName = txtNameGo.GetComponent<TextMeshProUGUI>();

            var txtScoreGo = new GameObject("Score", typeof(TextMeshProUGUI));
            txtScoreGo.transform.SetParent(go.transform);
            var txtScore = txtScoreGo.GetComponent<TextMeshProUGUI>();

            var highlightGo = new GameObject("Highlight");
            highlightGo.transform.SetParent(go.transform);

            var badgeGo = new GameObject("Badge", typeof(Image));
            badgeGo.transform.SetParent(go.transform);
            var imgBadge = badgeGo.GetComponent<Image>();

            var flagGo = new GameObject("Flag", typeof(Image));
            flagGo.transform.SetParent(go.transform);
            var imgFlag = flagGo.GetComponent<Image>();

            var countryCodeGo = new GameObject("Code", typeof(TextMeshProUGUI));
            countryCodeGo.transform.SetParent(go.transform);
            var txtCode = countryCodeGo.GetComponent<TextMeshProUGUI>();

            var dummySprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), Vector2.zero);

            var flagsField = typeof(LeaderboardItem).GetField("txtRank", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            flagsField?.SetValue(item, txtRank);
            typeof(LeaderboardItem).GetField("txtName", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(item, txtName);
            typeof(LeaderboardItem).GetField("txtScore", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(item, txtScore);
            typeof(LeaderboardItem).GetField("meHighlight", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(item, highlightGo);
            typeof(LeaderboardItem).GetField("imgRankBadge", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(item, imgBadge);
            typeof(LeaderboardItem).GetField("badgeRank1", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(item, dummySprite);
            typeof(LeaderboardItem).GetField("imgFlag", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(item, imgFlag);
            typeof(LeaderboardItem).GetField("txtCountryCode", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(item, txtCode);

            var myData = new LeaderboardData
            {
                Rank = 1,
                UserName = "Winner",
                Score = 42,
                CountryCode = "US",
                IsMe = true
            };

            item.Setup(myData);

            Assert.AreEqual("1", txtRank.text);
            Assert.AreEqual("Winner", txtName.text);
            Assert.AreEqual("42", txtScore.text);
            Assert.IsTrue(highlightGo.activeSelf);
            Assert.IsTrue(imgBadge.gameObject.activeSelf);
            Assert.AreEqual(dummySprite, imgBadge.sprite);
            Assert.AreEqual("US", txtCode.text);

            var otherData = new LeaderboardData
            {
                Rank = 10,
                UserName = "Player10",
                Score = 5,
                CountryCode = "VN",
                IsMe = false
            };

            item.Setup(otherData);

            Assert.AreEqual("10", txtRank.text);
            Assert.AreEqual("Player10", txtName.text);
            Assert.IsFalse(highlightGo.activeSelf);
            Assert.IsFalse(imgBadge.gameObject.activeSelf);
            Assert.AreEqual("VN", txtCode.text);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(dummySprite);
        }

        [Test]
        public void LeaderboardPrefab_ContainsSingleScrollViewAndSubTabs()
        {
            var prefab = Resources.Load<GameObject>("Leaderboard/LeaderboardPageSlot");
            Assert.IsNotNull(prefab, "LeaderboardPageSlot prefab should exist in Resources");

            var page = prefab.GetComponentInChildren<LeaderboardPage>(true);
            Assert.IsNotNull(page, "LeaderboardPage should exist");

            var top3 = prefab.transform.Find("2/Page/Leaderboard/TOP3");
            if (top3 != null)
            {
                Assert.IsFalse(top3.gameObject.activeSelf, "TOP3 separate container should be inactive");
            }

            var subTabs = prefab.transform.Find("2/Page/Leaderboard/SubTabs");
            Assert.IsNotNull(subTabs, "SubTabs container must exist");

            var tabSwitch = subTabs.Find("Leaderboard_Tab_Switch");
            Assert.IsNotNull(tabSwitch, "Leaderboard_Tab_Switch nested prefab must exist");

            var nationTab = tabSwitch.Find("Tab_Global");
            Assert.IsNotNull(nationTab, "Nation tab button must exist");

            var globalTab = tabSwitch.Find("Tab_Friends");
            Assert.IsNotNull(globalTab, "Global tab button must exist");

            var scrollview = prefab.transform.Find("2/Page/Leaderboard/Scrollview");
            Assert.IsNotNull(scrollview, "ScrollView must exist");
        }
    }
}
