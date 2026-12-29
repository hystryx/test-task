using UnityEngine;

namespace TreasureHunt.Level
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/LevelOrder")]
    internal sealed class LevelOrderAsset : ScriptableObject
    {
        [SerializeField] private int _homeFromLevel = 5;

        public int HomeFromLevel => _homeFromLevel;
    }
}
