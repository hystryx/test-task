using MessagePipe;
using VContainer;

namespace TreasureHunt.Level
{
    public static class LevelScreenRegistration
    {
        /// <summary>App scope, so that subscribers outside the level scope can listen.</summary>
        public static void RegisterLevelMessages(this IContainerBuilder builder, MessagePipeOptions options)
        {
            builder.RegisterMessageBroker<VisualCommandStarted>(options);
            builder.RegisterMessageBroker<VisualCommandFinished>(options);
        }

        /// <summary>Level scope. Controllers need no registration.</summary>
        public static void RegisterLevelScreen(this IContainerBuilder builder)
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
