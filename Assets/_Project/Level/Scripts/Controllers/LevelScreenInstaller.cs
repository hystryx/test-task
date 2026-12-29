using System.Runtime.CompilerServices;
using VContainer;
using VContainer.Unity;

[assembly: InternalsVisibleTo("TreasureHunt.Level.Tests")]
[assembly: InternalsVisibleTo("TreasureHunt.Level.Tests.PlayMode")]

namespace TreasureHunt.Level
{
    /// <summary>Level scope. Controllers need no registration.</summary>
    public sealed class LevelScreenInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<RoundScreen>(Lifetime.Scoped);
            builder.Register<EffectService>(Lifetime.Scoped);
            builder.Register<VisualCommandRunner>(Lifetime.Scoped);
            builder.Register<VisualCommandMap>(Lifetime.Scoped);
            builder.BindVisual<OpenChestCommand, OpenChestVisualController>();
            builder.BindVisual<SpendAttemptCommand, SpendAttemptVisualController>();
            builder.BindVisual<GrantRewardCommand, GrantRewardVisualController>();
            builder.BindVisual<FinishRoundCommand, FinishRoundVisualController>();
        }
    }
}
