using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Pool;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace TreasureHunt.ResourceLoading
{
    internal sealed class AddressablesResourceService : IResourceService
    {
        private readonly ResourceAddresses _addresses;

        public AddressablesResourceService(ResourceAddresses addresses)
        {
            _addresses = addresses;
        }

        public async UniTask<IResource<T>> LoadAssetAsync<T>(string key, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var handle = Addressables.LoadAssetAsync<T>(_addresses.Resolve(key));
            await WaitAsync(handle, ReleaseAsset, ct);
            return new Resource<T>(handle.Result, () => ReleaseAsset(handle));
        }

        public async UniTask<IResource<T>> InstantiateAsync<T>(string key, Transform parent, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var handle = Addressables.InstantiateAsync(_addresses.Resolve(key), parent);
            await WaitAsync(handle, ReleaseInstance, ct);

            var instance = handle.Result;
            if (typeof(T) == typeof(GameObject))
            {
                return new Resource<T>((T)(object)instance, () => ReleaseInstance(handle));
            }
            if (instance.TryGetComponent<T>(out var component))
            {
                return new Resource<T>(component, () => ReleaseInstance(handle));
            }

            ReleaseInstance(handle);
            throw new InvalidOperationException($"No {typeof(T).Name} on the root of prefab '{key}'");
        }

        public async UniTask<IResource<T>> LoadSceneAsync<T>(string key, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var handle = Addressables.LoadSceneAsync(_addresses.Resolve(key), LoadSceneMode.Additive);
            await WaitAsync(handle, ReleaseScene, ct);

            using var pooled = ListPool<GameObject>.Get(out var roots);
            handle.Result.Scene.GetRootGameObjects(roots);
            foreach (var root in roots)
            {
                if (root.TryGetComponent<T>(out var value))
                {
                    return new Resource<T>(value, () => ReleaseScene(handle));
                }
            }

            ReleaseScene(handle);
            throw new InvalidOperationException($"No {typeof(T).Name} on the roots of scene '{key}'");
        }

        /// <summary>
        /// Returns once the load has succeeded. A failed load is released and thrown. A cancelled one throws at once
        /// and is released when it finishes, because Addressables cannot abort it.
        /// </summary>
        private static async UniTask WaitAsync<TResult>(AsyncOperationHandle<TResult> handle,
            Action<AsyncOperationHandle<TResult>> release, CancellationToken ct)
        {
            var completion = new UniTaskCompletionSource();
            // The exception is read here: a failed operation can be invalid by the time the caller resumes.
            handle.Completed += finished =>
            {
                if (finished.Status == AsyncOperationStatus.Succeeded)
                {
                    completion.TrySetResult();
                }
                else
                {
                    completion.TrySetException(finished.OperationException
                        ?? new InvalidOperationException($"Failed to load {typeof(TResult).Name}"));
                }
            };

            try
            {
                await completion.Task.AttachExternalCancellation(ct);
            }
            catch (OperationCanceledException)
            {
                handle.Completed += release;
                throw;
            }
            catch
            {
                if (handle.IsValid())
                {
                    Addressables.Release(handle);
                }
                throw;
            }
        }

        // Each release checks the handle: Addressables releases scenes and instances itself when Unity unloads them.
        private static void ReleaseAsset<T>(AsyncOperationHandle<T> handle)
        {
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }
        }

        private static void ReleaseInstance(AsyncOperationHandle<GameObject> handle)
        {
            if (handle.IsValid())
            {
                Addressables.ReleaseInstance(handle);
            }
        }

        private static void ReleaseScene(AsyncOperationHandle<SceneInstance> handle)
        {
            if (handle.IsValid())
            {
                Addressables.UnloadSceneAsync(handle);
            }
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
