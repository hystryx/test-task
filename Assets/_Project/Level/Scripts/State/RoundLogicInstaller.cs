using System;
using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Level
{
    /// <summary>Level scope. Needs a registered LevelData, LevelRewardConfig and IWallet.</summary>
    public sealed class RoundLogicInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.RegisterInstance(new Random());
            builder.Register(
                resolver => new RoundModel(RoundStateFactory.Create(resolver.Resolve<LevelData>(),
                    resolver.Resolve<Random>())), Lifetime.Scoped);
            builder.Register<RoundRequestHandler>(Lifetime.Scoped);
        }
    }
}
