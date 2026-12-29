using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.ResourceLoading;
using UnityEngine;
using ZLinq;

namespace TreasureHunt.Level
{
    /// <summary>Flies a currency icon from the opened chest to its counter, which changes on arrival.</summary>
    internal sealed class GrantRewardVisualController : VisualCommandController<GrantRewardCommand>
    {
        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private readonly RoundScreen _screen;
        private readonly RewardFlightConfig _config;
        private readonly EffectService _effects;

        public GrantRewardVisualController(IControllerFactory controllerFactory, IResourceService resources,
            SceneRootView scene, RoundScreen screen,
            RewardFlightConfig config, EffectService effects) : base(controllerFactory)
        {
            _resources = resources;
            _scene = scene;
            _screen = screen;
            _config = config;
            _effects = effects;
        }

        protected override async UniTask OnFlowAsync(CancellationToken ct)
        {
            // Always played: the reward is already in the wallet.
            NotifyStarted();
            var reward = Command.Reward;
            var counter = _screen.Counter(reward.Currency);
            // A currency without a counter has nowhere to fly.
            if (counter == null)
            {
                Complete(VisualOutcome.Completed);
                return;
            }

            // The chain opened one chest: the one that differs from the state before the chain.
            var index = ValueEnumerable.Range(0, States.After.Chests.Count)
                .First(i => States.Initial.Chests[i] != States.After.Chests[i]);
            var chest = _screen.View.Chests[index];
            // Disposed with this controller: the trail stops emitting and fades on its own.
            var (trail, icon) = await UniTask.WhenAll(
                _effects.PlayAsync(LevelResources.FlyingRewardTrail, _scene.WorldRoot, chest.transform, ct)
                    .AddDisposables(this),
                _resources.InstantiateAsync<FlyingRewardView>(LevelResources.FlyingRewardIcon, _scene.RewardRoot, ct)
                    .AddDisposables(this));

            // Released on arrival, and on cancel too.
            using (icon)
            {
                var rect = icon.Value.Root;
                rect.sizeDelta = new Vector2(_config.IconSize, _config.IconSize);
                icon.Value.Icon.sprite = counter.Icon.sprite;
                // Off in the prefab: the icon may be loaded before the trail and must not show until then.
                icon.Value.Icon.enabled = true;

                var from = chest.RewardOrigin.position;
                var to = counter.Icon.transform;
                var depth = rect.position.z;
                for (var time = 0f; time < _config.Seconds; time += Time.deltaTime)
                {
                    var progress = time / _config.Seconds;
                    var point = Vector3.Lerp(from, to.position, progress * progress);
                    point.y += _config.Arc * 4f * progress * (1f - progress);
                    rect.position = new Vector3(point.x, point.y, depth);
                    trail.Transform.position = new Vector3(point.x, point.y, from.z);
                    await UniTask.Yield(PlayerLoopTiming.Update, ct);
                }
            }

            _screen.ShownBalances[reward.Currency] += reward.Amount;
            counter.Amount.text = _screen.ShownBalances[reward.Currency].ToString();
            Complete(VisualOutcome.Completed);
        }
    }
}
