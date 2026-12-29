using UnityEngine;

namespace TreasureHunt.Level
{
    /// <summary>CellSize: world size a chest of scale 1 takes, with the gap. MaxScale: so that tablets do not get giant chests.</summary>
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/ChestLayout")]
    public sealed class ChestLayoutConfig : ScriptableObject
    {
        [SerializeField] private Vector2 _cellSize;
        [SerializeField] private float _maxScale;

        public Vector2 CellSize => _cellSize;
        public float MaxScale => _maxScale;
    }
}
