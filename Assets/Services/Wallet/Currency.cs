using System;
using System.Collections.Generic;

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
}
