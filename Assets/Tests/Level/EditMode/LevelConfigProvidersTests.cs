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

        private static T Load<T>(IConfigProvider<T> provider, string key) where T : class =>
            provider.LoadAsync(key, CancellationToken.None).GetAwaiter().GetResult();
    }
}
