using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TreasureHunt.Wallet;

namespace TreasureHunt.Common.Tests
{
    public sealed class DefaultBalancesProviderTests
    {
        [Test]
        public void Asset_HasABalanceForEveryCurrency()
        {
            var provider = new DefaultBalancesProvider(new AssetDatabaseResourceService());

            var config = provider.LoadAsync(DefaultBalances.ConfigKey, CancellationToken.None)
                .GetAwaiter().GetResult();

            CollectionAssert.AreEquivalent(CurrencyIds.All, config.Balances.Keys);
        }
    }
}
