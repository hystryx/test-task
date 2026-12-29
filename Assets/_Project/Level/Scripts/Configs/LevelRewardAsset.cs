using System;
using System.Collections.Generic;
using UnityEngine;

namespace TreasureHunt.Level
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/LevelReward")]
    internal sealed class LevelRewardAsset : ScriptableObject
    {
        [SerializeField] private Entry[] _rewards;

        public IReadOnlyList<Entry> Rewards => _rewards;

        [Serializable]
        public struct Entry
        {
            public string CurrencyId;
            public long MinAmount;
            public long MaxAmount;
        }
    }
}
