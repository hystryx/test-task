using System.Collections.Generic;

namespace TreasureHunt.Level
{
    public enum ChestState
    {
        Closed,
        Opened,
        Winning
    }

    public enum RoundPhase
    {
        Playing,
        Won,
        Lost
    }

    /// <summary>Immutable snapshot of a round.</summary>
    public sealed class RoundState
    {
        public RoundState(IReadOnlyList<ChestState> chests, int attemptsLeft, int winningChest, RoundPhase phase)
        {
            Chests = chests;
            AttemptsLeft = attemptsLeft;
            WinningChest = winningChest;
            Phase = phase;
        }

        public IReadOnlyList<ChestState> Chests { get; }
        public int AttemptsLeft { get; }
        public int WinningChest { get; }
        public RoundPhase Phase { get; }
    }
}
