using BallSort.GameData;
using NUnit.Framework;

namespace BallSort.Tests.Editor
{
    [TestFixture]
    public class LevelLoaderTests
    {
        [Test]
        public void MaxBundledLevels_IsThreeHundredAndThree()
        {
            Assert.AreEqual(303, LevelLoader.MaxBundledLevels);
        }

        [TestCase(1, 1)]
        [TestCase(100, 100)]
        [TestCase(303, 303)]
        public void ToPlayablePosition_ValidDirectLevels_ReturnsSame(int input, int expected)
        {
            Assert.AreEqual(expected, LevelLoader.ToPlayablePosition(input));
        }

        [TestCase(0, 1)]
        [TestCase(-10, 1)]
        public void ToPlayablePosition_NonPositive_ReturnsOne(int input, int expected)
        {
            Assert.AreEqual(expected, LevelLoader.ToPlayablePosition(input));
        }

        [Test]
        public void ToPlayablePosition_LevelsBeyondMax_AlwaysInValidPool()
        {
            for (int i = 304; i <= 1000; i++)
            {
                int playable = LevelLoader.ToPlayablePosition(i);
                Assert.GreaterOrEqual(playable, LevelLoader.RepeatMinLevelIndex, $"Level {i} mapped below min");
                Assert.LessOrEqual(playable, LevelLoader.MaxBundledLevels, $"Level {i} mapped above max");
            }
        }

        [Test]
        public void Load_FirstOneThousandLevels_NeverReturnsNull()
        {
            for (int i = 1; i <= 1000; i++)
            {
                LevelData data = LevelLoader.Load(i);
                Assert.IsNotNull(data, $"Level {i} failed to load (returned null)");
            }
        }

        [Test]
        public void Load_Level304And1000_HasValidHoldersData()
        {
            LevelData lv304 = LevelLoader.Load(304);
            Assert.IsNotNull(lv304);
            Assert.IsNotNull(lv304.holders);
            Assert.Greater(lv304.holders.Count, 0);

            LevelData lv1000 = LevelLoader.Load(1000);
            Assert.IsNotNull(lv1000);
            Assert.IsNotNull(lv1000.holders);
            Assert.Greater(lv1000.holders.Count, 0);
        }
    }
}

