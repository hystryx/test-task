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
        private const string WinEffect = "Assets/_Project/Level/Content/Prefabs/Effects/Win.prefab";

        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private readonly RoundScreen _screen;
        private readonly ChestRevealConfig _config;

        public RevealChestController(IControllerFactory controllerFactory, IResourceService resources,
            SceneRootView scene, RoundScreen screen,
            ChestRevealConfig config) : base(controllerFactory)
        {
            _resources = resources;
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
                var effect = await _resources.InstantiateAsync<EffectView>(WinEffect, _scene.WorldRoot,
                    ct);
                _screen.Keep(effect);
                effect.Value.PlaceAt(chest.transform);
            }

            await UniTask.Delay(TimeSpan.FromSeconds(_config.Seconds), cancellationToken: ct);
        }
    }
}
