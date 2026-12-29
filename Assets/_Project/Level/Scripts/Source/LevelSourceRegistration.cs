using VContainer;

namespace TreasureHunt.Level
{
    public static class LevelSourceRegistration
    {
        public static void RegisterLevelSource(this IContainerBuilder builder)
        {
            builder.Register<LevelDataParser>(Lifetime.Singleton);
            builder.Register<ILevelSource, JsonLevelSource>(Lifetime.Singleton);
        }
    }
}
