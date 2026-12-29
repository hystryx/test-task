using UnityEngine;

namespace TreasureHunt.Level
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/RewardFlight")]
    internal sealed class RewardFlightAsset : ScriptableObject
    {
        [SerializeField] private float _seconds;
        [SerializeField] private float _arc;
        [SerializeField] private float _iconSize;

        public float Seconds => _seconds;
        public float Arc => _arc;
        public float IconSize => _iconSize;
    }
}
