using UnityEngine;

namespace TreasureHunt.Level
{
    /// <summary>A win on this level number or above leads to Home.</summary>
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/LevelOrder")]
    public sealed class LevelOrderConfig : ScriptableObject
    {
        [SerializeField] private int _homeFromLevel;

        public int HomeFromLevel => _homeFromLevel;
    }
}
