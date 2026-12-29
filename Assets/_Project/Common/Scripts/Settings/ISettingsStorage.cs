namespace TreasureHunt.Common
{
    public interface ISettingsStorage
    {
        SettingsData Load();
        void Save(SettingsData data);
    }

    /// <summary>All toggles are on by default.</summary>
    [System.Serializable]
    public sealed class SettingsData
    {
        public bool Sound = true;
        public bool Music = true;
        public bool Haptics = true;
    }
}
