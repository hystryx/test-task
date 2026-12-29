using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt.Wallet
{
    public interface IWallet
    {
        UniTask InitializeAsync(CancellationToken ct);
        long GetBalance(Currency currency);
        /// <summary>Throws ArgumentOutOfRangeException when the amount is 0 or less.</summary>
        void Add(Currency currency, long amount);
        /// <summary>Returns false and changes nothing when there are not enough funds.</summary>
        bool TrySpend(Currency currency, long amount);
    }
}
