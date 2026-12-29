using TreasureHunt.Config;
using TreasureHunt.Wallet;
using VContainer;

namespace TreasureHunt.Common
{
    public static class DefaultBalancesRegistration
    {
        public static void RegisterDefaultBalances(this IContainerBuilder builder)
        {
            builder.Register<IConfigProvider<DefaultBalances>, MockDefaultBalancesProvider>(Lifetime.Singleton);
        }
    }
}
