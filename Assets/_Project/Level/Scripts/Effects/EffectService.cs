using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using TreasureHunt.ResourceLoading;
using UnityEngine;

namespace TreasureHunt.Level
{
    /// <summary>
    /// Plays the particle effects of a round. Disposing an effect neither cuts it nor waits for it: a looping one
    /// stops emitting, and the object is released when its last particle has died.
    /// </summary>
    internal sealed class EffectService : IDisposable
    {
        private readonly IResourceService _resources;
        private readonly HashSet<Effect> _alive = new();
        private readonly CancellationTokenSource _stopped = new();

        public EffectService(IResourceService resources)
        {
            _resources = resources;
        }

        /// <summary>At the position and scale of the target.</summary>
        public async UniTask<Effect> PlayAsync(string key, Transform parent, Transform target, CancellationToken ct)
        {
            var resource = await _resources.InstantiateAsync<EffectView>(key, parent, ct);
            var effect = new Effect(this, resource);
            effect.Transform.position = target.position;
            effect.Transform.localScale = target.localScale;
            _alive.Add(effect);
            return effect;
        }

        /// <summary>The round is over: nothing is left to fade.</summary>
        public void Dispose()
        {
            _stopped.Cancel();
            foreach (var effect in _alive)
            {
                effect.Resource.Dispose();
            }

            _alive.Clear();
            _stopped.Dispose();
        }

        private async UniTaskVoid ReleaseAsync(Effect effect)
        {
            var particles = effect.Resource.Value.Particles;
            if (particles != null)
            {
                if (particles.main.loop)
                {
                    particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                }

                await UniTask.WaitWhile(() => particles != null && particles.IsAlive(true),
                    cancellationToken: _stopped.Token);
            }

            _alive.Remove(effect);
            effect.Resource.Dispose();
        }

        internal sealed class Effect : IDisposable
        {
            private readonly EffectService _service;
            private bool _disposed;

            public Effect(EffectService service, IResource<EffectView> resource)
            {
                _service = service;
                Resource = resource;
            }

            public IResource<EffectView> Resource { get; }
            public Transform Transform => Resource.Value.transform;

            public void Dispose()
            {
                if (!_disposed && _service._alive.Contains(this))
                {
                    _disposed = true;
                    _service.ReleaseAsync(this).Forget();
                }
            }
        }
    }
}
