using TreasureHunt.Config;
using VContainer;

namespace TreasureHunt.Level
{
    public static class LevelConfigsRegistration
    {
        public static void RegisterLevelConfigs(this IContainerBuilder builder)
        {
            builder.Register<MockLevelConfigProvider>(Lifetime.Singleton)
                .As<IConfigProvider<ChestOpeningConfig>, IConfigProvider<LevelOrderConfig>,
                    IConfigProvider<LevelRewardConfig>>();
        }
    }
}
