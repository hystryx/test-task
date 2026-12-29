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
        }
    }
}
