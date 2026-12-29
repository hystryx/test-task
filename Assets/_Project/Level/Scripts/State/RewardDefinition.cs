using TreasureHunt.Wallet;

namespace TreasureHunt.Level
{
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
