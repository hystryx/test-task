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
using UnityEditor;
using UnityEngine.UI;
using VContainer;
using VContainer.Internal;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace TreasureHunt.Level.Tests
{
    /// <summary>
    /// The rules of a round, through the input controller: a tap on a chest, an opening that takes no time, and the
    /// commands as the visual controllers receive them.
    /// </summary>
    public sealed class LevelInputControllerTests
    {
        private const int Winner = 2;

        private readonly List<GameObject> _objects = new();
        private readonly List<Played> _played = new();
        private RecordingWallet _wallet;
        private string _rewardCurrency;
        private RoundModel _model;
        private LevelView _view;
        private IObjectResolver _resolver;
        private CancellationTokenSource _stop;
        private Host _host;

        [SetUp]
        public void SetUp()
        {
            _rewardCurrency = "gems";
            Start(2);
        }

        [TearDown]
        public void TearDown() => Stop();

        [Test]
        public void Miss_OpensAnEmptyChestAndSpends()
        {
            var played = Open(0);

            AssertCommands(played, typeof(OpenChestCommand), typeof(SpendAttemptCommand));
            AssertState(_model.Current, 1, RoundPhase.Playing, ChestState.Opened, ChestState.Closed, ChestState.Closed);
            AssertRewards(played);
        }

        [Test]
        public void MissOnTheLastAttempt_Loses()
        {
            Open(0);
            var played = Open(1);

            AssertCommands(played, typeof(OpenChestCommand), typeof(SpendAttemptCommand), typeof(FinishRoundCommand));
            AssertState(_model.Current, 0, RoundPhase.Lost, ChestState.Opened, ChestState.Opened, ChestState.Closed);
        }

        [Test]
        public void Win_GrantsTheLevelReward()
        {
            var played = Open(Winner);

            AssertCommands(played, typeof(OpenChestCommand), typeof(SpendAttemptCommand), typeof(GrantRewardCommand),
                typeof(FinishRoundCommand));
            AssertState(_model.Current, 1, RoundPhase.Won, ChestState.Closed, ChestState.Closed, ChestState.Winning);
            AssertRewards(played, ("gems", 1));
        }

        [TestCase("coins")]
        [TestCase("gems")]
        public void WinningChest_HoldsExactlyWhatTheWalletGets(string currencyId)
        {
            Stop();
            _rewardCurrency = currencyId;
            Start(2);

            var played = Open(Winner);

            var content = ((OpenChestCommand)played[0].Command).Content.Value;
            Assert.AreEqual(currencyId, content.Currency.Id);
            AssertRewards(played, (content.Currency.Id, content.Amount));
        }

        [Test]
        public void WinOnTheLastAttempt_Wins()
        {
            Open(0);
            var played = Open(Winner);

            AssertCommands(played, typeof(OpenChestCommand), typeof(SpendAttemptCommand), typeof(GrantRewardCommand),
                typeof(FinishRoundCommand));
            AssertState(_model.Current, 0, RoundPhase.Won, ChestState.Opened, ChestState.Closed, ChestState.Winning);
        }

        [Test]
        public void OpenChest_DoesNotFit()
        {
            Open(0);
            AssertDoesNotFit(0);
        }

        [Test]
        public void FinishedRound_DoesNotFit()
        {
            Open(Winner);
            AssertDoesNotFit(0);
        }

        [TestCase(-1)]
        [TestCase(3)]
        public void IndexOutOfRange_DoesNotFit(int index) => AssertDoesNotFit(index);

        [Test]
        public void Chain_HasTheStatesAroundEveryCommandAndKeepsSnapshots()
        {
            var initial = _model.Current;

            var played = Open(Winner);

            Assert.AreSame(initial, played[0].States.Initial);
            AssertState(initial, 2, RoundPhase.Playing, ChestState.Closed, ChestState.Closed, ChestState.Closed);
            var previous = initial;
            foreach (var applied in played)
            {
                Assert.AreSame(previous, applied.States.Before);
                previous = applied.States.After;
            }

            Assert.AreSame(previous, _model.Current);
            AssertState(played[0].States.After, 2, RoundPhase.Playing, ChestState.Closed, ChestState.Closed,
                ChestState.Winning);
            AssertState(played[1].States.After, 1, RoundPhase.Playing, ChestState.Closed, ChestState.Closed,
                ChestState.Winning);
            Assert.AreSame(played[2].States.Before, played[2].States.After);
            Assert.AreEqual(RoundPhase.Playing, played[3].States.Before.Phase);
            Assert.AreEqual(RoundPhase.Won, played[3].States.After.Phase);
        }

        [Test]
        public void Reward_CoversTheWholeRange()
        {
            Stop();
            Start(2, new FixedRandom(1, 0.999999));

            var played = Open(Winner);

            AssertRewards(played, ("gems", 3));
        }

        [Test]
        public void InitialState_IsClosedWithARandomWinner()
        {
            var state = LevelSceneController.CreateState(new LevelData(3, 2), new FixedRandom(1, 0));

            Assert.AreEqual(1, state.WinningChest);
            AssertState(state, 2, RoundPhase.Playing, ChestState.Closed, ChestState.Closed, ChestState.Closed);
        }

        [Test]
        public void SameSeedAndChests_GiveTheSameWinnerAndRewards()
        {
            var level = new LevelData(5, 5);

            var first = PlayEveryChest(level, 123456);
            var second = PlayEveryChest(level, 123456);

            Assert.AreEqual(first.winner, second.winner);
            CollectionAssert.IsNotEmpty(first.rewards);
            CollectionAssert.AreEqual(first.rewards, second.rewards);
        }

        private (int winner, (string, long)[] rewards) PlayEveryChest(LevelData level, int seed)
        {
            Stop();
            _played.Clear();
            var random = new Random(seed);
            Launch(Model(LevelSceneController.CreateState(level, random), random), level);
            var winner = _model.Current.WinningChest;
            for (var i = 0; i < level.Chests; i++)
            {
                Tap(i);
            }

            return (winner, _wallet.Added.ToArray());
        }

        /// <summary>By default the first definition with its smallest amount is rolled.</summary>
        private void Start(int attempts, Random random = null)
        {
            var level = new LevelData(3, attempts);
            var state = new RoundState(new ChestState[3], attempts, Winner, RoundPhase.Playing);
            Launch(Model(state, random ?? new FixedRandom(0, 0)), level);
        }

        private static RoundModel Model(RoundState state, Random random)
        {
            var model = new RoundModel();
            model.Start(state, random);
            return model;
        }

        private void Launch(RoundModel model, LevelData level)
        {
            _model = model;
            _wallet = new RecordingWallet();
            _view = Create<LevelView>();
            _view.Chests = Enumerable.Range(0, level.Chests).Select(_ => CreateChest()).ToArray();

            var map = new VisualCommandMap();
            map.Bind<OpenChestCommand, Record<OpenChestCommand>>();
            map.Bind<SpendAttemptCommand, Record<SpendAttemptCommand>>();
            map.Bind<GrantRewardCommand, Record<GrantRewardCommand>>();
            map.Bind<FinishRoundCommand, Record<FinishRoundCommand>>();

            var builder = new ContainerBuilder();
            builder.RegisterMessagePipe();
            builder.RegisterInstance(model);
            builder.RegisterInstance(Config<LevelRewardConfig>(
                "{\"_rewards\":[{\"CurrencyId\":\"" + _rewardCurrency + "\",\"MinAmount\":1,\"MaxAmount\":3}]}"));
            builder.RegisterInstance<IWallet>(_wallet);
            builder.RegisterInstance<IConfigService>(new NoOpeningTime());
            builder.RegisterInstance(map);
            builder.RegisterInstance(_played);
            // The opening takes no time, so it never gets to the chest or to the effect.
            builder.RegisterInstance<IResourceService>(new NoResources());
            builder.RegisterInstance(Create<SceneRootView>());
            builder.RegisterInstance(new RoundScreen());
            builder.Register<EffectService>(Lifetime.Singleton);
            _resolver = builder.Build();

            _stop = new CancellationTokenSource();
            _host = new Host(new Factory(_resolver), _view);
            _host.LaunchTree(_stop.Token);
        }

        private void Stop()
        {
            _stop?.Cancel();
            _stop?.Dispose();
            _stop = null;
            _resolver?.Dispose();
            foreach (var created in _objects)
            {
                Object.DestroyImmediate(created);
            }

            _objects.Clear();
        }

        private T Create<T>() where T : Component
        {
            var created = new GameObject(typeof(T).Name);
            _objects.Add(created);
            return created.AddComponent<T>();
        }

        private ChestView CreateChest()
        {
            var chest = Create<ChestView>();
            var fields = new SerializedObject(chest);
            fields.FindProperty("_button").objectReferenceValue = chest.gameObject.AddComponent<Button>();
            fields.ApplyModifiedPropertiesWithoutUndo();
            return chest;
        }

        private void Tap(int chest) => _view.Chests[chest].Button.onClick.Invoke();

        /// <summary>The commands of this opening, as the visuals got them.</summary>
        private Played[] Open(int chest)
        {
            var before = _played.Count;
            _host.Input.OpenChestAsync(chest).Forget();
            return _played.Skip(before).ToArray();
        }

        private void AssertDoesNotFit(int index)
        {
            var before = _model.Current;
            var added = _wallet.Added.Count;

            var played = Open(index);

            Assert.IsEmpty(played);
            Assert.AreSame(before, _model.Current);
            Assert.AreEqual(added, _wallet.Added.Count);
        }

        private static void AssertCommands(Played[] played, params Type[] types) =>
            CollectionAssert.AreEqual(types, played.Select(applied => applied.Command.GetType()).ToArray());

        private static void AssertState(RoundState state, int attempts, RoundPhase phase, params ChestState[] chests)
        {
            Assert.AreEqual(attempts, state.AttemptsLeft);
            Assert.AreEqual(phase, state.Phase);
            CollectionAssert.AreEqual(chests, state.Chests);
        }

        private void AssertRewards(Played[] played, params (string, long)[] expected)
        {
            var granted = played.Select(applied => applied.Command).OfType<GrantRewardCommand>()
                .Select(command => (command.Reward.Currency.Id, command.Reward.Amount)).ToArray();

            CollectionAssert.AreEqual(expected, granted);
            CollectionAssert.AreEqual(expected, _wallet.Added);
        }

        private static TConfig Config<TConfig>(string json) where TConfig : ScriptableObject
        {
            var config = ScriptableObject.CreateInstance<TConfig>();
            JsonUtility.FromJsonOverwrite(json, config);
            return config;
        }

        private readonly struct Played
        {
            public Played(ICommand command, VisualStates states)
            {
                Command = command;
                States = states;
            }

            public ICommand Command { get; }
            public VisualStates States { get; }
        }

        private sealed class Record<TCommand> : VisualCommandController<TCommand> where TCommand : ICommand
        {
            private readonly List<Played> _played;

            public Record(IControllerFactory controllerFactory, List<Played> played) : base(controllerFactory)
            {
                _played = played;
            }

            protected override UniTask OnFlowAsync(CancellationToken ct)
            {
                NotifyStarted();
                _played.Add(new Played(Command, States));
                Complete(VisualOutcome.Completed);
                return UniTask.CompletedTask;
            }
        }

        private sealed class Host : RootController
        {
            private readonly LevelView _view;

            private readonly Factory _factory;

            public Host(Factory factory, LevelView view) : base(factory)
            {
                _factory = factory;
                _view = view;
            }

            public LevelInputController Input { get; private set; }

            protected override void OnStart()
            {
                base.OnStart();
                Execute<VisualPlaybackController>();
                Execute<LevelInputController, LevelView>(_view);
                Input = _factory.Input;
            }
        }

        private sealed class Factory : IControllerFactory, IInjectParameter
        {
            private readonly IObjectResolver _resolver;

            public Factory(IObjectResolver resolver)
            {
                _resolver = resolver;
            }

            public LevelInputController Input { get; private set; }

            public IController Create<T>() where T : class, IController
            {
                var controller = (IController)InjectorCache.GetOrBuild(typeof(T))
                    .CreateInstance(_resolver, new IInjectParameter[] { this });
                if (controller is LevelInputController input)
                {
                    Input = input;
                }

                return controller;
            }

            public bool Match(Type parameterType, string parameterName) => parameterType == typeof(IControllerFactory);

            public object GetValue(IObjectResolver resolver) => this;
        }

        private sealed class FixedRandom : Random
        {
            private readonly int _index;
            private readonly double _sample;

            public FixedRandom(int index, double sample)
            {
                _index = index;
                _sample = sample;
            }

            public override int Next(int maxValue) => Math.Min(_index, maxValue - 1);

            public override double NextDouble() => _sample;
        }

        private sealed class NoOpeningTime : IConfigService
        {
            public UniTask<TConfig> LoadAsync<TConfig>(CancellationToken ct) where TConfig : ScriptableObject =>
                UniTask.FromResult(ScriptableObject.CreateInstance<TConfig>());

            public UniTask PreloadAsync(CancellationToken ct) => UniTask.CompletedTask;
        }

        private sealed class NoResources : IResourceService
        {
            public UniTask<IResource<T>> LoadAssetAsync<T>(string key, CancellationToken ct) =>
                throw new NotSupportedException();

            public UniTask<IResource<T>> InstantiateAsync<T>(string key, Transform parent, CancellationToken ct) =>
                throw new NotSupportedException();

            public UniTask<IResource<T>> LoadSceneAsync<T>(string key, CancellationToken ct) =>
                throw new NotSupportedException();
        }

        private sealed class RecordingWallet : IWallet
        {
            public List<(string, long)> Added { get; } = new();

            public UniTask InitializeAsync(CancellationToken ct) => UniTask.CompletedTask;

            public long GetBalance(Currency currency) => 0;

            public void Add(Currency currency, long amount) => Added.Add((currency.Id, amount));

            public bool TrySpend(Currency currency, long amount) => false;
        }
    }
}
