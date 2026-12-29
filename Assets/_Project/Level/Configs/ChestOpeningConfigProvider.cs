using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Level
{
    internal sealed class ChestOpeningConfigProvider : ScriptableConfigProvider<ChestOpeningAsset, ChestOpeningConfig>
    {
        public ChestOpeningConfigProvider(IResourceService resources) : base(resources)
        {
        }

        protected override ChestOpeningConfig Map(ChestOpeningAsset asset) => new(asset.OpeningSeconds);
    }
}
