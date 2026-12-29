namespace TreasureHunt.Level
{
    public sealed class FinishRoundCommand : ICommand
    {
        public FinishRoundCommand(RoundPhase result)
        {
            Result = result;
        }

        public RoundPhase Result { get; }

        public RoundState Apply(RoundState state) =>
            new(state.Chests, state.AttemptsLeft, state.WinningChest, Result);
    }
}
