using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TreasureHunt.Config;

namespace TreasureHunt.Common.Tests
{
    public sealed class CommonConfigProvidersTests
    {
        private readonly AssetDatabaseResourceService _resources = new();

        [Test]
        public void DefaultSettings_HaveEveryToggleOn()
        {
            var config = Load(new DefaultSettingsConfigProvider(_resources), DefaultSettingsConfig.ConfigKey);

            foreach (SettingId id in Enum.GetValues(typeof(SettingId)))
            {
                Assert.IsTrue(config.Values[id], id.ToString());
            }
        }

        [Test]
        public void SettingsPopup_HasItsAnimation()
        {
            var config = Load(new SettingsPopupConfigProvider(_resources), SettingsPopupConfig.ConfigKey);

            Assert.AreEqual(0.15f, config.AnimationSeconds);
            Assert.AreEqual(0.85f, config.HiddenScale);
        }

        private static T Load<T>(IConfigProvider<T> provider, string key) where T : class =>
            provider.LoadAsync(key, CancellationToken.None).GetAwaiter().GetResult();
    }
}
