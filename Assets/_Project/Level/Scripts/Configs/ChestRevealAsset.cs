using UnityEngine;

namespace TreasureHunt.Level
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/ChestReveal")]
    internal sealed class ChestRevealAsset : ScriptableObject
    {
        [SerializeField] private float _seconds;

        public float Seconds => _seconds;
    }
}
