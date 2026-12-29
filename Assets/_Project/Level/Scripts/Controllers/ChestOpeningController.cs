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
        private const string LightEffect = "Assets/_Project/Level/Content/Prefabs/Effects/OpeningLight.prefab";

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

        protected override async UniTask OnFlowAsync(CancellationToken ct)
        {
            var config = await _config.LoadAsync<ChestOpeningConfig>(ct);
            if (config.OpeningSeconds <= 0f)
            {
                Complete(default);
                return;
            }

            _animating = _screen.View.Chests[Args];
            var animator = _animating.Animator;
            animator.SetFloat(ChestView.OpeningSpeed, 1f);
            animator.Play(ChestView.Opening, 0, 0f);
            animator.Update(0f);
            var clipSeconds = animator.GetCurrentAnimatorStateInfo(0).length;
            animator.SetFloat(ChestView.OpeningSpeed, clipSeconds / config.OpeningSeconds);

            var light = await _resources.InstantiateAsync<EffectView>(LightEffect,
                _scene.WorldRoot, ct).AddDisposables(this);
            light.Value.PlaceAt(_animating.transform);

            await UniTask.WaitUntil(() =>
            {
                var state = animator.GetCurrentAnimatorStateInfo(0);
                return state.IsName(ChestView.Opening) && state.normalizedTime >= 1f;
            }, cancellationToken: ct);
            _animating = null;
            Complete(default);
        }

        protected override void OnStop()
        {
            if (_animating != null)
            {
                _animating.Animator.Play(ChestView.Closing, 0, 0f);
            }
        }
    }
}
