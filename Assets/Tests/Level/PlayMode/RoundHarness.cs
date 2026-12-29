using System.Globalization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using NUnit.Framework;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;
using TreasureHunt.Wallet;
using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;
using VContainer.Internal;
using Object = UnityEngine.Object;

namespace TreasureHunt.Level.Tests.PlayMode
{
    /// <summary>
    /// Runs LevelSceneController in the real level scene with the real prefabs. The config, wallet and settings are
    /// fakes, and the winning chest is chosen by the test.
    /// </summary>
    internal sealed class RoundHarness
    {
        public const float MaxChestScale = 1.25f;

        private readonly CancellationTokenSource _cancellation = new();
        private IResource<SceneRootView> _scene;
        private IObjectResolver _scope;

        public RoundModel Model { get; private set; }
        public LevelView View { get; private set; }
        public SceneRootView Scene => _scene.Value;
        public FakeWallet Wallet { get; } = new();
        public void Play(CommandChain chain) => _scope.Resolve<RoundScreen>().Chains.Writer.TryWrite(chain);
        public LevelResult? Result { get; private set; }
        /// <summary>"Started OpenChestCommand", "Skipped SpendAttemptCommand" and so on.</summary>
        public List<string> Messages { get; } = new();
        public List<int> CancelledChests { get; } = new();

        public static async UniTask<RoundHarness> StartAsync(float openingSeconds, int chests = 3, int attempts = 2,
            int winningChest = 2, bool homeAfterWin = false)
        {
            var harness = new RoundHarness();
            await harness.RunAsync(openingSeconds, chests, attempts, winningChest, homeAfterWin);
            return harness;
        }

        private async UniTask RunAsync(float openingSeconds, int chests, int attempts, int winningChest,
            bool homeAfterWin)
        {
            var level = new LevelData(chests, attempts);
            var state = new RoundState(Enumerable.Repeat(ChestState.Closed, chests).ToArray(), attempts, winningChest,
                RoundPhase.Playing);
            Model = new RoundModel();

            var builder = new ContainerBuilder();
            new ResourceLoadingInstaller().Install(builder);
            new LevelResourcesInstaller().Install(builder);
            new CommonResourcesInstaller().Install(builder);
            builder.RegisterMessagePipe();
            var root = builder.Build();
            _scene = await root.Resolve<IResourceService>()
                .LoadSceneAsync<SceneRootView>(LevelResources.LevelScene, _cancellation.Token);

            _scope = root.CreateScope(scope =>
            {
                scope.RegisterInstance(_scene.Value);
                scope.RegisterInstance(Model);
                scope.RegisterInstance(Config<LevelRewardConfig>("{\"_rewards\":[{\"CurrencyId\":\"coins\",\"MinAmount\":10,\"MaxAmount\":10}]}"));
                scope.RegisterInstance<IWallet>(Wallet);
                scope.RegisterInstance<ISettings>(new FakeSettings());
                scope.RegisterInstance<IConfigService>(new FakeConfig(Opening(openingSeconds)));
                scope.RegisterInstance(Config<RewardFlightConfig>("{\"_seconds\":0.6,\"_arc\":1.5,\"_iconSize\":100}"));
                scope.RegisterInstance(Config<ChestRevealConfig>("{\"_seconds\":0.3}"));
                scope.RegisterInstance(Config<ChestLayoutConfig>("{\"_cellSize\":{\"x\":1.8,\"y\":2},\"_maxScale\":1.25}"));
                scope.RegisterInstance(Config<SettingsPopupConfig>("{\"_animationSeconds\":0.15,\"_hiddenScale\":0.85}"));
                new LevelScreenInstaller().Install(scope);
            });

            var started = _scope.Resolve<ISubscriber<VisualCommandStartedMessage>>();
            started.Subscribe(message => Messages.Add($"Started {message.Command.GetType().Name}"));
            var finished = _scope.Resolve<ISubscriber<VisualCommandFinishedMessage>>();
            finished.Subscribe(message => Messages.Add($"{message.Outcome} {message.Command.GetType().Name}"));

            var cancelled = _scope.Resolve<ISubscriber<ChestOpeningCancelledMessage>>();
            cancelled.Subscribe(message => CancelledChests.Add(message.Chest));

            var host = new Host(new Factory(_scope), new LevelSceneArgs(level, 4, homeAfterWin, 1),
                result => Result = result);
            host.LaunchTree(_cancellation.Token);

            await WaitAsync(() =>
            {
                View = Object.FindAnyObjectByType<LevelView>();
                return View != null && View.Chests != null;
            }, "No round screen");
            await UniTask.DelayFrame(2);
            Model.Start(state, new System.Random(1));
        }

        public async UniTask StopAsync()
        {
            // Only the scene of this harness: AppFlowTests leaves its own scenes loaded.
            var scene = _scene?.Value;
            _cancellation.Cancel();
            _scope?.Dispose();
            _scene?.Dispose();
            Time.timeScale = 1f;
            await WaitAsync(() => scene == null, "The level scene stays loaded");
        }

        /// <summary>A failure instead of a run that never ends.</summary>
        private static async UniTask WaitAsync(Func<bool> condition, string failure)
        {
            var deadline = Time.realtimeSinceStartup + 10f;
            while (!condition())
            {
                Assert.Less(Time.realtimeSinceStartup, deadline, failure);
                await UniTask.Yield();
            }
        }

        /// <summary>Fits the chests again: the game does it once, when the round screen starts.</summary>
        public void FitChests() => new LayoutHost(new Factory(_scope), View).LaunchTree(_cancellation.Token);

        public void Tap(int chest) => ExecuteEvents.Execute(View.Chests[chest].gameObject,
            new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);

        public bool IsIn(int chest, string animatorState) =>
            View.Chests[chest].Animator.GetCurrentAnimatorStateInfo(0).IsName(animatorState);

        public float Progress(int chest) =>
            View.Chests[chest].Animator.GetCurrentAnimatorStateInfo(0).normalizedTime;

        private sealed class LayoutHost : RootController
        {
            private readonly LevelView _view;

            public LayoutHost(IControllerFactory factory, LevelView view) : base(factory)
            {
                _view = view;
            }

            protected override void OnStart()
            {
                base.OnStart();
                Execute<ChestLayoutController, LevelView>(_view);
            }
        }

        private sealed class Host : RootController
        {
            private readonly LevelSceneArgs _args;
            private readonly Action<LevelResult> _completed;

            public Host(IControllerFactory factory, LevelSceneArgs args, Action<LevelResult> completed) : base(factory)
            {
                _args = args;
                _completed = completed;
            }

            protected override void OnStart()
            {
                base.OnStart();
                RunAsync().Forget();
            }

            private async UniTask RunAsync()
            {
                _completed(await ExecuteAndWaitResultAsync<LevelSceneController, LevelSceneArgs, LevelResult>(_args,
                    CancellationToken));
            }
        }

        /// <summary>The same as the factory of App, which no test assembly can reference.</summary>
        private sealed class Factory : IControllerFactory, IInjectParameter
        {
            private readonly IObjectResolver _resolver;

            public Factory(IObjectResolver resolver)
            {
                _resolver = resolver;
            }

            public IController Create<T>() where T : class, IController =>
                (IController)InjectorCache.GetOrBuild(typeof(T))
                    .CreateInstance(_resolver, new IInjectParameter[] { this });

            public bool Match(Type parameterType, string parameterName) => parameterType == typeof(IControllerFactory);

            public object GetValue(IObjectResolver resolver) => this;
        }

        internal sealed class FakeWallet : IWallet
        {
            private readonly Dictionary<string, long> _balances = new();

            public int Adds { get; private set; }

            public UniTask InitializeAsync(CancellationToken ct) => UniTask.CompletedTask;

            public long GetBalance(Currency currency) => _balances.GetValueOrDefault(currency.Id);

            public void Add(Currency currency, long amount)
            {
                Adds++;
                _balances[currency.Id] = GetBalance(currency) + amount;
            }

            public bool TrySpend(Currency currency, long amount) => throw new NotSupportedException();
        }

        private sealed class FakeSettings : ISettings
        {
            public bool IsEnabled(SettingId id) => true;

            public void SetEnabled(SettingId id, bool enabled)
            {
            }
        }

        private static TConfig Config<TConfig>(string json) where TConfig : ScriptableObject
        {
            var config = ScriptableObject.CreateInstance<TConfig>();
            JsonUtility.FromJsonOverwrite(json, config);
            return config;
        }

        private static ChestOpeningConfig Opening(float seconds)
        {
            var config = ScriptableObject.CreateInstance<ChestOpeningConfig>();
            JsonUtility.FromJsonOverwrite($"{{\"_openingSeconds\":{seconds.ToString(CultureInfo.InvariantCulture)}}}",
                config);
            return config;
        }

        private sealed class FakeConfig : IConfigService
        {
            private readonly ChestOpeningConfig _opening;

            public FakeConfig(ChestOpeningConfig opening)
            {
                _opening = opening;
            }

            public UniTask<TConfig> LoadAsync<TConfig>(CancellationToken ct) where TConfig : ScriptableObject =>
                UniTask.FromResult((TConfig)(ScriptableObject)_opening);

            public UniTask PreloadAsync(CancellationToken ct) => UniTask.CompletedTask;
        }
    }
}
