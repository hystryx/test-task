using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Level
{
    public sealed class LevelSourceInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<LevelDataParser>(Lifetime.Singleton);
            builder.Register<ILevelSource, JsonLevelSource>(Lifetime.Singleton);
        }
    }
}
