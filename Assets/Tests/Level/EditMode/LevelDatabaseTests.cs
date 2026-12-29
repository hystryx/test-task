using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;

namespace TreasureHunt.Level.Tests
{
    public sealed class LevelDatabaseTests
    {
        private Source _source;
        private LevelDatabase _database;

        [SetUp]
        public void SetUp()
        {
            _source = new Source();
            _database = new LevelDatabase(_source);
            _database.LoadAsync(CancellationToken.None).GetAwaiter().GetResult();
        }

        [Test]
        public void Get_ReturnsTheLevelByIndex_AfterOneLoad()
        {
            Assert.AreEqual(2, _database.Count);
            Assert.AreSame(_source.Levels[0], _database.Get(0));
            Assert.AreSame(_source.Levels[1], _database.Get(1));
            Assert.AreEqual(1, _source.Loads);
        }

        [TestCase(-1)]
        [TestCase(2)]
        public void Get_OutOfRange_Throws(int index) =>
            Assert.Throws<ArgumentOutOfRangeException>(() => _database.Get(index));

        private sealed class Source : ILevelSource
        {
            public LevelData[] Levels { get; } =
            {
                new(3, 2, Array.Empty<RewardDefinition>()), new(4, 2, Array.Empty<RewardDefinition>())
            };

            public int Loads { get; private set; }

            public UniTask<IReadOnlyList<LevelData>> LoadAsync(CancellationToken ct)
            {
                Loads++;
                return UniTask.FromResult<IReadOnlyList<LevelData>>(Levels);
            }
        }
    }
}
