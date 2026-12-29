using MessagePipe;

namespace TreasureHunt.Level
{
    /// <summary>Placeholder: shows nothing, only publishes the messages of every command.</summary>
    public sealed class VisualCommandRunner
    {
        private readonly RoundModel _model;
        private readonly IPublisher<VisualCommandStarted> _started;
        private readonly IPublisher<VisualCommandFinished> _finished;

        public VisualCommandRunner(RoundModel model, IPublisher<VisualCommandStarted> started,
            IPublisher<VisualCommandFinished> finished)
        {
            _model = model;
            _started = started;
            _finished = finished;
        }

        public void Play(RoundChain chain)
        {
            foreach (var applied in chain.Commands)
            {
                var states = new VisualStates(chain.Initial, applied.Before, applied.After, _model);
                _started.Publish(new VisualCommandStarted(applied.Command, states));
                _finished.Publish(new VisualCommandFinished(applied.Command, states, VisualOutcome.Completed));
            }
        }
    }
}
