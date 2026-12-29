using System.Collections.Generic;
using MessagePipe;

namespace TreasureHunt.Common
{
    /// <summary>Saves and publishes every change at once.</summary>
    internal sealed class Settings : ISettings
    {
        private readonly ISettingsStorage _storage;
        private readonly DefaultSettingsConfig _defaults;
        private readonly IPublisher<SettingChangedMessage> _changed;
        private readonly Dictionary<SettingId, bool> _saved;

        public Settings(ISettingsStorage storage, DefaultSettingsConfig defaults,
            IPublisher<SettingChangedMessage> changed)
        {
            _storage = storage;
            _defaults = defaults;
            _changed = changed;
            _saved = new Dictionary<SettingId, bool>(storage.Load());
        }

        public bool IsEnabled(SettingId id) => _saved.TryGetValue(id, out var enabled) ? enabled : _defaults.IsEnabled(id);

        public void SetEnabled(SettingId id, bool enabled)
        {
            if (IsEnabled(id) == enabled)
            {
                return;
            }

            _saved[id] = enabled;
            _storage.Save(_saved);
            _changed.Publish(new SettingChangedMessage { Id = id, Enabled = enabled });
        }
    }
}
