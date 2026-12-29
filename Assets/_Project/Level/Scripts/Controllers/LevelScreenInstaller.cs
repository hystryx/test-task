using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Level
{
    /// <summary>Level scope. Controllers need no registration.</summary>
    public sealed class LevelScreenInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<RoundScreen>(Lifetime.Scoped);
            builder.Register<VisualCommandRunner>(Lifetime.Scoped);
            builder.RegisterInstance(CreateVisualCommandMap());
        }

        private static VisualCommandMap CreateVisualCommandMap()
        {
            var map = new VisualCommandMap();
            map.Bind<OpenChestCommand, RevealChestController>();
            map.Bind<SpendAttemptCommand, UpdateAttemptsController>();
            map.Bind<GrantRewardCommand, FlyRewardController>();
            map.Bind<FinishRoundCommand, ShowRoundResultController>();
            return map;
        }
    }
}
