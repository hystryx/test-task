using System;
using UnityEngine;

namespace TreasureHunt.Common
{
    /// <summary>All toggles are one JSON string under one key.</summary>
    internal sealed class PlayerPrefsSettingsStorage : ISettingsStorage
    {
        public const string DefaultKey = "TreasureHunt.Settings";

        private readonly string _key;

        public PlayerPrefsSettingsStorage(string key)
        {
            _key = key;
        }

        public SettingsData Load()
        {
            var data = new SettingsData();
            var json = PlayerPrefs.GetString(_key, string.Empty);
            if (json.Length == 0)
            {
                return data;
            }

            try
            {
                JsonUtility.FromJsonOverwrite(json, data);
            }
            catch (ArgumentException exception)
            {
                // A broken save must not stop the game from starting.
                Debug.LogError($"The settings save is broken and is ignored: {exception.Message}");
                return new SettingsData();
            }

            return data;
        }

        public void Save(SettingsData data)
        {
            PlayerPrefs.SetString(_key, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }
    }
}
