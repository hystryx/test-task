using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Level
{
    public sealed class LevelSourceInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<ILevelSource, JsonLevelSource>(Lifetime.Singleton);
            builder.Register<LevelDatabase>(Lifetime.Singleton);
        }
    }
}
