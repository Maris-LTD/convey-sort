using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class BattlePassCoinBankTests
    {
        [TestCase(0, 0, 0, 0)]
        [TestCase(9, 0, 0, 9)]
        [TestCase(10, 1, 50, 0)]
        [TestCase(25, 2, 100, 5)]
        [TestCase(-3, 0, 0, 0)]
        public void Payout_KeepsLeftoverKeys(int keys, int payouts, int coins, int leftover)
        {
            var bank = new BattlePassCoinBank(10, 50);

            Assert.AreEqual(payouts, bank.PayoutsFor(keys));
            Assert.AreEqual(coins, bank.CoinsFor(keys));
            Assert.AreEqual(leftover, bank.LeftoverKeys(keys));
        }

        [Test]
        public void DefaultStruct_IsInvalidAndPaysNothing()
        {
            BattlePassCoinBank bank = default;

            Assert.IsFalse(bank.IsValid);
            Assert.AreEqual(0, bank.PayoutsFor(100));
            Assert.AreEqual(0, bank.CoinsFor(100));
            Assert.AreEqual(0, bank.LeftoverKeys(100));
        }

        [Test]
        public void CoinsFor_ClampsInsteadOfOverflowing()
        {
            var bank = new BattlePassCoinBank(1, int.MaxValue);

            Assert.AreEqual(int.MaxValue, bank.CoinsFor(3));
        }
    }
}
