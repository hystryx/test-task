namespace TreasureHunt.Level
{
    public sealed class SpendAttemptCommand : IRoundCommand
    {
        public RoundState Apply(RoundState state) =>
            new(state.Chests, state.AttemptsLeft - 1, state.WinningChest, state.Phase);
    }
}
