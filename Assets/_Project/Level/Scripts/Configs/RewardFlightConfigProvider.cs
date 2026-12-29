using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Level
{
    internal sealed class RewardFlightConfigProvider : ScriptableConfigProvider<RewardFlightAsset, RewardFlightConfig>
    {
        public RewardFlightConfigProvider(IResourceService resources) : base(resources)
        {
        }

        protected override RewardFlightConfig Map(RewardFlightAsset asset) => new(asset.Seconds, asset.Arc, asset.IconSize);
    }
}
