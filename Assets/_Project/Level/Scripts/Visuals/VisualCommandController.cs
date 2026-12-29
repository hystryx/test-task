using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;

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

    public enum VisualOutcome
    {
        Completed,
        Skipped,
        Cancelled
    }

    public readonly struct VisualCommandArgs<TCommand> where TCommand : ICommand
    {
        public VisualCommandArgs(TCommand command, VisualStates states, Action started = null)
        {
            Command = command;
            States = states;
            Started = started;
        }

        public TCommand Command { get; }
        public VisualStates States { get; }
        /// <summary>Called when the command has something to show and starts to play.</summary>
        public Action Started { get; }
    }

    /// <summary>
    /// Shows one logic command. Each controller checks at the start of its flow whether it still has something
    /// to show: if not, it completes as Skipped, otherwise it calls NotifyStarted and plays.
    /// </summary>
    public abstract class VisualCommandController<TCommand>
        : ControllerWithResultBase<VisualCommandArgs<TCommand>, VisualOutcome>
        where TCommand : ICommand
    {
        protected VisualCommandController(IControllerFactory controllerFactory) : base(controllerFactory)
        {
        }

        protected TCommand Command => Args.Command;
        protected VisualStates States => Args.States;

        protected void NotifyStarted() => Args.Started?.Invoke();

        protected abstract override UniTask OnFlowAsync(CancellationToken ct);
    }
}
