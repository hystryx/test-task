using TreasureHunt.Config;
using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Level
{
    public sealed class LevelConfigsInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<IConfigProvider<ChestOpeningConfig>, ChestOpeningConfigProvider>(Lifetime.Singleton);
            builder.Register<IConfigProvider<LevelOrderConfig>, LevelOrderConfigProvider>(Lifetime.Singleton);
            builder.Register<IConfigProvider<LevelRewardConfig>, LevelRewardConfigProvider>(Lifetime.Singleton);
            builder.Register<IConfigProvider<RewardFlightConfig>, RewardFlightConfigProvider>(Lifetime.Singleton);
            builder.Register<IConfigProvider<ChestRevealConfig>, ChestRevealConfigProvider>(Lifetime.Singleton);
            builder.Register<IConfigProvider<ChestLayoutConfig>, ChestLayoutConfigProvider>(Lifetime.Singleton);
        }
    }
}
