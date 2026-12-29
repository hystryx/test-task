using System;
using TMPro;
using TreasureHunt.Common;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Level
{
    public sealed class LevelHudView : MonoBehaviour
    {
        [SerializeField] private CurrencyCountersView _counters;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private TMP_Text _attemptsText;

        public event Action SettingsClicked;

        public CurrencyCountersView Counters => _counters;
        public Button SettingsButton => _settingsButton;
        public TMP_Text LevelText => _levelText;
        public TMP_Text AttemptsText => _attemptsText;

        private void Awake() => _settingsButton.onClick.AddListener(() => SettingsClicked?.Invoke());
    }
}
