using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassSaveTests
    {
        private InMemorySaveStore _store;
        private BattlePassSaveRepository _repository;

        [SetUp]
        public void SetUp()
        {
            _store = new InMemorySaveStore();
            _repository = new BattlePassSaveRepository(_store);
        }

        [Test]
        public void NullStore_Throws()
        {
            Assert.Throws<System.ArgumentNullException>(() => new BattlePassSaveRepository(null));
        }

        [Test]
        public void NoSave_LoadsEmptyNotJoined()
        {
            BattlePassSaveData data = _repository.Load();

            Assert.AreEqual(BattlePassSeason.None, data.seasonId);
            Assert.IsFalse(data.joined);
            Assert.IsFalse(data.premium);
            Assert.IsNotNull(data.claimedFree);
            Assert.IsNotNull(data.claimedPremium);
        }

        [Test]
        public void RoundTrip_PreservesEveryField()
        {
            var data = new BattlePassSaveData
            {
                seasonId = 202609,
                joined = true,
                anchorStage = 7,
                keysSinceAnchor = 3,
                bankKeys = 42,
                premium = true,
                settledSeasonId = 202608,
                perksSeasonId = 202609
            };
            data.claimedFree.AddRange(new[] { 0, 4, 2 });
            data.claimedPremium.AddRange(new[] { 6 });

            _repository.Save(data);
            BattlePassSaveData loaded = _repository.Load();

            Assert.AreNotSame(data, loaded);
            Assert.AreEqual(202609, loaded.seasonId);
            Assert.IsTrue(loaded.joined);
            Assert.AreEqual(7, loaded.anchorStage);
            Assert.AreEqual(3, loaded.keysSinceAnchor);
            Assert.AreEqual(42, loaded.bankKeys);
            Assert.IsTrue(loaded.premium);
            Assert.AreEqual(202608, loaded.settledSeasonId);
            Assert.AreEqual(202609, loaded.perksSeasonId);
            CollectionAssert.AreEqual(new[] { 0, 4, 2 }, loaded.claimedFree);
            CollectionAssert.AreEqual(new[] { 6 }, loaded.claimedPremium);
        }

        [Test]
        public void SavesUnderModuleId()
        {
            _repository.Save(TestConfigs.ActiveSave());

            Assert.IsTrue(_store.Has(BattlePassIds.ModuleId));
            StringAssert.Contains("\"seasonId\":202609", _store.RawJson(BattlePassIds.ModuleId));
        }

        [Test]
        public void OldSaveMissingFields_LoadsWithDefaults()
        {
            _store.SetRawJson(BattlePassIds.ModuleId, "{\"seasonId\":202609,\"joined\":true}");

            BattlePassSaveData loaded = _repository.Load();

            Assert.AreEqual(202609, loaded.seasonId);
            Assert.AreEqual(0, loaded.anchorStage);
            Assert.IsNotNull(loaded.claimedFree);
            Assert.IsNotNull(loaded.claimedPremium);
            Assert.IsEmpty(loaded.claimedFree);
        }

        [Test]
        public void CorruptNegativeValues_AreNormalizedOnLoad()
        {
            _store.SetRawJson(BattlePassIds.ModuleId,
                "{\"seasonId\":202609,\"anchorStage\":-2,\"keysSinceAnchor\":-7,\"bankKeys\":-1}");

            BattlePassSaveData loaded = _repository.Load();

            Assert.AreEqual(0, loaded.anchorStage);
            Assert.AreEqual(0, loaded.keysSinceAnchor);
            Assert.AreEqual(0, loaded.bankKeys);
        }

        [Test]
        public void Normalize_RestoresNullLists()
        {
            var data = new BattlePassSaveData { claimedFree = null, claimedPremium = null };

            data.Normalize();

            Assert.IsNotNull(data.claimedFree);
            Assert.IsNotNull(data.claimedPremium);
        }

        [Test]
        public void StartSeason_ResetsProgressButKeepsSettlementAndPerks()
        {
            var data = new BattlePassSaveData
            {
                seasonId = 202608,
                joined = true,
                anchorStage = 10,
                keysSinceAnchor = 4,
                bankKeys = 30,
                premium = true,
                settledSeasonId = 202608,
                perksSeasonId = 202608
            };
            data.claimedFree.Add(1);
            data.claimedPremium.Add(2);

            data.StartSeason(202609);

            Assert.AreEqual(202609, data.seasonId);
            Assert.IsTrue(data.joined);
            Assert.AreEqual(0, data.anchorStage);
            Assert.AreEqual(0, data.keysSinceAnchor);
            Assert.AreEqual(0, data.bankKeys);
            Assert.IsFalse(data.premium);
            Assert.IsEmpty(data.claimedFree);
            Assert.IsEmpty(data.claimedPremium);
            Assert.AreEqual(202608, data.settledSeasonId);
            Assert.AreEqual(202608, data.perksSeasonId);
        }

        [Test]
        public void StartSeason_WorksOnNullLists()
        {
            var data = new BattlePassSaveData { claimedFree = null, claimedPremium = null };

            data.StartSeason(202609);

            Assert.IsNotNull(data.claimedFree);
            Assert.IsNotNull(data.claimedPremium);
        }

        [Test]
        public void ClaimsOf_ReturnsTrackList()
        {
            var data = new BattlePassSaveData();

            Assert.AreSame(data.claimedFree, data.ClaimsOf(BattlePassTrack.Free));
            Assert.AreSame(data.claimedPremium, data.ClaimsOf(BattlePassTrack.Premium));
        }

        [Test]
        public void ProgressAndClaims_SurviveRoundTrip()
        {
            BattlePassConfig config = TestConfigs.Create("1,2,3,4", "1/2|3/4|5/6|7/8");
            BattlePassSaveData data = TestConfigs.ActiveSave(premium: true);
            KeyProgression.AddKeys(data, config, 12);
            StageClaims.TryClaim(data, config, 1, BattlePassTrack.Premium, out _);
            _repository.Save(data);

            BattlePassSaveData loaded = _repository.Load();

            Assert.IsTrue(KeyProgression.IsCompleted(loaded, config));
            Assert.AreEqual(2, loaded.bankKeys);
            Assert.AreEqual(StageState.Claimed, StageClaims.GetState(loaded, config, 1, BattlePassTrack.Premium));
            Assert.AreEqual(7, StageClaims.ClaimableCount(loaded, config));
        }
    }
}
