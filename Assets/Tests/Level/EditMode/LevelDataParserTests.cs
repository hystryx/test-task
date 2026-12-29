using System.IO;
using NUnit.Framework;
using TreasureHunt.Common;

namespace TreasureHunt.Level.Tests
{
    public sealed class LevelDataParserTests
    {
        private const string LevelsPath = "Assets/_Project/Level/Content/levels.json";
        private const string Valid = "{\"chests\":3,\"attempts\":2}";

        [Test]
        public void Parse_ValidFile_ReturnsLevelsInOrder()
        {
            var second = "{\"chests\":4,\"attempts\":1}";

            var levels = Parse(Valid, second);

            Assert.AreEqual(2, levels.Count);
            Assert.AreEqual(3, levels[0].Chests);
            Assert.AreEqual(2, levels[0].Attempts);
            Assert.AreEqual(4, levels[1].Chests);
        }

        [TestCase("\"chests\":3", "\"chests\":0", "chests")]
        [TestCase("\"chests\":3,", "", "chests")]
        [TestCase("\"attempts\":2", "\"attempts\":-1", "attempts")]
        [TestCase(",\"attempts\":2", "", "attempts")]
        public void Parse_BrokenLevel_NamesLevelAndField(string part, string replacement, string field)
        {
            var broken = Valid.Replace(part, replacement);
            Assert.AreNotEqual(Valid, broken);

            var error = Assert.Throws<LevelDataException>(() => Parse(Valid, broken));

            Assert.AreEqual(2, error.LevelNumber);
            Assert.AreEqual(field, error.Field);
        }

        [TestCase("", "levels")]
        [TestCase("{}", "levels")]
        [TestCase("{\"levels\":[]}", "levels")]
        [TestCase("{\"levels\":", "json")]
        public void Parse_BrokenFile_NamesLevelZero(string json, string field)
        {
            var error = Assert.Throws<LevelDataException>(() => new LevelDataParser().Parse(json));

            Assert.AreEqual(0, error.LevelNumber);
            Assert.AreEqual(field, error.Field);
        }

        [Test]
        public void Parse_RealFile_HasTenWinnableAndLosableLevels()
        {
            var levels = new LevelDataParser().Parse(File.ReadAllText(LevelsPath));

            Assert.AreEqual(10, levels.Count);
            foreach (var level in levels)
            {
                Assert.That(level.Chests, Is.InRange(3, 12));
                Assert.Less(level.Attempts, level.Chests);
            }
        }

        private static System.Collections.Generic.IReadOnlyList<LevelData> Parse(params string[] levels) =>
            new LevelDataParser().Parse("{\"levels\":[" + string.Join(",", levels) + "]}");
    }
}
