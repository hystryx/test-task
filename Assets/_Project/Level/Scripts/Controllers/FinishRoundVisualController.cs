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

        protected override bool IsActual() => States.Current.Phase == States.After.Phase;

        protected override UniTask PlayAsync(CancellationToken ct)
        {
            _screen.Finished.TrySetResult(Command.Result);
            return UniTask.CompletedTask;
        }
    }
}
