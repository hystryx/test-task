using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TreasureHunt.Common;
using TreasureHunt.Config;

namespace TreasureHunt.Level.Tests
{
    public sealed class LevelConfigProvidersTests
    {
        private readonly AssetDatabaseResourceService _resources = new();

        [Test]
        public void ChestOpening_HasPositiveTime()
        {
            var config = Load(new ChestOpeningConfigProvider(_resources), ChestOpeningConfig.ConfigKey);

            Assert.Greater(config.OpeningSeconds, 0f);
        }

        [Test]
        public void LevelOrder_LeadsHomeFromLevelFive()
        {
            var config = Load(new LevelOrderConfigProvider(_resources), LevelOrderConfig.ConfigKey);

            Assert.AreEqual(5, config.HomeFromLevel);
        }

        [Test]
        public void LevelReward_HasCoinsAndGemsWithValidRanges()
        {
            var config = Load(new LevelRewardConfigProvider(_resources), LevelRewardConfig.ConfigKey);

            CollectionAssert.IsSupersetOf(config.Rewards.Select(reward => reward.CurrencyId), CurrencyIds.All);
            foreach (var reward in config.Rewards)
            {
                Assert.Greater(reward.MinAmount, 0);
                Assert.GreaterOrEqual(reward.MaxAmount, reward.MinAmount);
            }
        }

        [Test]
        public void RewardFlight_HasItsValues()
        {
            var config = Load(new RewardFlightConfigProvider(_resources), RewardFlightConfig.ConfigKey);

            Assert.AreEqual(0.6f, config.Seconds);
            Assert.AreEqual(1.5f, config.Arc);
            Assert.AreEqual(100f, config.IconSize);
        }

        [Test]
        public void ChestReveal_HasItsTime()
        {
            var config = Load(new ChestRevealConfigProvider(_resources), ChestRevealConfig.ConfigKey);

            Assert.AreEqual(0.3f, config.Seconds);
        }

        [Test]
        public void ChestLayout_HasItsValues()
        {
            var config = Load(new ChestLayoutConfigProvider(_resources), ChestLayoutConfig.ConfigKey);

            Assert.AreEqual(1.8f, config.CellSize.x);
            Assert.AreEqual(2f, config.CellSize.y);
            Assert.AreEqual(1.25f, config.MaxScale);
        }

        private static T Load<T>(IConfigProvider<T> provider, string key) where T : class =>
            provider.LoadAsync(key, CancellationToken.None).GetAwaiter().GetResult();
    }
}
