using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TreasureHunt.Common;
using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;
using TreasureHunt.Wallet;
using UnityEngine;
using VContainer;

namespace TreasureHunt.Level.Tests
{
    /// <summary>Loads the real assets by the paths the installer binds.</summary>
    public sealed class LevelConfigProvidersTests
    {
        private IObjectResolver _resolver;

        [SetUp]
        public void SetUp()
        {
            var builder = new ContainerBuilder();
            new ConfigInstaller().Install(builder);
            new LevelConfigsInstaller().Install(builder);
            builder.RegisterInstance<IResourceService>(new AssetDatabaseResourceService());
            _resolver = builder.Build();
        }

        [TearDown]
        public void TearDown() => _resolver.Dispose();

        [Test]
        public void ChestOpening_HasPositiveTime()
        {
            var config = Load<ChestOpeningConfig>();

            Assert.Greater(config.OpeningSeconds, 0f);
        }

        [Test]
        public void LevelOrder_LeadsHomeFromLevelFive()
        {
            var config = Load<LevelOrderConfig>();

            Assert.AreEqual(5, config.HomeFromLevel);
        }

        [Test]
        public void LevelReward_HasCoinsAndGemsWithValidRanges()
        {
            var config = Load<LevelRewardConfig>();

            CollectionAssert.IsSupersetOf(config.Rewards.Select(reward => reward.Currency), Currency.All);
            foreach (var reward in config.Rewards)
            {
                Assert.Greater(reward.MinAmount, 0);
                Assert.GreaterOrEqual(reward.MaxAmount, reward.MinAmount);
            }
        }

        [Test]
        public void RewardFlight_HasItsValues()
        {
            var config = Load<RewardFlightConfig>();

            Assert.AreEqual(0.6f, config.Seconds);
            Assert.AreEqual(1.5f, config.Arc);
            Assert.AreEqual(100f, config.IconSize);
        }

        [Test]
        public void ChestReveal_HasItsTime()
        {
            var config = Load<ChestRevealConfig>();

            Assert.AreEqual(0.3f, config.Seconds);
        }

        [Test]
        public void ChestLayout_HasItsValues()
        {
            var config = Load<ChestLayoutConfig>();

            Assert.AreEqual(1.8f, config.CellSize.x);
            Assert.AreEqual(2f, config.CellSize.y);
            Assert.AreEqual(1.25f, config.MaxScale);
        }


        private TConfig Load<TConfig>() where TConfig : ScriptableObject => _resolver.Resolve<IConfigService>()
            .LoadAsync<TConfig>(CancellationToken.None).GetAwaiter().GetResult();
    }
}
