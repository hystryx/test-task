using TreasureHunt.Common;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Level
{
    public sealed class LossPopupView : MonoBehaviour
    {
        [SerializeField] private SafeAreaView _safeArea;
        [SerializeField] private Button _retryButton;

        public SafeAreaView SafeArea => _safeArea;
        public Button RetryButton => _retryButton;
    }
}
