using TreasureHunt.Wallet;

namespace TreasureHunt.Level
{
    public readonly struct Reward
    {
        public Reward(Currency currency, long amount)
        {
            Currency = currency;
            Amount = amount;
        }

        public Currency Currency { get; }
        public long Amount { get; }
    }
}
