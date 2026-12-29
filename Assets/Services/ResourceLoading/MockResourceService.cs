using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace TreasureHunt.ResourceLoading
{
    /// <summary>Stand-in until AddressablesResourceService: no release on cancellation or failure.</summary>
    internal sealed class MockResourceService : IResourceService
    {
        public async UniTask<IResource<T>> LoadAssetAsync<T>(string key, CancellationToken ct)
        {
            var handle = Addressables.LoadAssetAsync<T>(key);
            var asset = await handle.ToUniTask(cancellationToken: ct);
            return new Resource<T>(asset, () => Addressables.Release(handle));
        }

        public async UniTask<IResource<T>> InstantiateAsync<T>(string key, Transform parent, CancellationToken ct)
        {
            var handle = Addressables.InstantiateAsync(key, parent);
            var instance = await handle.ToUniTask(cancellationToken: ct);
            var value = typeof(T) == typeof(GameObject) ? (T)(object)instance : instance.GetComponent<T>();
            return new Resource<T>(value, () =>
            {
                if (instance != null) Addressables.ReleaseInstance(instance);
            });
        }

        public async UniTask<IResource<T>> LoadSceneAsync<T>(string key, CancellationToken ct)
        {
            var handle = Addressables.LoadSceneAsync(key, LoadSceneMode.Additive);
            var scene = await handle.ToUniTask(cancellationToken: ct);
            foreach (var root in scene.Scene.GetRootGameObjects())
            {
                if (root.TryGetComponent<T>(out var value))
                    return new Resource<T>(value, () => Addressables.UnloadSceneAsync(handle));
            }

            throw new InvalidOperationException($"No {typeof(T).Name} on the roots of scene '{key}'");
        }

        private sealed class Resource<T> : IResource<T>
        {
            private Action _release;

            public Resource(T value, Action release)
            {
                Value = value;
                _release = release;
            }

            public T Value { get; }

            public void Dispose()
            {
                var release = _release;
                _release = null;
                release?.Invoke();
            }
        }
    }
}
