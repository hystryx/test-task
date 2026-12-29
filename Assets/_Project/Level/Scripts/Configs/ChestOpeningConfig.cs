using UnityEngine;

namespace TreasureHunt.Level
{
    /// <summary>0 or less opens the chest at once.</summary>
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/ChestOpening")]
    public sealed class ChestOpeningConfig : ScriptableObject
    {
        [SerializeField] private float _openingSeconds;

        public float OpeningSeconds => _openingSeconds;
    }
}
