using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Level
{
    /// <summary>Shows the win or loss popup. Its button completes the round screen.</summary>
    internal sealed class ShowRoundResultController : VisualCommandController<FinishRoundCommand>
    {
        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private readonly RoundScreen _screen;

        public ShowRoundResultController(IControllerFactory controllerFactory, IResourceService resources,
            SceneRootView scene, RoundScreen screen) : base(controllerFactory)
        {
            _resources = resources;
            _scene = scene;
            _screen = screen;
        }

        protected override bool IsActual() => States.Current.Phase == States.After.Phase;

        protected override async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            if (Command.Result == RoundPhase.Won)
            {
                var popup = await _resources.InstantiateAsync<WinPopupView>(LevelAssets.WinPopup, _scene.PopupRoot,
                    cancellationToken);
                _screen.Keep(popup);
                popup.Value.ButtonText.text = _screen.HomeAfterWin ? "Home" : "Continue";
                popup.Value.RewardText.text = Describe();
                popup.Value.Clicked += () => _screen.Finish(LevelResult.Won);
                _screen.FitSafeArea(popup.Value.SafeArea);
            }
            else
            {
                var popup = await _resources.InstantiateAsync<LossPopupView>(LevelAssets.LossPopup, _scene.PopupRoot,
                    cancellationToken);
                _screen.Keep(popup);
                popup.Value.RetryClicked += () => _screen.Finish(LevelResult.Lost);
                _screen.FitSafeArea(popup.Value.SafeArea);
            }
        }

        /// <summary>One line per currency of what the last chest gave.</summary>
        private string Describe() => string.Join("\n", _screen.LastRewards
            .GroupBy(reward => reward.CurrencyId)
            .Select(group => $"+{group.Sum(reward => reward.Amount)} " +
                             char.ToUpperInvariant(group.Key[0]) + group.Key.Substring(1)));
    }
}
