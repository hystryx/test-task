using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt.Wallet
{
    public interface IWallet
    {
        UniTask InitializeAsync(CancellationToken ct);
        long GetBalance(string currencyId);
        /// <summary>Throws ArgumentOutOfRangeException when the amount is 0 or less.</summary>
        void Add(string currencyId, long amount);
        /// <summary>Returns false and changes nothing when there are not enough funds.</summary>
        bool TrySpend(string currencyId, long amount);
    }
}
