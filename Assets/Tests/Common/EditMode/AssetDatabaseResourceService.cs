using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TreasureHunt.ResourceLoading;
using UnityEditor;
using UnityEngine;

namespace TreasureHunt.Common.Tests
{
    /// <summary>Loads the real asset from the project, so the tests also check the config keys.</summary>
    internal sealed class AssetDatabaseResourceService : IResourceService
    {
        public UniTask<IResource<T>> LoadAssetAsync<T>(string key, CancellationToken ct)
        {
            var asset = (T)(object)AssetDatabase.LoadAssetAtPath(key, typeof(T));
            return UniTask.FromResult<IResource<T>>(new Resource<T>(asset));
        }

        public UniTask<IResource<T>> InstantiateAsync<T>(string key, Transform parent, CancellationToken ct) =>
            throw new NotSupportedException();

        public UniTask<IResource<T>> LoadSceneAsync<T>(string key, CancellationToken ct) =>
            throw new NotSupportedException();

        private sealed class Resource<T> : IResource<T>
        {
            public Resource(T value)
            {
                Value = value;
            }

            public T Value { get; }

            public void Dispose()
            {
            }
        }
    }
}
