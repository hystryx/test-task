using TreasureHunt.Config;
using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Level
{
    public sealed class LevelConfigsInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.BindConfig<ChestOpeningConfig>("Assets/_Project/Level/Content/Configs/ChestOpening.asset");
            builder.BindConfig<LevelOrderConfig>("Assets/_Project/Level/Content/Configs/LevelOrder.asset");
            builder.BindConfig<LevelRewardConfig>("Assets/_Project/Level/Content/Configs/LevelReward.asset");
            builder.BindConfig<RewardFlightConfig>("Assets/_Project/Level/Content/Configs/RewardFlight.asset");
            builder.BindConfig<ChestRevealConfig>("Assets/_Project/Level/Content/Configs/ChestReveal.asset");
            builder.BindConfig<ChestLayoutConfig>("Assets/_Project/Level/Content/Configs/ChestLayout.asset");
        }
    }
}
