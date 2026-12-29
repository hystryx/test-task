using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Level
{
    internal sealed class LevelOrderConfigProvider : ScriptableConfigProvider<LevelOrderAsset, LevelOrderConfig>
    {
        public LevelOrderConfigProvider(IResourceService resources) : base(resources)
        {
        }

        protected override LevelOrderConfig Map(LevelOrderAsset asset) => new(asset.HomeFromLevel);
    }
}
