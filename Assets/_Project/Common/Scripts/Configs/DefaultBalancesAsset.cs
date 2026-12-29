using System;
using System.Collections.Generic;
using UnityEngine;

namespace TreasureHunt.Common
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/DefaultBalances")]
    internal sealed class DefaultBalancesAsset : ScriptableObject
    {
        [SerializeField] private Entry[] _balances;

        public IReadOnlyList<Entry> Balances => _balances;

        [Serializable]
        public struct Entry
        {
            public string CurrencyId;
            public long Amount;
        }
    }
}
