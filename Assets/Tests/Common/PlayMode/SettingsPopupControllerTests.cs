using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using NUnit.Framework;
using Playtika.Controllers;
using TreasureHunt.ResourceLoading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.TestTools;
using VContainer;
using Object = UnityEngine.Object;

namespace TreasureHunt.Common.Tests.PlayMode
{
    public sealed class SettingsPopupControllerTests
    {
        private readonly Clicks _clicks = new();
        private FakeSettings _settings;
        private GameObject _scene;
        private Host _host;
        private CancellationTokenSource _cancellation;

        private static TConfig Config<TConfig>(string json) where TConfig : ScriptableObject
        {
            var config = ScriptableObject.CreateInstance<TConfig>();
            JsonUtility.FromJsonOverwrite(json, config);
            return config;
        }

        [SetUp]
        public void SetUp()
        {
            _settings = new FakeSettings();
            _clicks.Count = 0;
            _scene = new GameObject("Scene", typeof(RectTransform), typeof(Canvas));
            // The safe area needs a canvas on the screen.
            _scene.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            _cancellation = new CancellationTokenSource();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            _cancellation.Cancel();
            _cancellation.Dispose();
            Object.DestroyImmediate(_scene);
        }

        [UnityTest]
        public IEnumerator Close_CompletesWithClosed_AndRemovesThePopup()
        {
            yield return Open(canLeave: true);

            View().CloseButton.onClick.Invoke();
            yield return Wait(() => _host.Result.HasValue);

            Assert.AreEqual(SettingsPopupResult.Closed, _host.Result);
            yield return Wait(() => View() == null);
        }

        [UnityTest]
        public IEnumerator Home_CompletesWithLeaveToHome()
        {
            yield return Open(canLeave: true);

            View().HomeButton.onClick.Invoke();
            yield return Wait(() => _host.Result.HasValue);

            Assert.AreEqual(SettingsPopupResult.LeaveToHome, _host.Result);
        }

        [UnityTest]
        public IEnumerator CannotLeave_HidesTheHomeButton()
        {
            yield return Open(canLeave: false);

            Assert.IsFalse(View().HomeButton.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator Toggles_ShowAndChangeTheSettings()
        {
            _settings.Disabled.Add(SettingId.Music);
            yield return Open(canLeave: false);

            Assert.IsTrue(View().ToggleOf(SettingId.Sound).isOn);
            Assert.IsFalse(View().ToggleOf(SettingId.Music).isOn);
            View().ToggleOf(SettingId.Haptics).isOn = false;

            Assert.IsFalse(_settings.IsEnabled(SettingId.Haptics));
        }

        [UnityTest]
        public IEnumerator TogglesAndButtons_PublishTheClick()
        {
            yield return Open(canLeave: false);

            View().ToggleOf(SettingId.Music).isOn = false;
            View().CloseButton.onClick.Invoke();

            Assert.AreEqual(2, _clicks.Count);
        }

        [UnityTest]
        public IEnumerator WithTimeStopped_OpensAndCloses()
        {
            Time.timeScale = 0f;
            yield return Open(canLeave: false);

            yield return Wait(() => Mathf.Approximately(View().Group.alpha, 1f));
            Assert.AreEqual(Vector3.one, View().Panel.localScale);
            View().CloseButton.onClick.Invoke();
            yield return Wait(() => _host.Result.HasValue);
        }

        [UnityTest]
        public IEnumerator Stopped_LeavesNoSubscription()
        {
            yield return Open(canLeave: true, keepInstance: true);
            var view = View();

            _cancellation.Cancel();
            view.ToggleOf(SettingId.Sound).isOn = false;
            view.CloseButton.onClick.Invoke();
            view.HomeButton.onClick.Invoke();
            yield return null;

            Assert.IsTrue(_settings.IsEnabled(SettingId.Sound));
            Assert.IsNull(_host.Result);
        }

        private sealed class Clicks : IPublisher<ButtonClickedMessage>
        {
            public int Count { get; set; }

            public void Publish(ButtonClickedMessage message) => Count++;
        }

        private static SettingsPopupView View() => Object.FindAnyObjectByType<SettingsPopupView>();

        private IEnumerator Open(bool canLeave, bool keepInstance = false)
        {
            var scene = _scene.AddComponent<SceneRootView>();
            typeof(SceneRootView).GetField("_popupRoot", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(scene, (RectTransform)_scene.transform);
            _host = new Host(new Factory(scene, _settings, _clicks) { KeepInstance = keepInstance }, new SettingsPopupArgs(canLeave));
            _host.LaunchTree(_cancellation.Token);
            yield return Wait(() => View() != null);
            yield return null;
        }

        private static IEnumerator Wait(Func<bool> done)
        {
            var deadline = Time.realtimeSinceStartup + 10f;
            while (!done())
            {
                Assert.Less(Time.realtimeSinceStartup, deadline, "Timed out");
                yield return null;
            }
        }

        private sealed class Host : RootController
        {
            private readonly SettingsPopupArgs _args;

            public Host(IControllerFactory factory, SettingsPopupArgs args) : base(factory)
            {
                _args = args;
            }

            public SettingsPopupResult? Result { get; private set; }

            protected override void OnStart()
            {
                base.OnStart();
                RunAsync().Forget();
            }

            private async UniTaskVoid RunAsync() =>
                Result = await ExecuteAndWaitResultAsync<SettingsPopupController, SettingsPopupArgs,
                    SettingsPopupResult>(_args, CancellationToken);
        }

        private sealed class Factory : IControllerFactory
        {
            private readonly SceneRootView _scene;
            private readonly ISettings _settings;
            private readonly IPublisher<ButtonClickedMessage> _clicks;

            /// <summary>The popup stays after the release, so that its buttons can be pressed.</summary>
            public bool KeepInstance { get; set; }

            public Factory(SceneRootView scene, ISettings settings, IPublisher<ButtonClickedMessage> clicks)
            {
                _clicks = clicks;
                _scene = scene;
                _settings = settings;
            }

            public IController Create<T>() where T : class, IController =>
                new SettingsPopupController(this, new Resources(KeepInstance), _scene, _settings,
                        Config<SettingsPopupConfig>("{\"_animationSeconds\":0.15,\"_hiddenScale\":0.85}"), _clicks);
        }

        private static ResourceAddresses Addresses()
        {
            var builder = new ContainerBuilder();
            builder.Register<ResourceAddresses>(Lifetime.Singleton);
            new CommonResourcesInstaller().Install(builder);
            return builder.Build().Resolve<ResourceAddresses>();
        }

        private sealed class Resources : IResourceService
        {
            private readonly ResourceAddresses _addresses = Addresses();
            private readonly bool _keep;

            public Resources(bool keep)
            {
                _keep = keep;
            }

            public async UniTask<IResource<T>> InstantiateAsync<T>(string key, Transform parent, CancellationToken ct)
            {
                var instance = await Addressables.InstantiateAsync(_addresses.Resolve(key), parent).ToUniTask(cancellationToken: ct);
                return new Instance<T>(instance, _keep);
            }

            public UniTask<IResource<T>> LoadAssetAsync<T>(string key, CancellationToken ct) =>
                throw new NotSupportedException();

            public UniTask<IResource<T>> LoadSceneAsync<T>(string key, CancellationToken ct) =>
                throw new NotSupportedException();
        }

        private sealed class Instance<T> : IResource<T>
        {
            private readonly GameObject _instance;

            private readonly bool _keep;

            public Instance(GameObject instance, bool keep)
            {
                _keep = keep;
                _instance = instance;
                Value = instance.GetComponent<T>();
            }

            public T Value { get; }

            public void Dispose()
            {
                if (_instance != null && !_keep)
                {
                    Addressables.ReleaseInstance(_instance);
                }
            }
        }

        private sealed class FakeSettings : ISettings
        {
            public readonly HashSet<SettingId> Disabled = new();

            public bool IsEnabled(SettingId id) => !Disabled.Contains(id);

            public void SetEnabled(SettingId id, bool enabled)
            {
                if (enabled)
                {
                    Disabled.Remove(id);
                }
                else
                {
                    Disabled.Add(id);
                }
            }
        }
    }
}
