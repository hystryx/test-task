using System.Collections.Generic;

namespace TreasureHunt.Level
{
    /// <summary>Given on a win: one definition is rolled.</summary>
    public sealed class LevelRewardConfig
    {
        public const string ConfigKey = "Assets/_Project/Level/Content/Configs/LevelReward.asset";

        public LevelRewardConfig(IReadOnlyList<RewardDefinition> rewards)
        {
            Rewards = rewards;
        }

        public IReadOnlyList<RewardDefinition> Rewards { get; }
    }
}
