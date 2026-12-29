using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;

namespace TreasureHunt.Level
{
    public readonly struct VisualCommandArgs<TCommand> where TCommand : IRoundCommand
    {
        public VisualCommandArgs(TCommand command, VisualStates states)
        {
            Command = command;
            States = states;
        }

        public TCommand Command { get; }
        public VisualStates States { get; }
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

        protected abstract UniTask PlayAsync(CancellationToken cancellationToken);

        protected sealed override async UniTask OnFlowAsync(CancellationToken cancellationToken)
        {
            if (!IsActual())
            {
                Complete(VisualOutcome.Skipped);
                return;
            }

            await PlayAsync(cancellationToken);
            Complete(VisualOutcome.Completed);
        }
    }
}
