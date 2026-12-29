using TreasureHunt.Config;
using TreasureHunt.Wallet;
using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Common
{
    public sealed class CommonConfigsInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<IConfigProvider<DefaultBalances>, DefaultBalancesProvider>(Lifetime.Singleton);
            builder.Register<IConfigProvider<DefaultSettingsConfig>, DefaultSettingsConfigProvider>(Lifetime.Singleton);
            builder.Register<IConfigProvider<SettingsPopupConfig>, SettingsPopupConfigProvider>(Lifetime.Singleton);
        }
    }
}
