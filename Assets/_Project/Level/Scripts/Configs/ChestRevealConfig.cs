using UnityEngine;

namespace TreasureHunt.Level
{
    /// <summary>How long the next visual waits after a chest is revealed.</summary>
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/ChestReveal")]
    public sealed class ChestRevealConfig : ScriptableObject
    {
        [SerializeField] private float _seconds;

        public float Seconds => _seconds;
    }
}
