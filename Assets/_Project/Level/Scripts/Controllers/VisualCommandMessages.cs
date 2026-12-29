namespace TreasureHunt.Level
{
    public enum VisualOutcome
    {
        Completed,
        Skipped,
        Cancelled
    }

    public readonly struct VisualCommandStarted
    {
        public VisualCommandStarted(IRoundCommand command, VisualStates states)
        {
            Command = command;
            States = states;
        }

        public IRoundCommand Command { get; }
        public VisualStates States { get; }
    }

    /// <summary>A skipped command publishes only this message.</summary>
    public readonly struct VisualCommandFinished
    {
        public VisualCommandFinished(IRoundCommand command, VisualStates states, VisualOutcome outcome)
        {
            Command = command;
            States = states;
            Outcome = outcome;
        }

        public IRoundCommand Command { get; }
        public VisualStates States { get; }
        public VisualOutcome Outcome { get; }
    }
}
