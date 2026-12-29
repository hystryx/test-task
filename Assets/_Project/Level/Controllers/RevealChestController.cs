using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Level
{
    internal sealed class RevealChestController : VisualCommandController<OpenChestCommand>
    {
        private const float Seconds = 0.3f;

        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private readonly RoundScreen _screen;

        public RevealChestController(IControllerFactory controllerFactory, IResourceService resources,
            SceneRootView scene, RoundScreen screen) : base(controllerFactory)
        {
            _resources = resources;
            _scene = scene;
            _screen = screen;
        }

        protected override bool IsActual() =>
            States.Current.Chests[Command.ChestIndex] == States.After.Chests[Command.ChestIndex];

        protected override async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            _screen.LastRewards.Clear();
            var chest = _screen.View.Chests[Command.ChestIndex];
            var winning = States.After.Chests[Command.ChestIndex] == ChestState.Winning;
            chest.Animator.Play(winning ? ChestAnimation.Winning : ChestAnimation.Opened);
            if (winning)
            {
                var effect = await _resources.InstantiateAsync<EffectView>(LevelAssets.WinEffect, _scene.WorldRoot,
                    cancellationToken);
                _screen.Keep(effect);
                effect.Value.PlaceAt(chest.transform);
            }

            await UniTask.Delay(TimeSpan.FromSeconds(Seconds), cancellationToken: cancellationToken);
        }
    }
}
