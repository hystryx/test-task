using System.Collections.Generic;

namespace TreasureHunt.Common
{
    public static class CurrencyIds
    {
        public const string Coins = "coins";
        public const string Gems = "gems";

        public static readonly IReadOnlyList<string> All = new[] { Coins, Gems };
    }
}
