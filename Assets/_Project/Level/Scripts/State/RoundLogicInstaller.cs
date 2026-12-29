using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Level
{
    /// <summary>Level scope. Needs registered LevelData and LevelSceneArgs.</summary>
    public sealed class RoundLogicInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register(
                resolver => new RoundModel(resolver.Resolve<LevelData>(), resolver.Resolve<LevelSceneArgs>().Seed),
                Lifetime.Scoped);
        }
    }
}
