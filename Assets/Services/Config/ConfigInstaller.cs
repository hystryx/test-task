using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Config
{
    public sealed class ConfigInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<IConfigService, ConfigService>(Lifetime.Singleton);
        }
    }
}
