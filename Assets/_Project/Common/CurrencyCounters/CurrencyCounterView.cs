using TMPro;
using UnityEngine;

namespace TreasureHunt.Common
{
    public sealed class CurrencyCounterView : MonoBehaviour
    {
        [SerializeField] private string _currencyId;
        [SerializeField] private RectTransform _icon;
        [SerializeField] private TMP_Text _amount;

        public string CurrencyId => _currencyId;
        /// <summary>Where a flying reward of this currency lands.</summary>
        public RectTransform Icon => _icon;
        public TMP_Text Amount => _amount;
    }
}
