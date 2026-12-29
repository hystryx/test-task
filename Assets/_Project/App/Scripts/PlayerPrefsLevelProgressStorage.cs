using UnityEngine;

namespace TreasureHunt.App
{
    internal sealed class PlayerPrefsLevelProgressStorage : ILevelProgressStorage
    {
        private const string Key = "TreasureHunt.LevelProgress";

        public int Load() => PlayerPrefs.GetInt(Key, 0);

        public void Save(int index)
        {
            PlayerPrefs.SetInt(Key, index);
            PlayerPrefs.Save();
        }
    }
}
