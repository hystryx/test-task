using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.ResourceLoading;
using ZLinq;

namespace TreasureHunt.Level
{
    /// <summary>Shows the win or loss popup. Its button completes the round screen.</summary>
    internal sealed class FinishRoundVisualController : VisualCommandController<FinishRoundCommand>
    {
        private const string WinPopup = "Assets/_Project/Level/Content/Prefabs/WinPopup.prefab";
        private const string LossPopup = "Assets/_Project/Level/Content/Prefabs/LossPopup.prefab";

        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private readonly RoundScreen _screen;

        public FinishRoundVisualController(IControllerFactory controllerFactory, IResourceService resources,
            SceneRootView scene, RoundScreen screen) : base(controllerFactory)
        {
            _resources = resources;
            _scene = scene;
            _screen = screen;
        }

        protected override bool IsActual() => States.Current.Phase == States.After.Phase;

        protected override async UniTask PlayAsync(CancellationToken ct)
        {
            if (Command.Result == RoundPhase.Won)
            {
                var popup = await _resources.InstantiateAsync<WinPopupView>(WinPopup, _scene.PopupRoot,
                    ct).AddDisposables(_screen.Owner);
                popup.Value.ButtonText.text = _screen.HomeAfterWin ? "Home" : "Continue";
                popup.Value.RewardText.text = Describe();
                popup.Value.Button.Listen(() => _screen.Finish(LevelResult.Won)).AddDisposables(_screen.Owner);
                _screen.FitSafeArea(popup.Value.SafeArea);
            }
            else
            {
                var popup = await _resources.InstantiateAsync<LossPopupView>(LossPopup, _scene.PopupRoot,
                    ct).AddDisposables(_screen.Owner);
                popup.Value.RetryButton.Listen(() => _screen.Finish(LevelResult.Lost)).AddDisposables(_screen.Owner);
                _screen.FitSafeArea(popup.Value.SafeArea);
            }
        }

        /// <summary>One line per currency of what the last chest gave.</summary>
        private string Describe() => string.Join("\n", _screen.LastRewards
            .AsValueEnumerable()
            .GroupBy(reward => reward.Currency)
            .Select(group => $"+{group.AsValueEnumerable().Sum(reward => reward.Amount)} {group.Key.Name}")
            .ToArray());
    }
}
