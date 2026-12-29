using UnityEngine;

namespace TreasureHunt.Common
{
    /// <summary>On the root of the meta and level scenes: where the content prefabs are created.</summary>
    public sealed class SceneRootView : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private RectTransform _screenRoot;
        [SerializeField] private RectTransform _rewardRoot;
        [SerializeField] private RectTransform _popupRoot;
        [SerializeField] private Transform _worldRoot;

        public Camera Camera => _camera;
        /// <summary>The screen and its top bar.</summary>
        public RectTransform ScreenRoot => _screenRoot;
        /// <summary>Flying rewards, above the screen.</summary>
        public RectTransform RewardRoot => _rewardRoot;
        public RectTransform PopupRoot => _popupRoot;
        /// <summary>Chests and effects.</summary>
        public Transform WorldRoot => _worldRoot;
    }
}
