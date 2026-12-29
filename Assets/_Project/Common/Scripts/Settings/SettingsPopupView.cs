using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Common
{
    public sealed class SettingsPopupView : MonoBehaviour
    {
        [SerializeField] private SafeAreaView _safeArea;
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private RectTransform _panel;
        [SerializeField] private Button _closeButton;
        [SerializeField] private Button _homeButton;
        [SerializeField] private Toggle _sound;
        [SerializeField] private Toggle _music;
        [SerializeField] private Toggle _haptics;

        public SafeAreaView SafeArea => _safeArea;
        public CanvasGroup Group => _group;
        public RectTransform Panel => _panel;
        public Button CloseButton => _closeButton;
        public Button HomeButton => _homeButton;

        public Toggle ToggleOf(SettingId id) => id switch
        {
            SettingId.Sound => _sound,
            SettingId.Music => _music,
            _ => _haptics
        };
    }
}
