using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
using NUnit.Framework;
using UnityEngine;

namespace Games.Modules.Leaderboard.Tests
{
    public class LeaderboardServiceTests
    {
        private sealed class FakeUserData : IGameUserData
        {
            public string UserName => "TestPlayer";
            public int Level => 10;
            public int AvatarId => 2;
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

        private sealed class MemorySaveStore : IModuleSaveStore
        {
            private readonly Dictionary<string, string> json = new();

            public T Load<T>(string moduleId) where T : class, new()
            {
                if (!json.TryGetValue(moduleId, out string val))
                    return new T();
                return JsonUtility.FromJson<T>(val) ?? new T();
            }

            public void Save<T>(string moduleId, T data) where T : class
            {
                json[moduleId] = JsonUtility.ToJson(data);
            }

            public bool Has(string moduleId) => json.ContainsKey(moduleId);

            public void Clear(string moduleId) => json.Remove(moduleId);
        }

        private MemorySaveStore store;
        private FakeUserData userData;
        private LocalLeaderboardRepository repository;
        private RandomBotProvider botProvider;

        [SetUp]
        public void SetUp()
        {
            store = new MemorySaveStore();
            userData = new FakeUserData();
            repository = new LocalLeaderboardRepository();
            botProvider = new RandomBotProvider();

            EjectService<IModuleSaveStore>.Register(store);
            EjectService<IGameUserData>.Register(userData);
            EjectService<IBotProvider>.Register(botProvider);
            EjectService<ILeaderboardRepository>.Register(repository);

            LeaderboardScore.Reset();
        }

        [TearDown]
        public void TearDown()
        {
            LeaderboardScore.Reset();

            EjectService<IModuleSaveStore>.Unregister();
            EjectService<IGameUserData>.Unregister();
            EjectService<IBotProvider>.Unregister();
            EjectService<ILeaderboardRepository>.Unregister();
        }

        [Test]
        public void CountryHelper_ResolvesKnownAndFallbackLanguages()
        {
            Assert.AreEqual("VN", CountryHelper.GetCountryFromLanguage(SystemLanguage.Vietnamese));
            Assert.AreEqual("US", CountryHelper.GetCountryFromLanguage(SystemLanguage.English));
            Assert.AreEqual("JP", CountryHelper.GetCountryFromLanguage(SystemLanguage.Japanese));
            Assert.AreEqual("KR", CountryHelper.GetCountryFromLanguage(SystemLanguage.Korean));
            Assert.AreEqual("CN", CountryHelper.GetCountryFromLanguage(SystemLanguage.Chinese));
            Assert.AreEqual("US", CountryHelper.GetCountryFromLanguage(SystemLanguage.Unknown));
        }

        [Test]
        public void NationScope_GeneratesBotsMatchingPlayerCountry()
        {
            var task = botProvider.GenerateOpponentsAsync(LeaderboardScope.Nation, 15, 10, "VN");
            var bots = task.GetAwaiter().GetResult();

            Assert.AreEqual(15, bots.Count);
            for (int i = 0; i < bots.Count; i++)
            {
                Assert.AreEqual("VN", bots[i].CountryCode);
                Assert.IsFalse(bots[i].IsMe);
                Assert.GreaterOrEqual(bots[i].Score, 1);
            }
        }

        [Test]
        public void GlobalScope_GeneratesBotsWithDiverseCountries()
        {
            var task = botProvider.GenerateOpponentsAsync(LeaderboardScope.Global, 25, 10, "VN");
            var bots = task.GetAwaiter().GetResult();

            Assert.AreEqual(25, bots.Count);
            var distinctCountries = new HashSet<string>();
            for (int i = 0; i < bots.Count; i++)
            {
                distinctCountries.Add(bots[i].CountryCode);
            }

            Assert.Greater(distinctCountries.Count, 1);
        }

        [Test]
        public void LeaderboardScore_SetScore_UpdatesScoreDirectly()
        {
            LeaderboardScore.SetScore(5);
            Assert.AreEqual(5, LeaderboardScore.Current);

            LeaderboardScore.SetScore(12);
            Assert.AreEqual(12, LeaderboardScore.Current);

            LeaderboardScore.AddWin();
            Assert.AreEqual(13, LeaderboardScore.Current);
        }

        [Test]
        public void LeaderboardModule_OnLevelCompleted_UpdatesScore()
        {
            var module = new LeaderboardModule();
            module.Install();

            GameEventBus.Publish(new LevelCompletedEvent
            {
                Level = 22,
                FirstTry = true,
                Difficulty = 1
            });

            Assert.AreEqual(22, LeaderboardScore.Current);
            module.Uninstall();
        }

        [Test]
        public void Repository_LoadAsync_IncludesPlayerAndSortsProperly()
        {
            LeaderboardScore.SetScore(15);
            var task = repository.LoadAsync(LeaderboardScope.Global, 15, "VN");
            var board = task.GetAwaiter().GetResult();

            Assert.IsNotEmpty(board);

            LeaderboardEntry me = null;
            for (int i = 0; i < board.Count; i++)
            {
                Assert.AreEqual(i + 1, board[i].Rank);
                if (i > 0)
                {
                    Assert.GreaterOrEqual(board[i - 1].Score, board[i].Score);
                }
                if (board[i].IsMe)
                {
                    me = board[i];
                }
            }

            Assert.IsNotNull(me);
            Assert.AreEqual("TestPlayer", me.UserName);
            Assert.AreEqual(15, me.Score);
            Assert.AreEqual("VN", me.CountryCode);
        }

        [Test]
        public void Repository_GetMyRankAsync_MatchesPlayerEntryRank()
        {
            LeaderboardScore.SetScore(20);
            var boardTask = repository.LoadAsync(LeaderboardScope.Nation, 20, "VN");
            var board = boardTask.GetAwaiter().GetResult();

            var rankTask = repository.GetMyRankAsync(LeaderboardScope.Nation, 20, "VN");
            int rank = rankTask.GetAwaiter().GetResult();

            var me = board.Find(b => b.IsMe);
            Assert.IsNotNull(me);
            Assert.AreEqual(me.Rank, rank);
        }

        [Test]
        public void LeaderboardService_PrepareSeasonAsync_ReturnsNoRewards()
        {
            var go = new GameObject("LeaderboardService");
            var service = go.AddComponent<LeaderboardService>();

            var intro = service.PrepareSeasonAsync().GetAwaiter().GetResult();
            Assert.IsFalse(intro.IsNewSeason);
            Assert.IsFalse(intro.HasReward);

            Object.DestroyImmediate(go);
        }
    }
}
