using UnityEngine;

namespace TreasureHunt.Common
{
    public sealed class SafeAreaView : MonoBehaviour
    {
        [SerializeField] private RectTransform _root;

        public RectTransform Root => _root;
    }
}
