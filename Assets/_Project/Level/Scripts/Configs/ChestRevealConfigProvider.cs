using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Level
{
    internal sealed class ChestRevealConfigProvider : ScriptableConfigProvider<ChestRevealAsset, ChestRevealConfig>
    {
        public ChestRevealConfigProvider(IResourceService resources) : base(resources)
        {
        }

        protected override ChestRevealConfig Map(ChestRevealAsset asset) => new(asset.Seconds);
    }
}
