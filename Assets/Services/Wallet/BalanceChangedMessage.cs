namespace TreasureHunt.Wallet
{
    public readonly struct BalanceChangedMessage
    {
        public BalanceChangedMessage(string currencyId, long balance)
        {
            CurrencyId = currencyId;
            Balance = balance;
        }

        public string CurrencyId { get; }
        public long Balance { get; }
    }
}
