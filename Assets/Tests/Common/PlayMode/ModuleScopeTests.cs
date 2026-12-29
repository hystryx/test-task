using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TreasureHunt.ResourceLoading;
using UnityEngine;
using UnityEngine.TestTools;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace TreasureHunt.Common.Tests.PlayMode
{
    public sealed class ModuleScopeTests
    {
        private readonly List<string> _released = new();
        private GameObject _root;
        private IObjectResolver _parent;

        [SetUp]
        public void SetUp()
        {
            _released.Clear();
            _root = new GameObject("Scene");
            _parent = new ContainerBuilder().Build();
        }

        [TearDown]
        public void TearDown()
        {
            _parent.Dispose();
            Object.DestroyImmediate(_root);
        }

        [UnityTest]
        public IEnumerator Dispose_ReleasesTheScopeThenTheScene() => UniTask.ToCoroutine(async () =>
        {
            var module = await LoadAsync(new Installer(_released), CancellationToken.None);
            module.Resolver.Resolve<Tracked>();

            module.Dispose();

            CollectionAssert.AreEqual(new[] { "scope", "scene" }, _released);
        });

        [UnityTest]
        public IEnumerator FailedInstaller_ReleasesTheScene() => UniTask.ToCoroutine(async () =>
        {
            try
            {
                await LoadAsync(new BrokenInstaller(), CancellationToken.None);
                Assert.Fail("No exception");
            }
            catch (InvalidOperationException)
            {
            }

            CollectionAssert.AreEqual(new[] { "scene" }, _released);
        });

        [UnityTest]
        public IEnumerator CancelledModule_IsReleased() => UniTask.ToCoroutine(async () =>
        {
            using var stop = new CancellationTokenSource();
            var run = RunAsync(stop.Token);

            stop.Cancel();
            Assert.IsTrue(await run.SuppressCancellationThrow());

            CollectionAssert.AreEqual(new[] { "scope", "scene" }, _released);
        });

        /// <summary>The way the app flow holds a module.</summary>
        private async UniTask RunAsync(CancellationToken ct)
        {
            using var module = await LoadAsync(new Installer(_released), ct);
            module.Resolver.Resolve<Tracked>();
            await UniTask.Never(ct);
        }

        private UniTask<ModuleScope> LoadAsync(IInstaller installer, CancellationToken ct) =>
            ModuleScope.LoadAsync(new Scenes(_root, _released), _parent, "scene", new[] { installer }, null, ct);

        private sealed class Tracked : IDisposable
        {
            private readonly List<string> _released;

            public Tracked(List<string> released)
            {
                _released = released;
            }

            public void Dispose() => _released.Add("scope");
        }

        private sealed class Installer : IInstaller
        {
            private readonly List<string> _released;

            public Installer(List<string> released)
            {
                _released = released;
            }

            public void Install(IContainerBuilder builder) =>
                builder.Register(_ => new Tracked(_released), Lifetime.Scoped);
        }

        private sealed class BrokenInstaller : IInstaller
        {
            public void Install(IContainerBuilder builder) => throw new InvalidOperationException("broken");
        }

        private sealed class Scenes : IResourceService, IResource<SceneRootView>
        {
            private readonly List<string> _released;

            public Scenes(GameObject root, List<string> released)
            {
                _released = released;
                Value = root.AddComponent<SceneRootView>();
            }

            public SceneRootView Value { get; }

            public void Dispose() => _released.Add("scene");

            public UniTask<IResource<T>> LoadSceneAsync<T>(string key, CancellationToken ct) =>
                UniTask.FromResult((IResource<T>)(object)this);

            public UniTask<IResource<T>> LoadAssetAsync<T>(string key, CancellationToken ct) =>
                throw new NotSupportedException();

            public UniTask<IResource<T>> InstantiateAsync<T>(string key, Transform parent, CancellationToken ct) =>
                throw new NotSupportedException();
        }
    }
}
