using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using TreasureHunt.Config;
using TreasureHunt.Wallet;

namespace TreasureHunt.Common
{
    internal sealed class MockDefaultBalancesProvider : IConfigProvider<DefaultBalances>
    {
        public UniTask<DefaultBalances> LoadAsync(string key, CancellationToken ct) =>
            UniTask.FromResult(new DefaultBalances(new Dictionary<string, long>
            {
                { CurrencyIds.Coins, 0 },
                { CurrencyIds.Gems, 0 }
            }));
    }
}
