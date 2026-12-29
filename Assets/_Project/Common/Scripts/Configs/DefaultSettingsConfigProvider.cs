using System.Collections.Generic;
using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Common
{
    internal sealed class DefaultSettingsConfigProvider : ScriptableConfigProvider<DefaultSettingsAsset, DefaultSettingsConfig>
    {
        public DefaultSettingsConfigProvider(IResourceService resources) : base(resources)
        {
        }

        protected override DefaultSettingsConfig Map(DefaultSettingsAsset asset) => new(new Dictionary<SettingId, bool>
        {
            [SettingId.Sound] = asset.Sound,
            [SettingId.Music] = asset.Music,
            [SettingId.Haptics] = asset.Haptics
        });
    }
}
