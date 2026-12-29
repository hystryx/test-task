using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Common
{
    public sealed class CurrencyCounterView : MonoBehaviour
    {
        [SerializeField] private string _currencyId;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _amount;

        public string CurrencyId => _currencyId;
        /// <summary>Where a flying reward of this currency lands.</summary>
        public Image Icon => _icon;
        public TMP_Text Amount => _amount;
    }
}
