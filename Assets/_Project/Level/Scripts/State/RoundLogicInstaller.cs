using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Level
{
    /// <summary>Level scope. LevelSceneController starts the round of the model.</summary>
    public sealed class RoundLogicInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<RoundModel>(Lifetime.Scoped);
        }
    }
}
