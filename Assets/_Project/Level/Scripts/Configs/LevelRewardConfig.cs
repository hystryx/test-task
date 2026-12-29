using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TreasureHunt.Level
{
    /// <summary>Given on a win: one definition is rolled.</summary>
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/LevelReward")]
    public sealed class LevelRewardConfig : ScriptableObject
    {
        [SerializeField] private Entry[] _rewards;

        private RewardDefinition[] _definitions;

        public IReadOnlyList<RewardDefinition> Rewards => _definitions ??= _rewards
            .Select(entry => new RewardDefinition(entry.CurrencyId, entry.MinAmount, entry.MaxAmount))
            .ToArray();

        [Serializable]
        private struct Entry
        {
            public string CurrencyId;
            public long MinAmount;
            public long MaxAmount;
        }
    }
}
