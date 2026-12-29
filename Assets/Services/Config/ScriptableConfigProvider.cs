using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using TreasureHunt.ResourceLoading;
using UnityEngine;

namespace TreasureHunt.Config
{
    /// <summary>
    /// Loads the asset bound to the config type. The config is the asset itself, so it stays loaded until the
    /// provider is disposed with its scope.
    /// </summary>
    internal sealed class ScriptableConfigProvider : IConfigProvider, IDisposable
    {
        private readonly IResourceService _resources;
        private readonly ConfigPaths _paths;
        private readonly Dictionary<Type, IDisposable> _loaded = new();

        public ScriptableConfigProvider(IResourceService resources, ConfigPaths paths)
        {
            _resources = resources;
            _paths = paths;
        }

        public async UniTask<TConfig> LoadAsync<TConfig>(CancellationToken ct) where TConfig : ScriptableObject
        {
            if (!_loaded.TryGetValue(typeof(TConfig), out var loaded))
            {
                if (!_paths.TryGet(typeof(TConfig), out var path))
                {
                    throw new ConfigLoadException(typeof(TConfig),
                        new InvalidOperationException("No path is bound to the type"));
                }

                var asset = await _resources.LoadAssetAsync<TConfig>(path, ct);
                // Another load of the same type may have finished while this one was running.
                if (_loaded.TryGetValue(typeof(TConfig), out loaded))
                {
                    asset.Dispose();
                }
                else
                {
                    loaded = asset;
                    _loaded.Add(typeof(TConfig), loaded);
                }
            }

            return ((IResource<TConfig>)loaded).Value;
        }

        public void Dispose()
        {
            foreach (var asset in _loaded.Values)
            {
                asset.Dispose();
            }

            _loaded.Clear();
        }
    }
}
