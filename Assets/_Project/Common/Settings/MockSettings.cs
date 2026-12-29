using System.Collections.Generic;
using MessagePipe;

namespace TreasureHunt.Common
{
    /// <summary>In memory only: nothing is saved.</summary>
    internal sealed class MockSettings : ISettings
    {
        private readonly HashSet<SettingId> _disabled = new();
        private readonly IPublisher<SettingChanged> _changed;

        public MockSettings(IPublisher<SettingChanged> changed)
        {
            _changed = changed;
        }

        public bool IsEnabled(SettingId id) => !_disabled.Contains(id);

        public void SetEnabled(SettingId id, bool enabled)
        {
            if (enabled) _disabled.Remove(id);
            else _disabled.Add(id);
            _changed.Publish(new SettingChanged(id, enabled));
        }
    }
}
