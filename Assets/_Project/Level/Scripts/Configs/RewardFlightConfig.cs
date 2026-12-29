using UnityEngine;

namespace TreasureHunt.Level
{
    /// <summary>The flight of a reward to its counter. Arc: world units the path bends upwards.</summary>
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/RewardFlight")]
    public sealed class RewardFlightConfig : ScriptableObject
    {
        [SerializeField] private float _seconds;
        [SerializeField] private float _arc;
        [SerializeField] private float _iconSize;

        public float Seconds => _seconds;
        public float Arc => _arc;
        public float IconSize => _iconSize;
    }
}
