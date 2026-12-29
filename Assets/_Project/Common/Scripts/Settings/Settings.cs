using MessagePipe;

namespace TreasureHunt.Common
{
    /// <summary>Saves and publishes every change at once.</summary>
    internal sealed class Settings : ISettings
    {
        private readonly ISettingsStorage _storage;
        private readonly IPublisher<SettingChanged> _changed;
        private readonly SettingsData _data;

        public Settings(ISettingsStorage storage, IPublisher<SettingChanged> changed)
        {
            _storage = storage;
            _changed = changed;
            _data = storage.Load();
        }

        public bool IsEnabled(SettingId id) => id switch
        {
            SettingId.Sound => _data.Sound,
            SettingId.Music => _data.Music,
            _ => _data.Haptics
        };

        public void SetEnabled(SettingId id, bool enabled)
        {
            if (IsEnabled(id) == enabled)
            {
                return;
            }

            switch (id)
            {
                case SettingId.Sound:
                    _data.Sound = enabled;
                    break;
                case SettingId.Music:
                    _data.Music = enabled;
                    break;
                default:
                    _data.Haptics = enabled;
                    break;
            }

            _storage.Save(_data);
            _changed.Publish(new SettingChanged(id, enabled));
        }
    }
}
