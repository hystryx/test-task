using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.ResourceLoading;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Level
{
    /// <summary>Flies a currency icon from the opened chest to its counter, which changes on arrival.</summary>
    internal sealed class FlyRewardController : VisualCommandController<GrantRewardCommand>
    {
        private const float Seconds = 0.6f;
        /// <summary>World units the path bends upwards.</summary>
        private const float Arc = 1.5f;
        private const float IconSize = 100f;

        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private readonly RoundScreen _screen;

        public FlyRewardController(IControllerFactory controllerFactory, IResourceService resources,
            SceneRootView scene, RoundScreen screen) : base(controllerFactory)
        {
            _resources = resources;
            _scene = scene;
            _screen = screen;
        }

        protected override async UniTask PlayAsync(CancellationToken ct)
        {
            var reward = Command.Reward;
            _screen.LastRewards.Add(reward);
            var counter = _screen.View.Hud.Counters.Counters
                .FirstOrDefault(view => view.CurrencyId == reward.CurrencyId);
            // A currency without a counter has nowhere to fly.
            if (counter == null)
            {
                return;
            }

            var trail = await _resources.InstantiateAsync<EffectView>(LevelAssets.FlyingRewardEffect,
                _scene.WorldRoot, ct);
            _screen.Keep(trail);

            // The chain opened one chest: the one that differs from the state before the chain.
            var index = Enumerable.Range(0, States.After.Chests.Count)
                .First(i => States.Initial.Chests[i] != States.After.Chests[i]);
            var chest = _screen.View.Chests[index];
            trail.Value.PlaceAt(chest.transform);

            var icon = new GameObject("FlyingReward", typeof(RectTransform), typeof(Image));
            try
            {
                var rect = (RectTransform)icon.transform;
                rect.SetParent(_scene.RewardRoot, false);
                rect.sizeDelta = new Vector2(IconSize, IconSize);
                var image = icon.GetComponent<Image>();
                image.raycastTarget = false;
                image.preserveAspect = true;
                if (counter.Icon.TryGetComponent<Image>(out var source))
                {
                    image.sprite = source.sprite;
                }

                var from = chest.RewardOrigin.position;
                var depth = rect.position.z;
                for (var time = 0f; time < Seconds; time += Time.deltaTime)
                {
                    var progress = time / Seconds;
                    var point = Vector3.Lerp(from, counter.Icon.position, progress * progress);
                    point.y += Arc * 4f * progress * (1f - progress);
                    rect.position = new Vector3(point.x, point.y, depth);
                    trail.Value.transform.position = new Vector3(point.x, point.y, from.z);
                    await UniTask.Yield(PlayerLoopTiming.Update, ct);
                }
            }
            finally
            {
                if (icon != null)
                {
                    Object.Destroy(icon);
                }
            }

            trail.Value.Particles.Stop();
            _screen.ShownBalances[reward.CurrencyId] += reward.Amount;
            _screen.CounterUpdates.Show(reward.CurrencyId, _screen.ShownBalances[reward.CurrencyId]);
        }
    }
}
