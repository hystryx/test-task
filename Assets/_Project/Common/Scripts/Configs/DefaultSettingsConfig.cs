using System.Collections.Generic;

namespace TreasureHunt.Common
{
    /// <summary>Toggle values for what is missing in the save.</summary>
    public sealed class DefaultSettingsConfig
    {
        public const string ConfigKey = "Assets/_Project/Common/Content/Configs/DefaultSettings.asset";

        public DefaultSettingsConfig(IReadOnlyDictionary<SettingId, bool> values)
        {
            Values = values;
        }

        public IReadOnlyDictionary<SettingId, bool> Values { get; }
    }
}
