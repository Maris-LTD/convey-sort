using System;
using System.Globalization;
using NUnit.Framework;

namespace Games.Modules.Ads.Tests
{
    public class SpecialFirstWaitParserTests
    {
        private const string BaseSegment = "seg:0|5_1,1|1,1_0,0,30,1,0|0,0,45,2,0";

        private readonly SemicolonAdsConfigParser _parser = new();

        private InterAdsConfig ParseInter(string raw, int index)
        {
            var configs = _parser.Parse(raw);
            return configs["seg"][index].inter;
        }

        [Test]
        public void WithoutFourthBlock_SpecialWaitIsEmpty()
        {
            var inter = ParseInter(BaseSegment, 0);

            Assert.IsNotNull(inter.specialFirstWaitBySessions);
            Assert.IsEmpty(inter.specialFirstWaitBySessions);
        }

        [Test]
        public void FourthBlock_ParsesSessionToSecondsPairs()
        {
            var inter = ParseInter(BaseSegment + "_1-10/2-20/5-60,1-15", 0);

            Assert.AreEqual(3, inter.specialFirstWaitBySessions.Count);
            Assert.AreEqual(10f, inter.specialFirstWaitBySessions[1]);
            Assert.AreEqual(20f, inter.specialFirstWaitBySessions[2]);
            Assert.AreEqual(60f, inter.specialFirstWaitBySessions[5]);
        }

        [Test]
        public void FourthBlock_IsSplitPerLevelConfig()
        {
            const string raw = BaseSegment + "_1-10/2-20,1-15";

            var first = ParseInter(raw, 0);
            var second = ParseInter(raw, 1);

            Assert.AreEqual(2, first.specialFirstWaitBySessions.Count);
            Assert.AreEqual(1, second.specialFirstWaitBySessions.Count);
            Assert.AreEqual(15f, second.specialFirstWaitBySessions[1]);
        }

        [Test]
        public void EmptyEntryForOneLevelConfig_GivesEmptyDictionary()
        {
            var inter = ParseInter(BaseSegment + "_1-10,", 1);

            Assert.IsEmpty(inter.specialFirstWaitBySessions);
        }

        [Test]
        public void FewerEntriesThanLevelConfigs_MissingOnesGiveEmptyDictionary()
        {
            const string raw = BaseSegment + "_1-10";

            var first = ParseInter(raw, 0);
            var second = ParseInter(raw, 1);

            Assert.AreEqual(10f, first.specialFirstWaitBySessions[1]);
            Assert.IsNotNull(second.specialFirstWaitBySessions);
            Assert.IsEmpty(second.specialFirstWaitBySessions);
        }

        [Test]
        public void ZeroSeconds_IsKept()
        {
            var inter = ParseInter(BaseSegment + "_1-0,1-0", 0);

            Assert.AreEqual(0f, inter.specialFirstWaitBySessions[1]);
        }

        [Test]
        public void DuplicateSession_LastValueWins()
        {
            var inter = ParseInter(BaseSegment + "_1-10/1-25,1-0", 0);

            Assert.AreEqual(1, inter.specialFirstWaitBySessions.Count);
            Assert.AreEqual(25f, inter.specialFirstWaitBySessions[1]);
        }

        [Test]
        public void FourthBlock_DoesNotChangeOtherInterFields()
        {
            var inter = ParseInter(BaseSegment + "_1-10,1-15", 1);

            Assert.AreEqual(45f, inter.intervalInSeconds);
            Assert.AreEqual(2, inter.intervalInLevel);
            Assert.AreEqual(0, inter.levelUnlock);
        }

        [TestCase("1")]
        [TestCase("1-2-3")]
        [TestCase("1-10/")]
        public void MalformedPair_ThrowsFormatException(string special)
        {
            Assert.Throws<FormatException>(() => _parser.Parse(BaseSegment + "_" + special + ",1-0"));
        }

        [Test]
        public void DecimalSeconds_ParsesIndependentOfCurrentCulture()
        {
            var previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

                var inter = ParseInter(BaseSegment + "_1-2.5,1-0", 0);

                Assert.AreEqual(2.5f, inter.specialFirstWaitBySessions[1]);
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }
    }
}
