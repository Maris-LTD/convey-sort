using NUnit.Framework;

namespace Games.Modules.BattlePass.Tests
{
    public class CsvIntParserTests
    {
        [Test]
        public void TryParseCells_EmptyCellsBecomeNull()
        {
            Assert.IsTrue(CsvIntParser.TryParseCells("1,,3,", out int?[] cells));
            CollectionAssert.AreEqual(new int?[] { 1, null, 3, null }, cells);
        }

        [Test]
        public void TryParseCells_TrimsWhitespace()
        {
            Assert.IsTrue(CsvIntParser.TryParseCells(" 7 , 8,\t9 ,  ", out int?[] cells));
            CollectionAssert.AreEqual(new int?[] { 7, 8, 9, null }, cells);
        }

        [Test]
        public void TryParseCells_EmptyStringIsSingleEmptyCell()
        {
            Assert.IsTrue(CsvIntParser.TryParseCells("", out int?[] cells));
            CollectionAssert.AreEqual(new int?[] { null }, cells);
        }

        [Test]
        public void TryParseCells_NullFails()
        {
            Assert.IsFalse(CsvIntParser.TryParseCells(null, out int?[] cells));
            Assert.IsNull(cells);
        }

        [TestCase("1,a,3")]
        [TestCase("1,-2,3")]
        [TestCase("1.5")]
        [TestCase("1 2")]
        [TestCase("99999999999")]
        [TestCase("0x10")]
        public void TryParseCells_BrokenTokenFails(string raw)
        {
            Assert.IsFalse(CsvIntParser.TryParseCells(raw, out int?[] cells));
            Assert.IsNull(cells);
        }

        [Test]
        public void TryParseCells_AllowsZeroAndPlusSign()
        {
            Assert.IsTrue(CsvIntParser.TryParseCells("0,+4,-0", out int?[] cells));
            CollectionAssert.AreEqual(new int?[] { 0, 4, 0 }, cells);
        }

        [Test]
        public void TryParseRequired_AllCellsPresent()
        {
            Assert.IsTrue(CsvIntParser.TryParseRequired("4, 5,6", out int[] values));
            CollectionAssert.AreEqual(new[] { 4, 5, 6 }, values);
        }

        [TestCase("1,,3")]
        [TestCase("1,2,")]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase(null)]
        [TestCase("1,x")]
        public void TryParseRequired_MissingOrBrokenCellFails(string raw)
        {
            Assert.IsFalse(CsvIntParser.TryParseRequired(raw, out int[] values));
            Assert.IsNull(values);
        }

        [TestCase("", null)]
        [TestCase("  ", null)]
        [TestCase("12", 12)]
        public void TryParseCell_ValidTokens(string token, int? expected)
        {
            Assert.IsTrue(CsvIntParser.TryParseCell(token, out int? value));
            Assert.AreEqual(expected, value);
        }

        [Test]
        public void TryParseCell_NullTokenIsEmpty()
        {
            Assert.IsTrue(CsvIntParser.TryParseCell(null, out int? value));
            Assert.IsNull(value);
        }
    }
}
