using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;

namespace TreasureHunt.Level
{
    /// <summary>Plays the queue of VisualCommandRunner: only a controller can run the visual controllers.</summary>
    internal sealed class VisualPlaybackController : ControllerBase
    {
        private readonly VisualCommandRunner _runner;

        public VisualPlaybackController(IControllerFactory controllerFactory, VisualCommandRunner runner)
            : base(controllerFactory)
        {
            _runner = runner;
        }

        protected override void OnStart() => _runner.RunAsync(this, CancellationToken).Forget();

        internal UniTask<VisualOutcome> RunAsync<TController, TCommand>(VisualCommandArgs<TCommand> args,
            CancellationToken cancellationToken)
            where TController : VisualCommandController<TCommand>
            where TCommand : IRoundCommand =>
            ExecuteAndWaitResultAsync<TController, VisualCommandArgs<TCommand>, VisualOutcome>(args,
                cancellationToken);
    }
}
