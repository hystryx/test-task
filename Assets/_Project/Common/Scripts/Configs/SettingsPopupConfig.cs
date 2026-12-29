using UnityEngine;

namespace TreasureHunt.Common
{
    /// <summary>How the settings popup appears and disappears.</summary>
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/SettingsPopup")]
    public sealed class SettingsPopupConfig : ScriptableObject
    {
        [SerializeField] private float _animationSeconds;
        [SerializeField] private float _hiddenScale;

        public float AnimationSeconds => _animationSeconds;
        public float HiddenScale => _hiddenScale;
    }
}
