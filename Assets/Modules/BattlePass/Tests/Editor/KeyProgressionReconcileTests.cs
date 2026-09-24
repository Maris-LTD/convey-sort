using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class KeyProgressionReconcileTests
    {
        private static readonly BattlePassConfig Costs1234 = TestConfigs.Create("1,2,3,4");

        [Test]
        public void Reconcile_CostIncrease_KeepsAnchorAndShowsNewCost()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave();
            KeyProgression.AddKeys(save, Costs1234, 7);
            BattlePassConfig raised = TestConfigs.Create("1,2,3,10");

            KeyProgressResult result = KeyProgression.Reconcile(save, raised);

            Assert.IsFalse(result.HasChanges);
            Assert.AreEqual(3, save.anchorStage);
            Assert.AreEqual(1, KeyProgression.KeysInStage(save, raised));
            Assert.AreEqual(10, KeyProgression.KeysNeeded(save, raised));
        }

        [Test]
        public void Reconcile_CostIncreaseOnReachedStage_DoesNotUnreachIt()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave();
            KeyProgression.AddKeys(save, Costs1234, 7);

            KeyProgression.Reconcile(save, TestConfigs.Create("50,50,50,4"));

            Assert.AreEqual(3, save.anchorStage);
            Assert.IsTrue(KeyProgression.IsReached(save, TestConfigs.Create("50,50,50,4"), 2));
        }

        [Test]
        public void Reconcile_CostDecrease_PushesAnchor()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 1, keysSinceAnchor: 3);
            BattlePassConfig lowered = TestConfigs.Create("1,1,1,4");

            KeyProgressResult result = KeyProgression.Reconcile(save, lowered);

            Assert.AreEqual(2, result.StagesReached);
            Assert.AreEqual(3, save.anchorStage);
            Assert.AreEqual(1, save.keysSinceAnchor);
        }

        [Test]
        public void Reconcile_FewerStagesThanAnchor_ClampsAndBanksLeftoverWhenPremium()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 3, keysSinceAnchor: 2, premium: true);
            save.bankKeys = 5;

            KeyProgressResult result = KeyProgression.Reconcile(save, TestConfigs.Create("1,2"));

            Assert.AreEqual(2, save.anchorStage);
            Assert.AreEqual(0, save.keysSinceAnchor);
            Assert.AreEqual(7, save.bankKeys);
            Assert.AreEqual(2, result.KeysBanked);
            Assert.IsTrue(KeyProgression.IsCompleted(save, TestConfigs.Create("1,2")));
        }

        [Test]
        public void Reconcile_FewerStagesThanAnchor_DiscardsLeftoverWhenFree()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 3, keysSinceAnchor: 2);

            KeyProgressResult result = KeyProgression.Reconcile(save, TestConfigs.Create("1,2"));

            Assert.AreEqual(2, save.anchorStage);
            Assert.AreEqual(2, result.KeysDiscarded);
            Assert.AreEqual(0, save.bankKeys);
        }

        [Test]
        public void Reconcile_MoreStagesAfterCompletion_ResumesProgressWithoutPullingBank()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(premium: true);
            KeyProgression.AddKeys(save, Costs1234, 15);
            Assert.AreEqual(5, save.bankKeys);
            BattlePassConfig extended = TestConfigs.Create("1,2,3,4,2,2");

            KeyProgression.Reconcile(save, extended);

            Assert.AreEqual(4, save.anchorStage);
            Assert.AreEqual(0, save.keysSinceAnchor);
            Assert.AreEqual(5, save.bankKeys);
            Assert.IsFalse(KeyProgression.IsCompleted(save, extended));

            KeyProgression.AddKeys(save, extended, 3);

            Assert.AreEqual(5, save.anchorStage);
            Assert.AreEqual(1, save.keysSinceAnchor);
            Assert.AreEqual(5, save.bankKeys);
        }

        [Test]
        public void Reconcile_IsIdempotent()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave(anchorStage: 1, keysSinceAnchor: 3);
            BattlePassConfig lowered = TestConfigs.Create("1,1,1,4");
            KeyProgression.Reconcile(save, lowered);

            KeyProgressResult second = KeyProgression.Reconcile(save, lowered);

            Assert.IsFalse(second.HasChanges);
            Assert.AreEqual(3, save.anchorStage);
            Assert.AreEqual(1, save.keysSinceAnchor);
        }

        [Test]
        public void Reconcile_RepairsNegativeValues()
        {
            BattlePassSaveData save = TestConfigs.ActiveSave();
            save.anchorStage = -3;
            save.keysSinceAnchor = -1;
            save.bankKeys = -9;

            KeyProgression.Reconcile(save, Costs1234);

            Assert.AreEqual(0, save.anchorStage);
            Assert.AreEqual(0, save.keysSinceAnchor);
            Assert.AreEqual(0, save.bankKeys);
        }
    }
}
