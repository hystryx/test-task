using UnityEngine;

namespace TreasureHunt.Level
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/ChestLayout")]
    internal sealed class ChestLayoutAsset : ScriptableObject
    {
        [SerializeField] private Vector2 _cellSize;
        [SerializeField] private float _maxScale;

        public Vector2 CellSize => _cellSize;
        public float MaxScale => _maxScale;
    }
}
