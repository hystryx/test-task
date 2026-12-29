using VContainer;

namespace TreasureHunt.Config
{
    public static class ConfigRegistration
    {
        public static void RegisterConfig(this IContainerBuilder builder)
        {
            builder.Register<IConfigService, MockConfigService>(Lifetime.Singleton);
        }
    }
}
