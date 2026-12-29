using System;
using VContainer;

namespace TreasureHunt.Level
{
    public static class RoundLogicRegistration
    {
        /// <summary>Level scope. Needs a registered LevelData, LevelRewardConfig and IWallet.</summary>
        public static void RegisterRoundLogic(this IContainerBuilder builder)
        {
            builder.RegisterInstance(new Random());
            builder.Register(
                resolver => new RoundModel(RoundStateFactory.Create(resolver.Resolve<LevelData>(),
                    resolver.Resolve<Random>())), Lifetime.Scoped);
            builder.Register<RoundRequestHandler>(Lifetime.Scoped);
        }
    }
}
