using System.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using NUnit.Framework;
using TreasureHunt.Config;
using UnityEngine;
using UnityEngine.TestTools;

namespace TreasureHunt.Wallet.Tests
{
    public sealed class WalletTests
    {
        private FakeStorage _storage;
        private FakePublisher _published;

        [SetUp]
        public void SetUp()
        {
            _storage = new FakeStorage();
            _published = new FakePublisher();
        }

        [Test]
        public void Initialize_GivesDefaultsOnlyToCurrenciesMissingInTheSave()
        {
            _storage.Saved["coins"] = 7;

            var wallet = Create(("coins", 100), ("gems", 5));

            Assert.AreEqual(7, wallet.GetBalance(Currency.Coins));
            Assert.AreEqual(5, wallet.GetBalance(Currency.Gems));
        }

        [Test]
        public void Add_ChangesSavesAndPublishes()
        {
            var wallet = Create(("coins", 1));

            wallet.Add(Currency.Coins, 10);

            Assert.AreEqual(11, wallet.GetBalance(Currency.Coins));
            Assert.AreEqual(11, _storage.Writes[0]["coins"]);
            Assert.AreEqual(("coins", 11L), _published.Messages[0]);
        }

        [Test]
        public void TrySpend_WithEnoughFunds_Spends()
        {
            var wallet = Create(("coins", 10));

            Assert.IsTrue(wallet.TrySpend(Currency.Coins, 10));
            Assert.AreEqual(0, wallet.GetBalance(Currency.Coins));
            Assert.AreEqual(0, _storage.Writes[0]["coins"]);
        }

        [Test]
        public void TrySpend_WithNotEnoughFunds_ChangesNothing()
        {
            var wallet = Create(("coins", 10));

            Assert.IsFalse(wallet.TrySpend(Currency.Coins, 11));
            Assert.AreEqual(10, wallet.GetBalance(Currency.Coins));
            Assert.IsEmpty(_storage.Writes);
            Assert.IsEmpty(_published.Messages);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void AmountNotPositive_Throws(long amount)
        {
            var wallet = Create(("coins", 10));

            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.Add(Currency.Coins, amount));
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.TrySpend(Currency.Coins, amount));
            Assert.AreEqual(10, wallet.GetBalance(Currency.Coins));
        }

        [Test]
        public void UnknownCurrency_IsZeroAndCanBeAdded()
        {
            var wallet = Create(("coins", 10));

            Assert.AreEqual(0, wallet.GetBalance(Keys));
            Assert.IsFalse(wallet.TrySpend(Keys, 1));
            wallet.Add(Keys, 2);
            Assert.AreEqual(2, wallet.GetBalance(Keys));
        }

        [Test]
        public void ChangesDuringAWrite_AreWrittenOnceAfterIt()
        {
            var wallet = Create(("coins", 0));
            var first = _storage.Hold();

            wallet.Add(Currency.Coins, 1);
            wallet.Add(Currency.Coins, 2);
            wallet.Add(Currency.Coins, 3);
            Assert.AreEqual(1, _storage.Writes.Count);

            first.TrySetResult();

            Assert.AreEqual(2, _storage.Writes.Count);
            Assert.AreEqual(1, _storage.Writes[0]["coins"]);
            Assert.AreEqual(6, _storage.Writes[1]["coins"]);
        }

        [Test]
        public void FailedWrite_IsLoggedAndTheNextChangeIsSaved()
        {
            var wallet = Create(("coins", 0));
            var first = _storage.Hold();
            wallet.Add(Currency.Coins, 1);
            LogAssert.Expect(LogType.Exception, new Regex("Disk full"));

            first.TrySetException(new IOException("Disk full"));
            wallet.Add(Currency.Coins, 2);

            Assert.AreEqual(3, wallet.GetBalance(Currency.Coins));
            Assert.AreEqual(3, _storage.Writes[1]["coins"]);
        }

        private IWallet Create(params (string Id, long Amount)[] defaults)
        {
            var entries = string.Join(",",
                defaults.Select(entry => $"{{\"_currencyId\":\"{entry.Id}\",\"_amount\":{entry.Amount}}}"));
            var config = ScriptableObject.CreateInstance<DefaultBalancesConfig>();
            JsonUtility.FromJsonOverwrite($"{{\"_balances\":[{entries}]}}", config);
            var wallet = new Wallet(new FakeConfigs(config), _storage, _published);
            wallet.InitializeAsync(CancellationToken.None).GetAwaiter().GetResult();
            return wallet;
        }

        private static readonly Currency Keys = new("keys", "currency.keys", "Keys");

        private sealed class FakeConfigs : IConfigService
        {
            private readonly DefaultBalancesConfig _config;

            public FakeConfigs(DefaultBalancesConfig config)
            {
                _config = config;
            }

            public UniTask<TConfig> LoadAsync<TConfig>(CancellationToken ct) where TConfig : ScriptableObject =>
                UniTask.FromResult((TConfig)(ScriptableObject)_config);

            public UniTask PreloadAsync(CancellationToken ct) => UniTask.CompletedTask;
        }

        private sealed class FakeStorage : IWalletStorage
        {
            private UniTaskCompletionSource _held;

            public Dictionary<string, long> Saved { get; } = new();
            public List<IReadOnlyDictionary<string, long>> Writes { get; } = new();

            /// <summary>The next write does not finish until the returned source is completed.</summary>
            public UniTaskCompletionSource Hold() => _held = new UniTaskCompletionSource();

            public UniTask<IReadOnlyDictionary<string, long>> LoadAsync(CancellationToken ct) =>
                UniTask.FromResult<IReadOnlyDictionary<string, long>>(Saved);

            public UniTask SaveAsync(IReadOnlyDictionary<string, long> balances, CancellationToken ct)
            {
                Writes.Add(new Dictionary<string, long>(balances));
                var held = _held;
                _held = null;
                return held?.Task ?? UniTask.CompletedTask;
            }
        }

        private sealed class FakePublisher : IPublisher<BalanceChangedMessage>
        {
            public List<(string, long)> Messages { get; } = new();

            public void Publish(BalanceChangedMessage message) =>
                Messages.Add((message.Currency.Id, message.Balance));
        }
    }
}
