using UnityEngine;

namespace TreasureHunt.Common
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/SettingsPopup")]
    internal sealed class SettingsPopupAsset : ScriptableObject
    {
        [SerializeField] private float _animationSeconds;
        [SerializeField] private float _hiddenScale;

        public float AnimationSeconds => _animationSeconds;
        public float HiddenScale => _hiddenScale;
    }
}
