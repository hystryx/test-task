using System.Collections.Generic;

namespace TreasureHunt.Level
{
    /// <summary>The setup of one round. The level number is its position in the list.</summary>
    public sealed class LevelData
    {
        public LevelData(int chests, int attempts, IReadOnlyList<RewardDefinition> chestRewards)
        {
            Chests = chests;
            Attempts = attempts;
            ChestRewards = chestRewards;
        }

        public int Chests { get; }
        public int Attempts { get; }
        public IReadOnlyList<RewardDefinition> ChestRewards { get; }
    }
}
