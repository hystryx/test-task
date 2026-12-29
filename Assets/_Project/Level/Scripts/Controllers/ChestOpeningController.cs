using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Config;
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
        private readonly EffectService _effects;
        private readonly SceneRootView _scene;
        private readonly RoundScreen _screen;
        private ChestView _animating;

        public ChestOpeningController(IControllerFactory controllerFactory, IConfigService config,
            EffectService effects, SceneRootView scene, RoundScreen screen) : base(controllerFactory)
        {
            _config = config;
            _effects = effects;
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

            await _effects.PlayAsync(LightEffect, _scene.WorldRoot, _animating.transform, ct).AddDisposables(this);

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
