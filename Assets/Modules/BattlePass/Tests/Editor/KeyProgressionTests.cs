using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class KeyProgressionTests
    {
        private static readonly BattlePassConfig Costs1234 = TestConfigs.Create("1,2,3,4");

        [Test]
        public void FreshSave_StartsAtFirstStage()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave();

            Assert.AreEqual(0, KeyProgression.CurrentStage(save, Costs1234));
            Assert.AreEqual(0, KeyProgression.KeysInStage(save, Costs1234));
            Assert.AreEqual(1, KeyProgression.KeysNeeded(save, Costs1234));
            Assert.AreEqual(1, KeyProgression.KeysToNextStage(save, Costs1234));
            Assert.IsFalse(KeyProgression.IsCompleted(save, Costs1234));
        }

        [Test]
        public void BelowCost_StaysInStage()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 1);

            KeyProgressResult result = KeyProgression.AddKeys(save, Costs1234, 1);

            Assert.AreEqual(0, result.StagesReached);
            Assert.AreEqual(1, save.anchorStage);
            Assert.AreEqual(1, save.keysSinceAnchor);
            Assert.AreEqual(1, KeyProgression.KeysToNextStage(save, Costs1234));
        }

        [Test]
        public void ExactCost_ReachesStageWithNoLeftover()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 1);

            KeyProgressResult result = KeyProgression.AddKeys(save, Costs1234, 2);

            Assert.AreEqual(1, result.StagesReached);
            Assert.AreEqual(2, save.anchorStage);
            Assert.AreEqual(0, save.keysSinceAnchor);
        }

        [Test]
        public void Overflow_CarriesIntoNextStage()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave();

            KeyProgression.AddKeys(save, Costs1234, 2);

            Assert.AreEqual(1, save.anchorStage);
            Assert.AreEqual(1, save.keysSinceAnchor);
        }

        [Test]
        public void SingleWin_CanReachSeveralStages()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave();

            KeyProgressResult result = KeyProgression.AddKeys(save, Costs1234, 7);

            Assert.AreEqual(3, result.StagesReached);
            Assert.AreEqual(3, save.anchorStage);
            Assert.AreEqual(1, save.keysSinceAnchor);
            Assert.AreEqual(1, KeyProgression.KeysInStage(save, Costs1234));
            Assert.AreEqual(4, KeyProgression.KeysNeeded(save, Costs1234));
        }

        [Test]
        public void ManySmallWins_EqualOneBigWin()
        {
            BattlePassSaveData small = TestConfigs.ActiveSave();
            BattlePassSaveData big = TestConfigs.ActiveSave();

            for (int i = 0; i < 8; i++)
                KeyProgression.AddKeys(small, Costs1234, 1);
            KeyProgression.AddKeys(big, Costs1234, 8);

            Assert.AreEqual(big.anchorStage, small.anchorStage);
            Assert.AreEqual(big.keysSinceAnchor, small.keysSinceAnchor);
        }

        [TestCase(0)]
        [TestCase(-5)]
        public void NonPositiveKeys_DoNothing(int keys)
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 1, keysSinceAnchor: 1);

            KeyProgressResult result = KeyProgression.AddKeys(save, Costs1234, keys);

            Assert.IsFalse(result.HasChanges);
            Assert.AreEqual(1, save.anchorStage);
            Assert.AreEqual(1, save.keysSinceAnchor);
        }

        [Test]
        public void CompletingAllStages_WithPremium_BanksLeftover()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(premium: true);

            KeyProgressResult result = KeyProgression.AddKeys(save, Costs1234, 13);

            Assert.AreEqual(4, result.StagesReached);
            Assert.AreEqual(3, result.KeysBanked);
            Assert.AreEqual(0, result.KeysDiscarded);
            Assert.AreEqual(3, save.bankKeys);
            Assert.AreEqual(0, save.keysSinceAnchor);
            Assert.IsTrue(KeyProgression.IsCompleted(save, Costs1234));
        }

        [Test]
        public void CompletingAllStages_WithoutPremium_DiscardsLeftover()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave();

            KeyProgressResult result = KeyProgression.AddKeys(save, Costs1234, 13);

            Assert.AreEqual(4, result.StagesReached);
            Assert.AreEqual(0, result.KeysBanked);
            Assert.AreEqual(3, result.KeysDiscarded);
            Assert.AreEqual(0, save.bankKeys);
            Assert.AreEqual(0, save.keysSinceAnchor);
        }

        [Test]
        public void AfterCompletion_EveryWinGoesToBankWhenPremium()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 4, premium: true);

            KeyProgression.AddKeys(save, Costs1234, 5);
            KeyProgression.AddKeys(save, Costs1234, 3);

            Assert.AreEqual(8, save.bankKeys);
            Assert.AreEqual(4, save.anchorStage);
        }

        [Test]
        public void AfterCompletion_WinsAreDiscardedWhenFree()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 4);

            KeyProgressResult result = KeyProgression.AddKeys(save, Costs1234, 5);

            Assert.AreEqual(5, result.KeysDiscarded);
            Assert.AreEqual(0, save.bankKeys);
        }

        [Test]
        public void KeysDiscardedBeforePremium_AreNotRecoveredAfterBuying()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 4);
            KeyProgression.AddKeys(save, Costs1234, 5);

            save.premium = true;
            KeyProgression.AddKeys(save, Costs1234, 2);

            Assert.AreEqual(2, save.bankKeys);
        }

        [Test]
        public void Completed_QueriesAreZero()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 4);

            Assert.AreEqual(4, KeyProgression.CurrentStage(save, Costs1234));
            Assert.AreEqual(0, KeyProgression.KeysInStage(save, Costs1234));
            Assert.AreEqual(0, KeyProgression.KeysNeeded(save, Costs1234));
            Assert.AreEqual(0, KeyProgression.KeysToNextStage(save, Costs1234));
        }

        [Test]
        public void HugeKeyCounts_Saturate()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 4, premium: true);
            save.bankKeys = int.MaxValue - 1;

            KeyProgression.AddKeys(save, Costs1234, int.MaxValue);

            Assert.AreEqual(int.MaxValue, save.bankKeys);
        }

        [Test]
        public void DefaultConfig_ThirtyOneStagesNeed465Keys()
        {
            BattlePassConfig config = BattlePassConfigParser.CreateDefault();
            BattlePassSaveData save = TestConfigs.ActiveSave();

            KeyProgression.AddKeys(save, config, 464);
            Assert.AreEqual(30, save.anchorStage);
            Assert.AreEqual(29, save.keysSinceAnchor);

            KeyProgression.AddKeys(save, config, 1);
            Assert.IsTrue(KeyProgression.IsCompleted(save, config));
        }

        [TestCase(-1, false)]
        [TestCase(0, true)]
        [TestCase(2, true)]
        [TestCase(3, false)]
        public void IsReached(int stage, bool expected)
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 3);

            Assert.AreEqual(expected, KeyProgression.IsReached(save, Costs1234, stage));
        }
    }
}
