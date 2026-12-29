using UnityEngine;

namespace TreasureHunt.Level
{
    /// <summary>CellSize: world size a chest of scale 1 takes, with the gap. MaxScale: so that tablets do not get giant chests.</summary>
    public sealed class ChestLayoutConfig
    {
        public const string ConfigKey = "Assets/_Project/Level/Content/Configs/ChestLayout.asset";

        public ChestLayoutConfig(Vector2 cellSize, float maxScale)
        {
            CellSize = cellSize;
            MaxScale = maxScale;
        }

        public Vector2 CellSize { get; }
        public float MaxScale { get; }
    }
}
