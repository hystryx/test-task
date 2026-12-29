using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using TreasureHunt.ResourceLoading;
using UnityEngine;
using UnityEngine.Pool;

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
        private readonly Dictionary<Type, IResource<ScriptableObject>> _loaded = new();

        public ScriptableConfigProvider(IResourceService resources, ConfigPaths paths)
        {
            _resources = resources;
            _paths = paths;
        }

        public async UniTask<TConfig> LoadAsync<TConfig>(CancellationToken ct) where TConfig : ScriptableObject =>
            (TConfig)await LoadAsync<TConfig>(typeof(TConfig), ct);

        public UniTask PreloadAsync(CancellationToken ct)
        {
            // WhenAll copies the tasks at once, so the list is free again right after the call.
            using var pooled = ListPool<UniTask>.Get(out var loading);
            foreach (var type in _paths.Types)
            {
                loading.Add(PreloadAsync(type, ct));
            }

            return UniTask.WhenAll(loading);
        }

        private async UniTask PreloadAsync(Type configType, CancellationToken ct)
        {
            try
            {
                await LoadAsync<ScriptableObject>(configType, ct);
            }
            catch (Exception exception) when (exception is not (OperationCanceledException or ConfigLoadException))
            {
                throw new ConfigLoadException(configType, exception);
            }
        }

        private async UniTask<ScriptableObject> LoadAsync<TAsset>(Type configType, CancellationToken ct)
            where TAsset : ScriptableObject
        {
            if (!_loaded.TryGetValue(configType, out var loaded))
            {
                if (!_paths.TryGet(configType, out var path))
                {
                    throw new ConfigLoadException(configType,
                        new InvalidOperationException("No path is bound to the type"));
                }

                var asset = await _resources.LoadAssetAsync<TAsset>(path, ct);
                // Another load of the same type may have finished while this one was running.
                if (_loaded.TryGetValue(configType, out loaded))
                {
                    asset.Dispose();
                }
                else
                {
                    loaded = asset;
                    _loaded.Add(configType, loaded);
                }
            }

            return loaded.Value;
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
