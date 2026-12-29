namespace TreasureHunt.Level
{
    /// <summary>A skipped command publishes only this message.</summary>
    public struct VisualCommandFinishedMessage
    {
        public IRoundCommand Command;
        public VisualStates States;
        public VisualOutcome Outcome;
    }
}
