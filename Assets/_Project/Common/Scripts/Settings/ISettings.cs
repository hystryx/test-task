namespace TreasureHunt.Common
{
    public enum SettingId
    {
        Sound,
        Music,
        Haptics
    }

    public interface ISettings
    {
        bool IsEnabled(SettingId id);
        void SetEnabled(SettingId id, bool enabled);
    }
}
