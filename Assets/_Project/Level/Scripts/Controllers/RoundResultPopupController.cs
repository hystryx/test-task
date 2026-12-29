using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Level
{
    /// <summary>The win or loss popup of the phase in args. Completes when its button is pressed.</summary>
    internal sealed class RoundResultPopupController : ControllerWithResultBase<RoundPhase, LevelResult>
    {
        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private readonly RoundScreen _screen;
        private readonly IPublisher<ButtonClickedMessage> _clicks;

        public RoundResultPopupController(IControllerFactory controllerFactory, IResourceService resources,
            SceneRootView scene, RoundScreen screen, IPublisher<ButtonClickedMessage> clicks) : base(controllerFactory)
        {
            _resources = resources;
            _scene = scene;
            _screen = screen;
            _clicks = clicks;
        }

        protected override async UniTask OnFlowAsync(CancellationToken ct)
        {
            var pressed = new UniTaskCompletionSource();
            LevelResult result;
            if (Args == RoundPhase.Won)
            {
                var popup = await _resources.InstantiateAsync<WinPopupView>(LevelResources.WinPopup, _scene.PopupRoot, ct)
                    .AddDisposables(this);
                popup.Value.ButtonText.text = _screen.HomeAfterWin ? "Home" : "Continue";
                popup.Value.RewardText.text = $"+{_screen.Won.Amount} {_screen.Won.Currency.Name}";
                var picture = _screen.Counter(_screen.Won.Currency)?.Icon.sprite;
                foreach (var piece in popup.Value.Loot)
                {
                    piece.sprite = picture;
                    piece.enabled = picture != null;
                }
                popup.Value.Button.Subscribe(() => pressed.TrySetResult(), _clicks).AddDisposables(this);
                result = LevelResult.Won;
            }
            else
            {
                var popup = await _resources.InstantiateAsync<LossPopupView>(LevelResources.LossPopup, _scene.PopupRoot, ct)
                    .AddDisposables(this);
                popup.Value.RetryButton.Subscribe(() => pressed.TrySetResult(), _clicks).AddDisposables(this);
                result = LevelResult.Lost;
            }

            await pressed.Task.AttachExternalCancellation(ct);
            Complete(result);
        }
    }
}
