using System.Collections.Generic;
using Games.Core.Economy;
using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class RewardMergerTests
    {
        [Test]
        public void Null_ReturnsEmpty()
        {
            Assert.IsEmpty(RewardMerger.Merge(null));
        }

        [Test]
        public void Empty_ReturnsEmpty()
        {
            Assert.IsEmpty(RewardMerger.Merge(new List<RewardData>()));
        }

        [Test]
        public void SameType_IsSummedInFirstSeenOrder()
        {
            List<RewardData> merged = RewardMerger.Merge(new[]
            {
                RewardData.Booster2(1), RewardData.Coin(100), RewardData.Booster2(2), RewardData.Coin(50),
                RewardData.Live(15)
            });

            RewardAssert.Track("B2:3 C:150 L:15", merged);
        }

        [Test]
        public void NonPositiveAmounts_AreDropped()
        {
            List<RewardData> merged = RewardMerger.Merge(new[]
            {
                RewardData.Coin(0), RewardData.Live(-3), RewardData.Booster1(1)
            });

            RewardAssert.Track("B1:1", merged);
        }

        [Test]
        public void HugeTotals_Saturate()
        {
            List<RewardData> merged = RewardMerger.Merge(new[]
            {
                RewardData.Coin(int.MaxValue), RewardData.Coin(int.MaxValue)
            });

            Assert.AreEqual(int.MaxValue, merged[0].amount);
        }

        [Test]
        public void SettlementResult_CollectGrant_AddsBankCoins()
        {
            var result = new SeasonSettlementResult(202609, new[] { RewardData.Live(15), RewardData.Coin(10) }, 20, 100);

            RewardAssert.Track("L:15 C:110", result.CollectGrant());
        }

        [Test]
        public void SettlementResult_NegativeInputs_AreClamped()
        {
            var result = new SeasonSettlementResult(202609, null, -5, -1);

            Assert.AreEqual(0, result.BankKeys);
            Assert.AreEqual(0, result.BankCoins);
            Assert.IsTrue(result.IsEmpty);
            Assert.IsEmpty(result.CollectGrant());
        }

        [Test]
        public void SettlementResult_None_HasNoSeason()
        {
            Assert.IsFalse(SeasonSettlementResult.None.HasSeason);
            Assert.IsTrue(SeasonSettlementResult.None.IsEmpty);
        }
    }
}
