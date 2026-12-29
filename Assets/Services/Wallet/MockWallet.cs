using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using TreasureHunt.Config;

namespace TreasureHunt.Wallet
{
    /// <summary>In memory only: nothing is saved.</summary>
    internal sealed class MockWallet : IWallet
    {
        private readonly Dictionary<string, long> _balances = new();
        private readonly IConfigService _configs;
        private readonly IPublisher<BalanceChangedMessage> _changed;

        public MockWallet(IConfigService configs, IPublisher<BalanceChangedMessage> changed)
        {
            _configs = configs;
            _changed = changed;
        }

        public async UniTask InitializeAsync(CancellationToken ct)
        {
            var defaults = await _configs.LoadAsync<DefaultBalances>(DefaultBalances.ConfigKey, ct);
            foreach (var pair in defaults.Balances) _balances[pair.Key] = pair.Value;
        }

        public long GetBalance(string currencyId) => _balances.TryGetValue(currencyId, out var value) ? value : 0;

        public void Add(string currencyId, long amount)
        {
            ThrowIfNotPositive(amount);
            Set(currencyId, GetBalance(currencyId) + amount);
        }

        public bool TrySpend(string currencyId, long amount)
        {
            ThrowIfNotPositive(amount);
            if (GetBalance(currencyId) < amount) return false;
            Set(currencyId, GetBalance(currencyId) - amount);
            return true;
        }

        private static void ThrowIfNotPositive(long amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        }

        private void Set(string currencyId, long balance)
        {
            _balances[currencyId] = balance;
            _changed.Publish(new BalanceChangedMessage(currencyId, balance));
        }
    }
}
