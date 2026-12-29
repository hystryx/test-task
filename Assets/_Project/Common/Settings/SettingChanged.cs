namespace TreasureHunt.Common
{
    public readonly struct SettingChanged
    {
        public SettingChanged(SettingId id, bool enabled)
        {
            Id = id;
            Enabled = enabled;
        }

        public SettingId Id { get; }
        public bool Enabled { get; }
    }
}
