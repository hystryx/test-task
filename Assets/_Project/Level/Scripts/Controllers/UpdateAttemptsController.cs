using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;

namespace TreasureHunt.Level
{
    internal sealed class UpdateAttemptsController : VisualCommandController<SpendAttemptCommand>
    {
        private readonly RoundScreen _screen;

        public UpdateAttemptsController(IControllerFactory controllerFactory, RoundScreen screen)
            : base(controllerFactory)
        {
            _screen = screen;
        }

        internal static string Format(int attemptsLeft) => $"Attempts: {attemptsLeft}";

        /// <summary>Otherwise a newer command shows it.</summary>
        protected override bool IsActual() => States.Current.AttemptsLeft == States.After.AttemptsLeft;

        protected override UniTask PlayAsync(CancellationToken cancellationToken)
        {
            _screen.View.Hud.AttemptsText.text = Format(States.After.AttemptsLeft);
            return UniTask.CompletedTask;
        }
    }
}
