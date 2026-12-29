using System;
using System.Collections.Generic;
using UnityEngine;

namespace TreasureHunt.Wallet
{
    /// <summary>Balances of currencies missing in the save. Its asset is project content.</summary>
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/DefaultBalances")]
    public sealed class DefaultBalancesConfig : ScriptableObject
    {
        [SerializeField] private Entry[] _balances;

        public IReadOnlyList<Entry> Balances => _balances;

        [Serializable]
        public struct Entry
        {
            [SerializeField] private string _currencyId;
            [SerializeField] private long _amount;

            public string CurrencyId => _currencyId;
            public long Amount => _amount;
        }
    }
}
