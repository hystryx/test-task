using System.Collections.Generic;
using TreasureHunt.Wallet;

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

    /// <summary>A reward the game may roll: a currency and an amount range.</summary>
    public sealed class RewardDefinition
    {
        public RewardDefinition(Currency currency, long minAmount, long maxAmount)
        {
            Currency = currency;
            MinAmount = minAmount;
            MaxAmount = maxAmount;
        }

        public Currency Currency { get; }
        public long MinAmount { get; }
        public long MaxAmount { get; }
    }
}
