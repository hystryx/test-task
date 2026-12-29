using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace TreasureHunt.Common
{
    /// <summary>All saved toggles are one JSON string under one key.</summary>
    internal sealed class PlayerPrefsSettingsStorage : ISettingsStorage
    {
        public const string DefaultKey = "TreasureHunt.Settings";

        private readonly string _key;

        public PlayerPrefsSettingsStorage(string key)
        {
            _key = key;
        }

        public IReadOnlyDictionary<SettingId, bool> Load()
        {
            var saved = new Dictionary<SettingId, bool>();
            var json = PlayerPrefs.GetString(_key, string.Empty);
            if (json.Length == 0)
            {
                return saved;
            }

            try
            {
                foreach (var entry in JsonUtility.FromJson<SaveData>(json).Entries)
                {
                    if (Enum.TryParse(entry.Id, out SettingId id))
                    {
                        saved[id] = entry.Enabled;
                    }
                }
            }
            catch (ArgumentException exception)
            {
                // A broken save must not stop the game from starting.
                Debug.LogError($"The settings save is broken and is ignored: {exception.Message}");
                saved.Clear();
            }

            return saved;
        }

        public void Save(IReadOnlyDictionary<SettingId, bool> saved)
        {
            using var pooled = ListPool<Entry>.Get(out var entries);
            var data = new SaveData { Entries = entries };
            foreach (var pair in saved)
            {
                data.Entries.Add(new Entry { Id = pair.Key.ToString(), Enabled = pair.Value });
            }

            PlayerPrefs.SetString(_key, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        [Serializable]
        private sealed class SaveData
        {
            public List<Entry> Entries;
        }

        [Serializable]
        private struct Entry
        {
            public string Id;
            public bool Enabled;
        }
    }
}
