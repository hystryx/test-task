using System.Linq;
using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Level
{
    internal sealed class LevelRewardConfigProvider : ScriptableConfigProvider<LevelRewardAsset, LevelRewardConfig>
    {
        public LevelRewardConfigProvider(IResourceService resources) : base(resources)
        {
        }

        protected override LevelRewardConfig Map(LevelRewardAsset asset) => new(asset.Rewards
            .Select(entry => new RewardDefinition(entry.CurrencyId, entry.MinAmount, entry.MaxAmount))
            .ToArray());
    }
}
