namespace TreasureHunt.Level
{
    /// <summary>A reward the game may roll: a currency and an amount range.</summary>
    public sealed class RewardDefinition
    {
        public RewardDefinition(string currencyId, long minAmount, long maxAmount)
        {
            CurrencyId = currencyId;
            MinAmount = minAmount;
            MaxAmount = maxAmount;
        }

        public string CurrencyId { get; }
        public long MinAmount { get; }
        public long MaxAmount { get; }
    }
}
