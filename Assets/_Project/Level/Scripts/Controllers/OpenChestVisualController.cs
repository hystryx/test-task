using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;

namespace TreasureHunt.Level
{
    internal sealed class OpenChestVisualController : VisualCommandController<OpenChestCommand>
    {
        internal const string WinEffect = "Level/WinEffect";
        internal const string DustEffect = "Level/DustEffect";
        internal const string SpidersEffect = "Level/SpidersEffect";

        private readonly EffectService _effects;
        private readonly SceneRootView _scene;
        private readonly RoundScreen _screen;
        private readonly ChestRevealConfig _config;

        public OpenChestVisualController(IControllerFactory controllerFactory, EffectService effects,
            SceneRootView scene, RoundScreen screen,
            ChestRevealConfig config) : base(controllerFactory)
        {
            _effects = effects;
            _scene = scene;
            _screen = screen;
            _config = config;
        }

        protected override bool IsActual() =>
            States.Current.Chests[Command.ChestIndex] == States.After.Chests[Command.ChestIndex];

        protected override async UniTask PlayAsync(CancellationToken ct)
        {
            var chest = _screen.View.Chests[Command.ChestIndex];
            var winning = States.After.Chests[Command.ChestIndex] == ChestState.Winning;
            chest.Animator.Play(winning ? ChestView.Winning : ChestView.Opened);
            if (Command.Content.HasValue)
            {
                _screen.Won = Command.Content.Value;
                var picture = _screen.Counter(_screen.Won.Currency)?.Icon.sprite;
                foreach (var piece in chest.Contents)
                {
                    piece.sprite = picture;
                    piece.enabled = picture != null;
                }
            }

            // Something comes out of an empty chest too: spiders or dust.
            var effect = winning ? WinEffect : UnityEngine.Random.value < 0.5f ? SpidersEffect : DustEffect;
            await _effects.PlayAsync(effect, _scene.WorldRoot, chest.transform, ct)
                .AddDisposables(this);

            await UniTask.Delay(TimeSpan.FromSeconds(_config.Seconds), cancellationToken: ct);
        }
    }
}
