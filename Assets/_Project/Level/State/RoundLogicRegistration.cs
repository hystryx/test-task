using System.Linq;
using VContainer;

namespace TreasureHunt.Level
{
    public static class RoundLogicRegistration
    {
        /// <summary>Level scope. Needs a registered LevelData and IWallet.</summary>
        public static void RegisterRoundLogic(this IContainerBuilder builder)
        {
            builder.Register(resolver =>
            {
                var level = resolver.Resolve<LevelData>();
                var chests = Enumerable.Repeat(ChestState.Closed, level.Chests).ToArray();
                // Placeholder: the first chest always wins.
                return new RoundModel(new RoundState(chests, level.Attempts, 0, RoundPhase.Playing));
            }, Lifetime.Scoped);
            builder.Register<RoundRequestHandler>(Lifetime.Scoped);
        }
    }
}
