using UnityEngine;

namespace TreasureHunt.Level
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/ChestOpening")]
    internal sealed class ChestOpeningAsset : ScriptableObject
    {
        [SerializeField] private float _openingSeconds = 1f;

        public float OpeningSeconds => _openingSeconds;
    }
}
