using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TreasureHunt.ResourceLoading
{
    /// <summary>Loads addressable content. Keys are asset paths. Every result is released by disposing it.</summary>
    public interface IResourceService
    {
        UniTask<IResource<T>> LoadAssetAsync<T>(string key, CancellationToken ct);
        UniTask<IResource<T>> InstantiateAsync<T>(string key, Transform parent, CancellationToken ct);
        /// <summary>Loads the scene additively and returns the T found on one of its roots.</summary>
        UniTask<IResource<T>> LoadSceneAsync<T>(string key, CancellationToken ct);
    }

    public interface IResource<out T> : IDisposable
    {
        T Value { get; }
    }
}
