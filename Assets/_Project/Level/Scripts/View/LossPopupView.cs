using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Level
{
    public sealed class LossPopupView : MonoBehaviour
    {
        [SerializeField] private Button _retryButton;

        public Button RetryButton => _retryButton;
    }
}
