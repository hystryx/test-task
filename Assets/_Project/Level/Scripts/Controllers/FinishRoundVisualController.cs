using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;

namespace TreasureHunt.Level
{
    /// <summary>Tells the round screen that everything before the end of the round has been shown.</summary>
    internal sealed class FinishRoundVisualController : VisualCommandController<FinishRoundCommand>
    {
        private readonly RoundScreen _screen;

        public FinishRoundVisualController(IControllerFactory controllerFactory, RoundScreen screen)
            : base(controllerFactory)
        {
            _screen = screen;
        }

        protected override UniTask OnFlowAsync(CancellationToken ct)
        {
            if (States.Current.Phase != States.After.Phase)
            {
                Complete(VisualOutcome.Skipped);
                return UniTask.CompletedTask;
            }

            NotifyStarted();
            _screen.Finished.TrySetResult(Command.Result);
            Complete(VisualOutcome.Completed);
            return UniTask.CompletedTask;
        }
    }
}
