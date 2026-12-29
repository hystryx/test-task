using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using TreasureHunt.Config;
using UnityEngine;

namespace TreasureHunt.Wallet
{
    internal sealed class Wallet : IWallet
    {
        private readonly Dictionary<string, long> _balances = new();
        private readonly IConfigService _configs;
        private readonly IWalletStorage _storage;
        private readonly IPublisher<BalanceChangedMessage> _changed;
        private bool _saving;
        private bool _unsaved;

        public Wallet(IConfigService configs, IWalletStorage storage, IPublisher<BalanceChangedMessage> changed)
        {
            _configs = configs;
            _storage = storage;
            _changed = changed;
        }

        public async UniTask InitializeAsync(CancellationToken ct)
        {
            var saved = await _storage.LoadAsync(ct);
            var defaults = await _configs.LoadAsync<DefaultBalancesConfig>(ct);
            foreach (var entry in defaults.Balances)
            {
                _balances[entry.CurrencyId] = entry.Amount;
            }
            foreach (var pair in saved)
            {
                _balances[pair.Key] = pair.Value;
            }
        }

        public long GetBalance(Currency currency) => _balances.TryGetValue(currency.Id, out var value) ? value : 0;

        public void Add(Currency currency, long amount)
        {
            ThrowIfNotPositive(amount);
            Set(currency, checked(GetBalance(currency) + amount));
        }

        public bool TrySpend(Currency currency, long amount)
        {
            ThrowIfNotPositive(amount);
            var balance = GetBalance(currency);
            if (balance < amount)
            {
                return false;
            }
            Set(currency, balance - amount);
            return true;
        }

        private static void ThrowIfNotPositive(long amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
        }

        private void Set(Currency currency, long balance)
        {
            _balances[currency.Id] = balance;
            _unsaved = true;
            if (!_saving)
            {
                SaveAsync().Forget();
            }
            _changed.Publish(new BalanceChangedMessage { Currency = currency, Balance = balance });
        }

        /// <summary>One write at a time. Changes made during a write go into the next one.</summary>
        private async UniTaskVoid SaveAsync()
        {
            _saving = true;
            while (_unsaved)
            {
                _unsaved = false;
                try
                {
                    await _storage.SaveAsync(new Dictionary<string, long>(_balances), CancellationToken.None);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }

            _saving = false;
        }
    }
}
