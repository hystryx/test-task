using TMPro;
using TreasureHunt.Common;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Meta
{
    public sealed class HomeView : MonoBehaviour
    {
        [SerializeField] private CurrencyCountersView _counters;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private Button _startButton;
        [SerializeField] private GameObject _comingSoon;

        public CurrencyCountersView Counters => _counters;
        public Button SettingsButton => _settingsButton;
        public TMP_Text LevelText => _levelText;
        public Button StartButton => _startButton;
        /// <summary>Non-clickable, shown instead of the start button after the last level.</summary>
        public GameObject ComingSoon => _comingSoon;
    }
}
