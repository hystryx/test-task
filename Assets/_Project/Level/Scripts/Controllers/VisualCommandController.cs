using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;

namespace TreasureHunt.Level
{
    public enum VisualOutcome
    {
        Completed,
        Skipped,
        Cancelled
    }

    public readonly struct VisualCommandArgs<TCommand> where TCommand : IRoundCommand
    {
        public VisualCommandArgs(TCommand command, VisualStates states, Action started = null)
        {
            Command = command;
            States = states;
            Started = started;
        }

        public TCommand Command { get; }
        public VisualStates States { get; }
        /// <summary>Called when the command turns out to be actual and starts to play.</summary>
        public Action Started { get; }
    }

    /// <summary>Shows one logic command. IsActual is checked when it starts, not when it is queued.</summary>
    public abstract class VisualCommandController<TCommand>
        : ControllerWithResultBase<VisualCommandArgs<TCommand>, VisualOutcome>
        where TCommand : IRoundCommand
    {
        protected VisualCommandController(IControllerFactory controllerFactory) : base(controllerFactory)
        {
        }

        protected TCommand Command => Args.Command;
        protected VisualStates States => Args.States;

        protected virtual bool IsActual() => true;

        protected abstract UniTask PlayAsync(CancellationToken ct);

        protected sealed override async UniTask OnFlowAsync(CancellationToken ct)
        {
            if (!IsActual())
            {
                Complete(VisualOutcome.Skipped);
                return;
            }

            Args.Started?.Invoke();
            await PlayAsync(ct);
            Complete(VisualOutcome.Completed);
        }
    }
}
