using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;

namespace TreasureHunt.Level
{
    internal sealed class OpenChestVisualController : VisualCommandController<OpenChestCommand>
    {
        private const string WinEffect = "Assets/_Project/Level/Content/Prefabs/Effects/Win.prefab";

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
            _screen.LastRewards.Clear();
            var chest = _screen.View.Chests[Command.ChestIndex];
            var winning = States.After.Chests[Command.ChestIndex] == ChestState.Winning;
            chest.Animator.Play(winning ? ChestView.Winning : ChestView.Opened);
            if (winning)
            {
                await _effects.PlayAsync(WinEffect, _scene.WorldRoot, chest.transform, ct).AddDisposables(this);
            }

            await UniTask.Delay(TimeSpan.FromSeconds(_config.Seconds), cancellationToken: ct);
        }
    }
}
