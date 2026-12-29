using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using NUnit.Framework;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Config;
using TreasureHunt.Level;
using TreasureHunt.ResourceLoading;
using TreasureHunt.Wallet;
using UnityEngine;
using UnityEngine.TestTools;
using VContainer;
using VContainer.Internal;

namespace TreasureHunt.Feedback.Tests.PlayMode
{
    /// <summary>The real prefab, config and clips; the speaker and the motor are recorded instead.</summary>
    public sealed class FeedbackControllerTests
    {
        private readonly FakeSettings _settings = new();
        private readonly FakeOutput _output = new();
        private readonly FakeHaptics _haptics = new();
        private CancellationTokenSource _stop;
        private IObjectResolver _inner;
        private IObjectResolver _resolver;
        private TrackingResources _resources;

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            _stop.Cancel();
            _stop.Dispose();
            _resolver.Dispose();
            _inner.Dispose();
            // The released instance is destroyed at the end of the frame: the next test must not find it.
            yield return null;
        }

        [SetUp]
        public void SetUp()
        {
            _settings.Reset();
            _output.Played.Clear();
            _haptics.Vibrations.Clear();
        }

        [UnityTest]
        public IEnumerator Music_LoopsFromTheStart()
        {
            yield return Launch();

            CollectionAssert.Contains(_output.Played, "MusicLoop");
            Assert.IsTrue(View().Music.loop);
            Assert.IsFalse(View().Music.mute);
        }

        [UnityTest]
        public IEnumerator EveryEvent_PlaysItsSound()
        {
            yield return Launch();

            AssertSound("ButtonClick", () => Publish(new ButtonClickedMessage()));
            AssertSound("ChestOpen", () => Started(new OpenChestCommand(0)));
            AssertSound("ChestOpenCancel", () => Publish(new ChestOpeningCancelledMessage()));
            AssertSound("CoinReward", () => Finished(Reward(), VisualOutcome.Completed));
            AssertSound("Win", () => Started(new FinishRoundCommand(RoundPhase.Won)));
            AssertSound("Loss", () => Started(new FinishRoundCommand(RoundPhase.Lost)));
        }

        [UnityTest]
        public IEnumerator CancelledReward_IsSilent()
        {
            yield return Launch();
            _output.Played.Clear();

            Finished(Reward(), VisualOutcome.Cancelled);

            CollectionAssert.IsEmpty(_output.Played);
        }

        [UnityTest]
        public IEnumerator ChestsAndResults_Vibrate()
        {
            yield return Launch();

            Started(new OpenChestCommand(0));
            Started(new FinishRoundCommand(RoundPhase.Lost));

            CollectionAssert.AreEqual(new[] { 30, 120 }, _haptics.Vibrations);
        }

        [UnityTest]
        public IEnumerator SoundToggle_MutesSoundsOnly()
        {
            yield return Launch();

            _settings.SetEnabled(SettingId.Sound, false);

            Assert.IsTrue(Sounds().All(source => source.mute));
            Assert.IsFalse(View().Music.mute);
            Started(new OpenChestCommand(0));
            Assert.AreEqual(1, _haptics.Vibrations.Count);

            _settings.SetEnabled(SettingId.Sound, true);
            Assert.IsFalse(Sounds().Any(source => source.mute));
        }

        [UnityTest]
        public IEnumerator MusicToggle_MutesMusicOnly()
        {
            yield return Launch();

            _settings.SetEnabled(SettingId.Music, false);

            Assert.IsTrue(View().Music.mute);
            Assert.IsFalse(Sounds().Any(source => source.mute));
            _settings.SetEnabled(SettingId.Music, true);
            Assert.IsFalse(View().Music.mute);
        }

        [UnityTest]
        public IEnumerator HapticsToggle_StopsVibrationOnly()
        {
            yield return Launch();

            _settings.SetEnabled(SettingId.Haptics, false);
            Started(new OpenChestCommand(0));

            CollectionAssert.IsEmpty(_haptics.Vibrations);
            CollectionAssert.Contains(_output.Played, "ChestOpen");
            Assert.IsFalse(View().Music.mute);
        }

        [UnityTest]
        public IEnumerator SavedToggles_AreAppliedAtStart()
        {
            _settings.SetEnabled(SettingId.Sound, false);
            _settings.SetEnabled(SettingId.Music, false);

            yield return Launch();

            Assert.IsTrue(View().Music.mute);
            Assert.IsTrue(Sounds().All(source => source.mute));
        }

        [UnityTest]
        public IEnumerator Stopped_LeavesNoSubscriptionAndNoResource()
        {
            yield return Launch();
            _output.Played.Clear();

            _stop.Cancel();
            yield return null;
            Publish(new ButtonClickedMessage());
            Publish(new ChestOpeningCancelledMessage());
            Started(new FinishRoundCommand(RoundPhase.Won));
            Finished(Reward(), VisualOutcome.Completed);
            _settings.SetEnabled(SettingId.Sound, false);

            CollectionAssert.IsEmpty(_output.Played);
            CollectionAssert.IsEmpty(_haptics.Vibrations);
            Assert.AreEqual(0, _resources.Alive);
        }

        private IEnumerator Launch()
        {
            var inner = new ContainerBuilder();
            new ResourceLoadingInstaller().Install(inner);
            new ConfigInstaller().Install(inner);
            new FeedbackInstaller().Install(inner);
            _inner = inner.Build();
            _resources = new TrackingResources(_inner.Resolve<IResourceService>());

            var builder = new ContainerBuilder();
            // Not FeedbackInstaller: its outputs would win over the fakes below.
            new ConfigInstaller().Install(builder);
            builder.BindConfig<FeedbackConfig>("Assets/_Project/Feedback/Content/Configs/Feedback.asset");
            builder.RegisterMessagePipe();
            builder.RegisterInstance<IResourceService>(_resources);
            builder.RegisterInstance<ISettings>(_settings);
            builder.RegisterInstance<IAudioOutput>(_output);
            builder.RegisterInstance<IHaptics>(_haptics);
            _resolver = builder.Build();
            _settings.Changed = _resolver.Resolve<IPublisher<SettingChangedMessage>>();

            _stop = new CancellationTokenSource();
            new Host(new Factory(_resolver)).LaunchTree(_stop.Token);

            // Music and six sounds, then the subscriptions of the sounds in the same frame.
            var deadline = Time.realtimeSinceStartup + 10f;
            while (View() == null || View().Music.clip == null || Sounds().Any(source => source.clip == null))
            {
                Assert.Less(Time.realtimeSinceStartup, deadline, "Feedback did not load");
                yield return null;
            }

            yield return null;
        }

        /// <summary>The view of this test: the app of an earlier test may still have its own.</summary>
        private FeedbackView View() => _resources.View;

        private AudioSource[] Sounds()
        {
            var view = View();
            return new[]
            {
                view.ButtonClick, view.ChestOpen, view.ChestOpenCancel, view.CoinReward, view.Win, view.Loss
            };
        }

        private void AssertSound(string clip, Action happens)
        {
            _output.Played.Clear();
            happens();
            CollectionAssert.AreEqual(new[] { clip }, _output.Played);
        }

        private void Publish<TMessage>(TMessage message) =>
            _resolver.Resolve<IPublisher<TMessage>>().Publish(message);

        private void Started(ICommand command) => Publish(new VisualCommandStartedMessage { Command = command });

        private void Finished(ICommand command, VisualOutcome outcome) =>
            Publish(new VisualCommandFinishedMessage { Command = command, Outcome = outcome });

        private static GrantRewardCommand Reward() =>
            new(new Reward(new Currency("coins", "currency.coins", "Coins"), 1));

        private sealed class FakeSettings : ISettings
        {
            private readonly HashSet<SettingId> _disabled = new();

            public IPublisher<SettingChangedMessage> Changed { get; set; }

            public void Reset()
            {
                _disabled.Clear();
                Changed = null;
            }

            public bool IsEnabled(SettingId id) => !_disabled.Contains(id);

            public void SetEnabled(SettingId id, bool enabled)
            {
                if (enabled)
                {
                    _disabled.Remove(id);
                }
                else
                {
                    _disabled.Add(id);
                }

                Changed?.Publish(new SettingChangedMessage { Id = id, Enabled = enabled });
            }
        }

        private sealed class FakeOutput : IAudioOutput
        {
            public List<string> Played { get; } = new();

            public void Play(AudioSource source) => Played.Add(source.clip.name);
        }

        private sealed class FakeHaptics : IHaptics
        {
            public List<int> Vibrations { get; } = new();

            public void Vibrate(int milliseconds) => Vibrations.Add(milliseconds);
        }

        private sealed class TrackingResources : IResourceService
        {
            private readonly IResourceService _inner;

            public TrackingResources(IResourceService inner) => _inner = inner;

            public int Alive { get; private set; }

            public FeedbackView View { get; private set; }

            public async UniTask<IResource<T>> LoadAssetAsync<T>(string key, CancellationToken ct) =>
                // Configs belong to the config provider and live as long as the app.
                key.EndsWith(".asset")
                    ? await _inner.LoadAssetAsync<T>(key, ct)
                    : Track(await _inner.LoadAssetAsync<T>(key, ct));

            public async UniTask<IResource<T>> InstantiateAsync<T>(string key, Transform parent, CancellationToken ct)
            {
                var instance = await _inner.InstantiateAsync<T>(key, parent, ct);
                View = instance.Value as FeedbackView;
                return Track(instance);
            }

            public UniTask<IResource<T>> LoadSceneAsync<T>(string key, CancellationToken ct) =>
                throw new NotSupportedException();

            private IResource<T> Track<T>(IResource<T> resource)
            {
                Alive++;
                return new Tracked<T>(resource, () => Alive--);
            }

            private sealed class Tracked<T> : IResource<T>
            {
                private readonly IResource<T> _resource;
                private readonly Action _released;

                public Tracked(IResource<T> resource, Action released)
                {
                    _resource = resource;
                    _released = released;
                }

                public T Value => _resource.Value;

                public void Dispose()
                {
                    _resource.Dispose();
                    _released();
                }
            }
        }

        private sealed class Host : RootController
        {
            public Host(IControllerFactory factory) : base(factory)
            {
            }

            protected override void OnStart()
            {
                base.OnStart();
                Execute<FeedbackController>();
            }
        }

        private sealed class Factory : IControllerFactory, IInjectParameter
        {
            private readonly IObjectResolver _resolver;

            public Factory(IObjectResolver resolver) => _resolver = resolver;

            public IController Create<T>() where T : class, IController =>
                (IController)InjectorCache.GetOrBuild(typeof(T))
                    .CreateInstance(_resolver, new IInjectParameter[] { this });

            public bool Match(Type parameterType, string parameterName) => parameterType == typeof(IControllerFactory);

            public object GetValue(IObjectResolver resolver) => this;
        }
    }
}
