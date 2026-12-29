using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt.Wallet
{
    public interface IWalletStorage
    {
        UniTask<IReadOnlyDictionary<string, long>> LoadAsync(CancellationToken ct);
        UniTask SaveAsync(IReadOnlyDictionary<string, long> balances, CancellationToken ct);
    }
}
