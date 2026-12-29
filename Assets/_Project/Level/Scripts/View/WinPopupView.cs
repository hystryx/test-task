using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Level
{
    public sealed class WinPopupView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _buttonText;
        [SerializeField] private TMP_Text _rewardText;
        [SerializeField] private Image[] _loot;

        public Button Button => _button;
        /// <summary>Continue or Home.</summary>
        public TMP_Text ButtonText => _buttonText;
        public TMP_Text RewardText => _rewardText;
        /// <summary>The treasure drawn over the chest.</summary>
        public Image[] Loot => _loot;
    }
}
