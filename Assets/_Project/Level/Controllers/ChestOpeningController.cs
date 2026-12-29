using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;
using UnityEngine;

namespace TreasureHunt.Level
{
    /// <summary>
    /// Animates the opening of the chest with the index in args and completes when the animation has finished.
    /// Stopped earlier, it closes the chest. It sends no request.
    /// </summary>
    internal sealed class ChestOpeningController : ControllerWithResultBase<int, EmptyControllerResult>
    {
        private readonly IConfigService _config;
        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private readonly RoundScreen _screen;
        private ChestView _animating;

        public ChestOpeningController(IControllerFactory controllerFactory, IConfigService config,
            IResourceService resources, SceneRootView scene, RoundScreen screen) : base(controllerFactory)
        {
            _config = config;
            _resources = resources;
            _scene = scene;
            _screen = screen;
        }

        protected override async UniTask OnFlowAsync(CancellationToken cancellationToken)
        {
            var config = await _config.LoadAsync<ChestOpeningConfig>(ChestOpeningConfig.ConfigKey, cancellationToken);
            if (config.OpeningSeconds <= 0f)
            {
                Complete(default);
                return;
            }

            _animating = _screen.View.Chests[Args];
            var animator = _animating.Animator;
            animator.SetFloat(ChestAnimation.OpeningSpeed, 1f);
            animator.Play(ChestAnimation.Opening, 0, 0f);
            animator.Update(0f);
            var clipSeconds = animator.GetCurrentAnimatorStateInfo(0).length;
            animator.SetFloat(ChestAnimation.OpeningSpeed, clipSeconds / config.OpeningSeconds);

            var light = await _resources.InstantiateAsync<EffectView>(LevelAssets.OpeningLightEffect,
                _scene.WorldRoot, cancellationToken);
            AddDisposable(light);
            light.Value.PlaceAt(_animating.transform);

            await UniTask.WaitUntil(() =>
            {
                var state = animator.GetCurrentAnimatorStateInfo(0);
                return state.IsName(ChestAnimation.Opening) && state.normalizedTime >= 1f;
            }, cancellationToken: cancellationToken);
            _animating = null;
            Complete(default);
        }

        protected override void OnStop()
        {
            if (_animating != null) _animating.Animator.Play(ChestAnimation.Closing, 0, 0f);
        }
    }
}
