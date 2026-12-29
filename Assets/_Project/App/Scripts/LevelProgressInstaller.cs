using VContainer;
using VContainer.Unity;

namespace TreasureHunt.App
{
    internal sealed class LevelProgressInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<ILevelProgressStorage, PlayerPrefsLevelProgressStorage>(Lifetime.Singleton);
            builder.Register<LevelProgress>(Lifetime.Singleton);
        }
    }
}
