#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using NUnit.Framework;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.ResourceLoading;
using TreasureHunt.Wallet;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VContainer;
using VContainer.Internal;
using Object = UnityEngine.Object;

namespace TreasureHunt.Meta.Tests
{
    /// <summary>Runs the Home controller in the meta scene with the real prefabs and fake services.</summary>
    public sealed class MetaSceneControllerTests
    {
        private const string ScenePath = "Assets/_Project/Meta/Content/Scenes/Meta.unity";
        private readonly List<MetaResult> _results = new List<MetaResult>();
        private CancellationTokenSource _stop;
        private IObjectResolver _resolver;
        private HomeView _view;
        private bool _keepInstances;

        private static TConfig Config<TConfig>(string json) where TConfig : ScriptableObject
        {
            var config = ScriptableObject.CreateInstance<TConfig>();
            JsonUtility.FromJsonOverwrite(json, config);
            return config;
        }

        [SetUp]
        public void SetUp()
        {
            _results.Clear();
            _keepInstances = false;
        }

        [TearDown]
        public void TearDown()
        {
            _stop?.Cancel();
            _stop?.Dispose();
            _resolver?.Dispose();
        }

        [UnityTest]
        public IEnumerator StartButton_CompletesWithStartRequested()
        {
            yield return Launch(new MetaSceneArgs(5, true));

            Assert.AreEqual("Level 5", _view.LevelText.text);
            Assert.IsTrue(_view.StartButton.gameObject.activeInHierarchy);
            Assert.IsFalse(_view.ComingSoon.activeSelf);
            _view.StartButton.onClick.Invoke();
            yield return null;

            CollectionAssert.AreEqual(new[] { MetaResult.StartRequested }, _results);
        }

        [UnityTest]
        public IEnumerator DoubleTap_StartsOneRound()
        {
            yield return Launch(new MetaSceneArgs(1, true));

            var button = _view.StartButton;
            button.onClick.Invoke();
            button.onClick.Invoke();
            yield return null;

            CollectionAssert.AreEqual(new[] { MetaResult.StartRequested }, _results);
        }

        [UnityTest]
        public IEnumerator AfterLastLevel_ShowsNonClickableComingSoon()
        {
            yield return Launch(new MetaSceneArgs(11, false));

            Assert.IsTrue(_view.ComingSoon.activeInHierarchy);
            Assert.IsFalse(_view.StartButton.gameObject.activeSelf);
            Assert.IsFalse(_view.LevelText.gameObject.activeSelf);
            Assert.IsNull(_view.ComingSoon.GetComponentInChildren<UnityEngine.UI.Selectable>());
            _view.StartButton.onClick.Invoke();
            yield return null;

            CollectionAssert.IsEmpty(_results);
        }

        [UnityTest]
        public IEnumerator SettingsButton_OpensOnePopupWithoutLeave()
        {
            yield return Launch(new MetaSceneArgs(1, true));

            _view.SettingsButton.onClick.Invoke();
            _view.SettingsButton.onClick.Invoke();
            yield return null;

            var popups = Object.FindObjectsByType<SettingsPopupView>(FindObjectsSortMode.None);
            Assert.AreEqual(1, popups.Length);
            Assert.IsFalse(popups[0].HomeButton.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator Stopped_LeavesNoSubscription()
        {
            _keepInstances = true;
            yield return Launch(new MetaSceneArgs(1, true));

            _stop.Cancel();
            _view.StartButton.onClick.Invoke();
            _view.SettingsButton.onClick.Invoke();
            yield return null;

            CollectionAssert.IsEmpty(_results);
            Assert.IsNull(Object.FindAnyObjectByType<SettingsPopupView>());
        }

        private IEnumerator Launch(MetaSceneArgs args)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath,
                new LoadSceneParameters(LoadSceneMode.Single));

            var builder = new ContainerBuilder();
            builder.RegisterMessagePipe();
            builder.RegisterInstance(Object.FindAnyObjectByType<SceneRootView>());
            builder.RegisterInstance<IResourceService>(new PrefabResources { KeepInstances = _keepInstances });
            builder.RegisterInstance<IWallet>(new EmptyWallet());
            builder.RegisterInstance<ISettings>(new DefaultSettings());
            builder.RegisterInstance(Config<SettingsPopupConfig>("{\"_animationSeconds\":0.15,\"_hiddenScale\":0.85}"));
            _resolver = builder.Build();

            _stop = new CancellationTokenSource();
            new Host(new Factory(_resolver), args, _results).LaunchTree(_stop.Token);
            yield return null;
            _view = Object.FindAnyObjectByType<HomeView>();
            Assert.IsNotNull(_view);
        }

        private sealed class Host : RootController
        {
            private readonly MetaSceneArgs _args;
            private readonly List<MetaResult> _results;

            public Host(IControllerFactory factory, MetaSceneArgs args, List<MetaResult> results) : base(factory)
            {
                _args = args;
                _results = results;
            }

            protected override void OnStart()
            {
                base.OnStart();
                RunAsync().Forget();
            }

            private async UniTaskVoid RunAsync() => _results.Add(
                await ExecuteAndWaitResultAsync<MetaSceneController, MetaSceneArgs, MetaResult>(_args,
                    CancellationToken));
        }

        private sealed class Factory : IControllerFactory
        {
            private readonly IObjectResolver _resolver;

            public Factory(IObjectResolver resolver) => _resolver = resolver;

            public IController Create<T>() where T : class, IController =>
                (IController)InjectorCache.GetOrBuild(typeof(T)).CreateInstance(_resolver,
                    new IInjectParameter[] { new SelfParameter(this) });
        }

        private sealed class SelfParameter : IInjectParameter
        {
            private readonly IControllerFactory _factory;

            public SelfParameter(IControllerFactory factory) => _factory = factory;

            public bool Match(Type parameterType, string parameterName) => parameterType == typeof(IControllerFactory);

            public object GetValue(IObjectResolver resolver) => _factory;
        }

        private static ResourceAddresses Addresses()
        {
            var builder = new ContainerBuilder();
            builder.Register<ResourceAddresses>(Lifetime.Singleton);
            new MetaResourcesInstaller().Install(builder);
            new CommonResourcesInstaller().Install(builder);
            return builder.Build().Resolve<ResourceAddresses>();
        }

        private sealed class PrefabResources : IResourceService
        {
            private readonly ResourceAddresses _addresses = Addresses();

            public bool KeepInstances { get; set; }

            public UniTask<IResource<T>> InstantiateAsync<T>(string key, Transform parent, CancellationToken ct)
            {
                var instance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(_addresses.Resolve(key)), parent);
                return UniTask.FromResult<IResource<T>>(new Instance<T>(instance, KeepInstances));
            }

            public UniTask<IResource<T>> LoadAssetAsync<T>(string key, CancellationToken ct) =>
                throw new NotSupportedException();

            public UniTask<IResource<T>> LoadSceneAsync<T>(string key, CancellationToken ct) =>
                throw new NotSupportedException();

            private sealed class Instance<T> : IResource<T>
            {
                private readonly GameObject _instance;

                private readonly bool _keep;

                public Instance(GameObject instance, bool keep)
                {
                    _instance = instance;
                    _keep = keep;
                }

                public T Value => _instance.GetComponent<T>();

                public void Dispose()
                {
                    if (_instance != null && !_keep)
                    {
                        Object.Destroy(_instance);
                    }
                }
            }
        }

        private sealed class EmptyWallet : IWallet
        {
            public UniTask InitializeAsync(CancellationToken ct) => UniTask.CompletedTask;
            public long GetBalance(Currency currency) => 0;
            public void Add(Currency currency, long amount) => throw new NotSupportedException();
            public bool TrySpend(Currency currency, long amount) => false;
        }

        private sealed class DefaultSettings : ISettings
        {
            public bool IsEnabled(SettingId id) => true;

            public void SetEnabled(SettingId id, bool enabled)
            {
            }
        }
    }
}
#endif
