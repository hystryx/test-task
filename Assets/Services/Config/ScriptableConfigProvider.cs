using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TreasureHunt.ResourceLoading;
using UnityEngine;

namespace TreasureHunt.Config
{
    public abstract class ScriptableConfigProvider<TAsset, TModel> : IConfigProvider<TModel>
        where TAsset : ScriptableObject
        where TModel : class
    {
        private readonly IResourceService _resources;

        protected ScriptableConfigProvider(IResourceService resources)
        {
            _resources = resources;
        }

        public async UniTask<TModel> LoadAsync(string key, CancellationToken ct)
        {
            try
            {
                using var asset = await _resources.LoadAssetAsync<TAsset>(key, ct);
                return Map(asset.Value);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                throw new ConfigLoadException(key, typeof(TModel), exception);
            }
        }

        protected abstract TModel Map(TAsset asset);
    }
}
