namespace TreasureHunt.Level
{
    public sealed class VisualStates
    {
        private readonly RoundModel _model;

        public VisualStates(RoundState initial, RoundState before, RoundState after, RoundModel model)
        {
            Initial = initial;
            Before = before;
            After = after;
            _model = model;
        }

        /// <summary>Before the whole chain was applied.</summary>
        public RoundState Initial { get; }
        /// <summary>When its own logic command was applied.</summary>
        public RoundState Before { get; }
        /// <summary>Right after its own logic command.</summary>
        public RoundState After { get; }
        /// <summary>Now, read from the model on every access.</summary>
        public RoundState Current => _model.Current;
    }
}
