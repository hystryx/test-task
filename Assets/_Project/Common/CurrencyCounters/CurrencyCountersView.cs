using System.Collections.Generic;
using UnityEngine;

namespace TreasureHunt.Common
{
    public sealed class CurrencyCountersView : MonoBehaviour
    {
        [SerializeField] private CurrencyCounterView[] _counters;

        public IReadOnlyList<CurrencyCounterView> Counters => _counters;
    }
}
