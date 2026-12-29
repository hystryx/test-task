using System.Collections.Generic;

namespace TreasureHunt.Wallet
{
    /// <summary>Balances of currencies missing in the save. Its asset and provider are project code.</summary>
    public sealed class DefaultBalances
    {
        public const string ConfigKey = "Assets/_Project/Common/Content/Configs/DefaultBalances.asset";

        public DefaultBalances(IReadOnlyDictionary<string, long> balances)
        {
            Balances = balances;
        }

        public IReadOnlyDictionary<string, long> Balances { get; }
    }
}
