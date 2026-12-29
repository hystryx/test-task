using System;
using System.Linq;

namespace TreasureHunt.Level
{
    /// <summary>The state a round starts with: all chests closed, a random one wins.</summary>
    internal static class RoundStateFactory
    {
        public static RoundState Create(LevelData level, Random random) =>
            new(Enumerable.Repeat(ChestState.Closed, level.Chests).ToArray(), level.Attempts,
                random.Next(level.Chests), RoundPhase.Playing);
    }
}
