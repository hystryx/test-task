using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Pool;

namespace TreasureHunt.Wallet
{
    /// <summary>All balances are one JSON string under one key.</summary>
    internal sealed class PlayerPrefsWalletStorage : IWalletStorage
    {
        public const string DefaultKey = "TreasureHunt.Wallet";

        private readonly string _key;

        public PlayerPrefsWalletStorage(string key)
        {
            _key = key;
        }

        public UniTask<IReadOnlyDictionary<string, long>> LoadAsync(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var balances = new Dictionary<string, long>();
            var json = PlayerPrefs.GetString(_key, string.Empty);
            if (json.Length > 0)
            {
                try
                {
                    foreach (var entry in JsonUtility.FromJson<Save>(json).Entries)
                    {
                        balances[entry.CurrencyId] = entry.Balance;
                    }
                }
                catch (ArgumentException exception)
                {
                    // A broken save must not stop the game from starting.
                    Debug.LogError($"The wallet save is broken and is ignored: {exception.Message}");
                }
            }

            return UniTask.FromResult<IReadOnlyDictionary<string, long>>(balances);
        }

        public UniTask SaveAsync(IReadOnlyDictionary<string, long> balances, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            using var pooled = ListPool<Entry>.Get(out var entries);
            var save = new Save { Entries = entries };
            foreach (var pair in balances)
            {
                save.Entries.Add(new Entry { CurrencyId = pair.Key, Balance = pair.Value });
            }
            PlayerPrefs.SetString(_key, JsonUtility.ToJson(save));
            PlayerPrefs.Save();
            return UniTask.CompletedTask;
        }

        [Serializable]
        private sealed class Save
        {
            public List<Entry> Entries;
        }

        [Serializable]
        private struct Entry
        {
            public string CurrencyId;
            public long Balance;
        }
    }
}
