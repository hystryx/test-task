using System.Linq;
using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;
using TreasureHunt.Wallet;

namespace TreasureHunt.Common
{
    internal sealed class DefaultBalancesProvider : ScriptableConfigProvider<DefaultBalancesAsset, DefaultBalances>
    {
        public DefaultBalancesProvider(IResourceService resources) : base(resources)
        {
        }

        protected override DefaultBalances Map(DefaultBalancesAsset asset) => new(asset.Balances.ToDictionary(entry => entry.CurrencyId, entry => entry.Amount));
    }
}
