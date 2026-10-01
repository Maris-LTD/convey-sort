using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassConfigProviderTests
    {
        private FakeRemoteConfig _remote;
        private BattlePassConfigProvider _provider;

        [SetUp]
        public void SetUp()
        {
            _remote = new FakeRemoteConfig();
            _provider = new BattlePassConfigProvider(_remote);
        }

        [Test]
        public void NullRemote_UsesDefaults()
        {
            BattlePassConfig config = new BattlePassConfigProvider(null).Current;

            Assert.AreEqual(30, config.UnlockLevel);
            Assert.AreEqual(31, config.StageCount);
            Assert.AreEqual(5, config.KeysFor(2));
        }

        [Test]
        public void MissingKeys_UseDefaults()
        {
            BattlePassConfig config = _provider.Current;

            Assert.AreEqual(30, config.UnlockLevel);
            Assert.AreEqual(31, config.StageCount);
            Assert.AreEqual(10, config.CoinBank.KeysPerPayout);
            RewardAssert.Track("L:15", config.GetRewards(0, BattlePassTrack.Free));
        }

        [Test]
        public void ReadsEveryRemoteKey()
        {
            _remote.SetInt(BattlePassIds.UnlockLevelKey, 12);
            _remote.SetString(BattlePassIds.LevelKeysKey, "2,4,8");
            _remote.SetString(BattlePassIds.StageCostsKey, "3,6");
            _remote.SetString(BattlePassIds.CoinBankKey, "5,25");
            _remote.SetString(BattlePassIds.RewardsKey, "10/20|,5");

            BattlePassConfig config = _provider.Current;

            Assert.AreEqual(12, config.UnlockLevel);
            Assert.AreEqual(8, config.KeysFor(2));
            Assert.AreEqual(2, config.StageCount);
            Assert.AreEqual(6, config.GetStageCost(1));
            Assert.AreEqual(25, config.CoinBank.CoinsPerPayout);
            RewardAssert.Track("C:20", config.GetRewards(0, BattlePassTrack.Premium));
            RewardAssert.Track("L:5", config.GetRewards(1, BattlePassTrack.Free));
        }

        [Test]
        public void EmptyRemoteString_FallsBackToDefault()
        {
            _remote.SetString(BattlePassIds.StageCostsKey, "");
            _remote.SetString(BattlePassIds.RewardsKey, "");

            BattlePassConfig config = _provider.Current;

            Assert.AreEqual(31, config.StageCount);
            RewardAssert.Track("L:15", config.GetRewards(0, BattlePassTrack.Free));
        }

        [Test]
        public void SameGeneration_ReturnsCachedSnapshot()
        {
            BattlePassConfig first = _provider.Current;
            int reads = _remote.StringReads;
            _remote.SetString(BattlePassIds.StageCostsKey, "1,1");

            BattlePassConfig second = _provider.Current;

            Assert.AreSame(first, second);
            Assert.AreEqual(reads, _remote.StringReads);
            Assert.AreEqual(31, second.StageCount);
        }

        [Test]
        public void GenerationChange_Reparses()
        {
            BattlePassConfig first = _provider.Current;
            _remote.SetString(BattlePassIds.StageCostsKey, "1,1");
            _remote.Generation = 1;

            BattlePassConfig second = _provider.Current;

            Assert.AreNotSame(first, second);
            Assert.AreEqual(2, second.StageCount);
            Assert.AreSame(second, _provider.Current);
        }

        [Test]
        public void BrokenRemoteValue_OnlyThatKeyFallsBack()
        {
            _remote.SetString(BattlePassIds.LevelKeysKey, "2,4,6");
            _remote.SetString(BattlePassIds.CoinBankKey, "0,0");

            BattlePassConfig config = _provider.Current;

            Assert.AreEqual(4, config.KeysFor(1));
            Assert.AreEqual(10, config.CoinBank.KeysPerPayout);
            Assert.AreEqual(50, config.CoinBank.CoinsPerPayout);
        }
    }
}
