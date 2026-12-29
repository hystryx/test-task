using System;
using System.Collections;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TreasureHunt.Common;
using TreasureHunt.Level;
using TreasureHunt.ResourceLoading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace TreasureHunt.Services.Tests.PlayMode
{
    public sealed class AddressablesResourceServiceTests
    {
        private const string WrongKey = "Assets/_Project/Missing";

        private readonly IResourceService _service = new AddressablesResourceService(new ResourceAddresses());
        private int _operationsBefore;

        [UnitySetUp]
        public IEnumerator SetUp() => UniTask.ToCoroutine(async () =>
        {
            await Addressables.InitializeAsync().ToUniTask();
            await SettleAsync();
            _operationsBefore = OperationCount();
        });

        [UnityTest]
        public IEnumerator Load_ByABoundId_TakesTheAssetOfItsAddress() => UniTask.ToCoroutine(async () =>
        {
            var addresses = new ResourceAddresses();
            addresses.Bind("chest", LevelResourcesInstaller.ChestPath);
            var service = new AddressablesResourceService(addresses);

            using var resource = await service.LoadAssetAsync<GameObject>("chest", CancellationToken.None);

            Assert.IsNotNull(resource.Value);
        });

        [UnityTest]
        public IEnumerator Asset_LoadsAndIsReleasedByDispose() => Run(async () =>
        {
            var resource = await _service.LoadAssetAsync<GameObject>(LevelResourcesInstaller.ChestPath, CancellationToken.None);
            Assert.IsNotNull(resource.Value);
            Assert.Greater(OperationCount(), _operationsBefore);

            resource.Dispose();
            resource.Dispose();
        });

        [UnityTest]
        public IEnumerator Asset_SecondDisposeKeepsTheOtherOwnerLoaded() => Run(async () =>
        {
            var first = await _service.LoadAssetAsync<GameObject>(LevelResourcesInstaller.ChestPath, CancellationToken.None);
            var second = await _service.LoadAssetAsync<GameObject>(LevelResourcesInstaller.ChestPath, CancellationToken.None);

            first.Dispose();
            first.Dispose();
            await SettleAsync();
            Assert.Greater(OperationCount(), _operationsBefore);

            second.Dispose();
        });

        [UnityTest]
        public IEnumerator Instance_IsDestroyedByDispose() => Run(async () =>
        {
            var resource = await _service.InstantiateAsync<ChestView>(LevelResourcesInstaller.ChestPath, null, CancellationToken.None);
            Assert.AreEqual(1, ChestCount());

            resource.Dispose();
            resource.Dispose();
        });

        [UnityTest]
        public IEnumerator Instance_DisposeAfterTheObjectWasDestroyedReleasesTheAsset() => Run(async () =>
        {
            var resource = await _service.InstantiateAsync<GameObject>(LevelResourcesInstaller.ChestPath, null, CancellationToken.None);
            Object.Destroy(resource.Value);
            await UniTask.NextFrame();

            resource.Dispose();
        });

        [UnityTest]
        public IEnumerator Scene_LoadsAdditivelyAndIsUnloadedByDispose() => Run(async () =>
        {
            var scenes = SceneManager.sceneCount;
            var resource = await _service.LoadSceneAsync<SceneRootView>(LevelResourcesInstaller.ScenePath, CancellationToken.None);
            Assert.IsNotNull(resource.Value);
            Assert.AreEqual(scenes + 1, SceneManager.sceneCount);

            resource.Dispose();
            resource.Dispose();
            await SettleAsync();
            Assert.AreEqual(scenes, SceneManager.sceneCount);
        });

        [UnityTest]
        public IEnumerator Asset_CancelledMidLoadThrowsAtOnceAndReleases() => Run(() =>
            AssertCancelledAsync(ct => _service.LoadAssetAsync<GameObject>(LevelResourcesInstaller.ChestPath, ct)));

        [UnityTest]
        public IEnumerator Instance_CancelledMidLoadThrowsAtOnceAndReleases() => Run(() =>
            AssertCancelledAsync(ct => _service.InstantiateAsync<ChestView>(LevelResourcesInstaller.ChestPath, null, ct)));

        [UnityTest]
        public IEnumerator Scene_CancelledMidLoadThrowsAtOnceAndReleases() => Run(async () =>
        {
            var scenes = SceneManager.sceneCount;
            await AssertCancelledAsync(ct => _service.LoadSceneAsync<SceneRootView>(LevelResourcesInstaller.ScenePath, ct));
            await SettleAsync();
            Assert.AreEqual(scenes, SceneManager.sceneCount);
        });

        [UnityTest]
        public IEnumerator Asset_WrongKeyThrows() => Run(() =>
            AssertFailsAsync(() => _service.LoadAssetAsync<GameObject>(WrongKey, CancellationToken.None)));

        [UnityTest]
        public IEnumerator Instance_WrongKeyThrows() => Run(() =>
            AssertFailsAsync(() => _service.InstantiateAsync<ChestView>(WrongKey, null, CancellationToken.None)));

        [UnityTest]
        public IEnumerator Scene_WrongKeyThrows() => Run(() =>
            AssertFailsAsync(() => _service.LoadSceneAsync<SceneRootView>(WrongKey, CancellationToken.None)));

        [UnityTest]
        public IEnumerator Instance_MissingComponentThrowsAndLeavesNothing() => Run(() =>
            AssertFailsAsync(() => _service.InstantiateAsync<SceneRootView>(LevelResourcesInstaller.ChestPath, null,
                CancellationToken.None)));

        [UnityTest]
        public IEnumerator Scene_MissingComponentThrowsAndUnloads() => Run(async () =>
        {
            var scenes = SceneManager.sceneCount;
            await AssertFailsAsync(() => _service.LoadSceneAsync<ChestView>(LevelResourcesInstaller.ScenePath, CancellationToken.None));
            await SettleAsync();
            Assert.AreEqual(scenes, SceneManager.sceneCount);
        });

        /// <summary>Every test ends with no chest left and no Addressables operation still held.</summary>
        private IEnumerator Run(Func<UniTask> test) => UniTask.ToCoroutine(async () =>
        {
            await test();
            await SettleAsync();
            Assert.AreEqual(0, ChestCount());
            Assert.AreEqual(_operationsBefore, OperationCount());
        });

        private static async UniTask AssertCancelledAsync<T>(Func<CancellationToken, UniTask<IResource<T>>> load)
        {
            using var cancellation = new CancellationTokenSource();
            var task = load(cancellation.Token);
            Assert.AreEqual(UniTaskStatus.Pending, task.Status);

            cancellation.Cancel();
            Assert.AreEqual(UniTaskStatus.Canceled, task.Status);
            try
            {
                await task;
                Assert.Fail("Expected OperationCanceledException");
            }
            catch (OperationCanceledException)
            {
            }
        }

        private static async UniTask AssertFailsAsync<T>(Func<UniTask<IResource<T>>> load)
        {
            // Addressables also logs the failure as an error.
            LogAssert.ignoreFailingMessages = true;
            Exception thrown = null;
            try
            {
                await load();
            }
            catch (Exception exception)
            {
                thrown = exception;
            }

            Assert.IsNotNull(thrown);
            Assert.IsNotInstanceOf<OperationCanceledException>(thrown);
        }

        // Time, not frames: the editor delays loads by a fraction of a second and batch mode frames are very short.
        private static UniTask SettleAsync() => UniTask.Delay(TimeSpan.FromSeconds(1), DelayType.Realtime);

        private static int ChestCount() =>
            Object.FindObjectsByType<ChestView>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;

        // Addressables does not expose how many operations are alive; this is the only way to see a leak.
        private static int OperationCount() => (int)typeof(UnityEngine.ResourceManagement.ResourceManager)
            .GetProperty("OperationCacheCount", BindingFlags.Instance | BindingFlags.NonPublic)
            .GetValue(Addressables.ResourceManager);
    }
}
