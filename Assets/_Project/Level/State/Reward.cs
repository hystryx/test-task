namespace TreasureHunt.Level
{
    public readonly struct Reward
    {
        public Reward(string currencyId, long amount)
        {
            CurrencyId = currencyId;
            Amount = amount;
        }

        public string CurrencyId { get; }
        public long Amount { get; }
    }
}
