using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Level
{
    /// <summary>The currency icon that flies from a chest to its counter.</summary>
    public sealed class FlyingRewardView : MonoBehaviour
    {
        [SerializeField] private RectTransform _root;
        [SerializeField] private Image _icon;

        public RectTransform Root => _root;
        public Image Icon => _icon;
    }
}
