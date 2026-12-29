using UnityEngine;
using Random = System.Random;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TreasureHunt.Wallet;

namespace TreasureHunt.Level.Tests
{
    public sealed class RoundRequestHandlerTests
    {
        private const int Winner = 2;

        private RecordingWallet _wallet;
        private RoundModel _model;
        private RoundRequestHandler _handler;

        [SetUp]
        public void SetUp() => Start(2);

        [Test]
        public void Miss_OpensSpendsAndGrantsTheChestReward()
        {
            var chain = Open(0);

            AssertCommands(chain, typeof(OpenChestCommand), typeof(SpendAttemptCommand), typeof(GrantRewardCommand));
            AssertState(_model.Current, 1, RoundPhase.Playing, ChestState.Opened, ChestState.Closed, ChestState.Closed);
            AssertRewards(chain, ("coins", 5));
        }

        [Test]
        public void MissOnTheLastAttempt_Loses()
        {
            Open(0);
            var chain = Open(1);

            AssertCommands(chain, typeof(OpenChestCommand), typeof(SpendAttemptCommand), typeof(GrantRewardCommand),
                typeof(FinishRoundCommand));
            AssertState(_model.Current, 0, RoundPhase.Lost, ChestState.Opened, ChestState.Opened, ChestState.Closed);
        }

        [Test]
        public void Win_GrantsTheChestAndTheLevelReward()
        {
            var chain = Open(Winner);

            AssertCommands(chain, typeof(OpenChestCommand), typeof(SpendAttemptCommand), typeof(GrantRewardCommand),
                typeof(GrantRewardCommand), typeof(FinishRoundCommand));
            AssertState(_model.Current, 1, RoundPhase.Won, ChestState.Closed, ChestState.Closed, ChestState.Winning);
            AssertRewards(chain, ("coins", 5), ("gems", 1));
        }

        [Test]
        public void WinOnTheLastAttempt_Wins()
        {
            Open(0);
            var chain = Open(Winner);

            AssertCommands(chain, typeof(OpenChestCommand), typeof(SpendAttemptCommand), typeof(GrantRewardCommand),
                typeof(GrantRewardCommand), typeof(FinishRoundCommand));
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

            var chain = Open(Winner);

            Assert.AreSame(initial, chain.Initial);
            AssertState(initial, 2, RoundPhase.Playing, ChestState.Closed, ChestState.Closed, ChestState.Closed);
            var previous = initial;
            foreach (var applied in chain.Commands)
            {
                Assert.AreSame(previous, applied.Before);
                previous = applied.After;
            }

            Assert.AreSame(previous, _model.Current);
            AssertState(chain.Commands[0].After, 2, RoundPhase.Playing, ChestState.Closed, ChestState.Closed,
                ChestState.Winning);
            AssertState(chain.Commands[1].After, 1, RoundPhase.Playing, ChestState.Closed, ChestState.Closed,
                ChestState.Winning);
            Assert.AreSame(chain.Commands[2].Before, chain.Commands[2].After);
            Assert.AreSame(chain.Commands[3].Before, chain.Commands[3].After);
            Assert.AreEqual(RoundPhase.Playing, chain.Commands[4].Before.Phase);
            Assert.AreEqual(RoundPhase.Won, chain.Commands[4].After.Phase);
        }

        [Test]
        public void Reward_CoversTheWholeRangeAndAnyDefinition()
        {
            Start(2, new FixedRandom(1, 0.999999));

            var chain = Open(0);

            AssertRewards(chain, ("gems", 3));
        }

        [Test]
        public void InitialState_IsClosedWithARandomWinner()
        {
            var state = RoundStateFactory.Create(new LevelData(3, 2, Array.Empty<RewardDefinition>()),
                new FixedRandom(1, 0));

            Assert.AreEqual(1, state.WinningChest);
            AssertState(state, 2, RoundPhase.Playing, ChestState.Closed, ChestState.Closed, ChestState.Closed);
        }

        /// <summary>By default the first definition with its smallest amount is rolled.</summary>
        private void Start(int attempts, Random random = null)
        {
            var level = new LevelData(3, attempts, new[]
            {
                new RewardDefinition("coins", 5, 10), new RewardDefinition("gems", 2, 3)
            });
            var levelReward = Config<LevelRewardConfig>("{\"_rewards\":[{\"CurrencyId\":\"gems\",\"MinAmount\":1,\"MaxAmount\":3}]}");
            _wallet = new RecordingWallet();
            _model = new RoundModel(new RoundState(new ChestState[3], attempts, Winner, RoundPhase.Playing));
            _handler = new RoundRequestHandler(_model, _wallet, level, levelReward, random ?? new FixedRandom(0, 0));
        }

        private RoundChain Open(int index) => _handler.Handle(new OpenChestRequest(index));

        private void AssertDoesNotFit(int index)
        {
            var before = _model.Current;
            var added = _wallet.Added.Count;

            var chain = Open(index);

            Assert.IsEmpty(chain.Commands);
            Assert.AreSame(before, _model.Current);
            Assert.AreEqual(added, _wallet.Added.Count);
        }

        private static void AssertCommands(RoundChain chain, params Type[] types) =>
            CollectionAssert.AreEqual(types, chain.Commands.Select(applied => applied.Command.GetType()).ToArray());

        private static void AssertState(RoundState state, int attempts, RoundPhase phase, params ChestState[] chests)
        {
            Assert.AreEqual(attempts, state.AttemptsLeft);
            Assert.AreEqual(phase, state.Phase);
            CollectionAssert.AreEqual(chests, state.Chests);
        }

        private void AssertRewards(RoundChain chain, params (string, long)[] expected)
        {
            var granted = chain.Commands.Select(applied => applied.Command).OfType<GrantRewardCommand>()
                .Select(command => (command.Reward.CurrencyId, command.Reward.Amount)).ToArray();

            CollectionAssert.AreEqual(expected, granted);
            CollectionAssert.AreEqual(expected, _wallet.Added);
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

        private sealed class RecordingWallet : IWallet
        {
            public List<(string, long)> Added { get; } = new();

            public UniTask InitializeAsync(CancellationToken ct) => UniTask.CompletedTask;

            public long GetBalance(string currencyId) => 0;

            public void Add(string currencyId, long amount) => Added.Add((currencyId, amount));

            public bool TrySpend(string currencyId, long amount) => false;
        }

        private static TConfig Config<TConfig>(string json) where TConfig : ScriptableObject
        {
            var config = ScriptableObject.CreateInstance<TConfig>();
            JsonUtility.FromJsonOverwrite(json, config);
            return config;
        }
    }
}
