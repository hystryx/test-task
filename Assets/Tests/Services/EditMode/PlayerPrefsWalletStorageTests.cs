using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace TreasureHunt.Wallet.Tests
{
    public sealed class PlayerPrefsWalletStorageTests
    {
        private string _key;

        [SetUp]
        public void SetUp() => _key = "TreasureHunt.Tests." + Guid.NewGuid();

        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteKey(_key);
            PlayerPrefs.Save();
        }

        [Test]
        public void Load_WithoutSave_IsEmpty() => Assert.IsEmpty(Load());

        [Test]
        public void SavedBalances_AreLoadedByANewStorage()
        {
            var balances = new Dictionary<string, long> { { "coins", long.MaxValue }, { "gems", 0 } };

            new PlayerPrefsWalletStorage(_key).SaveAsync(balances, CancellationToken.None).GetAwaiter().GetResult();

            CollectionAssert.AreEquivalent(balances, Load());
        }

        [Test]
        public void Load_OfABrokenSave_LogsAndIsEmpty()
        {
            PlayerPrefs.SetString(_key, "{broken");
            LogAssert.Expect(LogType.Error, new Regex("wallet save is broken"));

            Assert.IsEmpty(Load());
        }

        private IReadOnlyDictionary<string, long> Load() =>
            new PlayerPrefsWalletStorage(_key).LoadAsync(CancellationToken.None).GetAwaiter().GetResult();
    }
}
