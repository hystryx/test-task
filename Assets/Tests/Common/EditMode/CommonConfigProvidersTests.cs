using Cysharp.Threading.Tasks;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading;
using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;
using TreasureHunt.Wallet;
using UnityEngine;
using VContainer;

namespace TreasureHunt.Common.Tests
{
    /// <summary>Loads the real assets by the paths the installer binds.</summary>
    public sealed class CommonConfigProvidersTests
    {
        private IObjectResolver _resolver;

        [SetUp]
        public void SetUp()
        {
            var builder = new ContainerBuilder();
            new ConfigInstaller().Install(builder);
            new CommonConfigsInstaller().Install(builder);
            builder.RegisterInstance<IResourceService>(new AssetDatabaseResourceService());
            _resolver = builder.Build();
        }

        [TearDown]
        public void TearDown() => _resolver.Dispose();

        [Test]
        public void DefaultSettings_HaveEveryToggleOn()
        {
            var config = Load<DefaultSettingsConfig>();

            foreach (SettingId id in Enum.GetValues(typeof(SettingId)))
            {
                Assert.IsTrue(config.IsEnabled(id), id.ToString());
            }
        }

        [Test]
        public void SettingsPopup_HasItsAnimation()
        {
            var config = Load<SettingsPopupConfig>();

            Assert.AreEqual(0.15f, config.AnimationSeconds);
            Assert.AreEqual(0.85f, config.HiddenScale);
        }

        [Test]
        public void DefaultBalances_HaveEveryCurrency()
        {
            var config = Load<DefaultBalancesConfig>();

            CollectionAssert.AreEquivalent(Currency.All.Select(currency => currency.Id), config.Balances.Select(entry => entry.CurrencyId));
        }


        private TConfig Load<TConfig>() where TConfig : ScriptableObject => _resolver.Resolve<IConfigService>()
            .LoadAsync<TConfig>(CancellationToken.None).GetAwaiter().GetResult();
    }
}
