using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Common
{
    internal sealed class SettingsPopupConfigProvider : ScriptableConfigProvider<SettingsPopupAsset, SettingsPopupConfig>
    {
        public SettingsPopupConfigProvider(IResourceService resources) : base(resources)
        {
        }

        protected override SettingsPopupConfig Map(SettingsPopupAsset asset) => new(asset.AnimationSeconds, asset.HiddenScale);
    }
}
