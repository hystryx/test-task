using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt.Wallet
{
    public interface IWalletStorage
    {
        UniTask<IReadOnlyDictionary<string, long>> LoadAsync(CancellationToken ct);
        /// <summary>The balances are valid only until the returned task completes.</summary>
        UniTask SaveAsync(IReadOnlyDictionary<string, long> balances, CancellationToken ct);
    }
}
