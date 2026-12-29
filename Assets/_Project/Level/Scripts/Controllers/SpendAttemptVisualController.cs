using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;

namespace TreasureHunt.Level
{
    internal sealed class SpendAttemptVisualController : VisualCommandController<SpendAttemptCommand>
    {
        private readonly RoundScreen _screen;

        public SpendAttemptVisualController(IControllerFactory controllerFactory, RoundScreen screen)
            : base(controllerFactory)
        {
            _screen = screen;
        }

        internal static string Format(int attemptsLeft) => $"Attempts: {attemptsLeft}";

        protected override UniTask OnFlowAsync(CancellationToken ct)
        {
            // A newer command shows it.
            if (States.Current.AttemptsLeft != States.After.AttemptsLeft)
            {
                Complete(VisualOutcome.Skipped);
                return UniTask.CompletedTask;
            }

            NotifyStarted();
            _screen.View.Hud.AttemptsText.text = Format(States.After.AttemptsLeft);
            Complete(VisualOutcome.Completed);
            return UniTask.CompletedTask;
        }
    }
}
