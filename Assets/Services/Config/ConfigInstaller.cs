using System.Runtime.CompilerServices;
using VContainer;
using VContainer.Unity;

[assembly: InternalsVisibleTo("TreasureHunt.Services.Tests")]
[assembly: InternalsVisibleTo("TreasureHunt.Services.Tests.PlayMode")]

namespace TreasureHunt.Config
{
    public sealed class ConfigInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<ConfigPaths>(Lifetime.Singleton);
            builder.Register<IConfigProvider, ScriptableConfigProvider>(Lifetime.Singleton);
            builder.Register<IConfigService, ConfigService>(Lifetime.Singleton);
        }
    }
}
