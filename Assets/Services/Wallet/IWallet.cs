using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt.Wallet
{
    /// <summary>A currency of the game. Saves, configs and level files hold its id.</summary>
    public readonly struct Currency : IEquatable<Currency>
    {
        public static readonly Currency Coins = new("coins", "currency.coins", "Coins");
        public static readonly Currency Gems = new("gems", "currency.gems", "Gems");

        public static readonly IReadOnlyList<Currency> All = new[] { Coins, Gems };

        public Currency(string id, string nameKey, string name)
        {
            Id = id;
            NameKey = nameKey;
            Name = name;
        }

        public string Id { get; }
        /// <summary>The key of the name in a localization table.</summary>
        public string NameKey { get; }
        /// <summary>The name shown while there are no localization tables.</summary>
        public string Name { get; }

        public static bool TryFind(string id, out Currency currency)
        {
            foreach (var known in All)
            {
                if (known.Id == id)
                {
                    currency = known;
                    return true;
                }
            }

            currency = default;
            return false;
        }

        /// <summary>Throws ArgumentException for an id the game does not have.</summary>
        public static Currency Find(string id) => TryFind(id, out var currency)
            ? currency
            : throw new ArgumentException($"Unknown currency: {id}", nameof(id));

        public bool Equals(Currency other) => Id == other.Id;

        public override bool Equals(object obj) => obj is Currency other && Equals(other);

        public override int GetHashCode() => Id?.GetHashCode() ?? 0;

        public override string ToString() => Id;
    }

    /// <summary>An amount of a currency that was won.</summary>
    public readonly struct Reward
    {
        public Reward(Currency currency, long amount)
        {
            Currency = currency;
            Amount = amount;
        }

        public Currency Currency { get; }
        public long Amount { get; }
    }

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
