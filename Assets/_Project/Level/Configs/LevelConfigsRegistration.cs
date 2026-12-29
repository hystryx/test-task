using TreasureHunt.Config;
using VContainer;

namespace TreasureHunt.Level
{
    public static class LevelConfigsRegistration
    {
        public static void RegisterLevelConfigs(this IContainerBuilder builder)
        {
            builder.Register<IConfigProvider<ChestOpeningConfig>, ChestOpeningConfigProvider>(Lifetime.Singleton);
            builder.Register<IConfigProvider<LevelOrderConfig>, LevelOrderConfigProvider>(Lifetime.Singleton);
            builder.Register<IConfigProvider<LevelRewardConfig>, LevelRewardConfigProvider>(Lifetime.Singleton);
        }
    }
}
