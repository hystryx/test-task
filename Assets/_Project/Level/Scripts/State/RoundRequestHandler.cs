using System;
using System.Collections.Generic;
using TreasureHunt.Wallet;

namespace TreasureHunt.Level
{
    /// <summary>Turns a request into commands. The rewards are rolled here and go to the wallet at once.</summary>
    public sealed class RoundRequestHandler
    {
        private readonly RoundModel _model;
        private readonly IWallet _wallet;
        private readonly LevelData _level;
        private readonly LevelRewardConfig _levelReward;
        private readonly Random _random;

        public RoundRequestHandler(RoundModel model, IWallet wallet, LevelData level, LevelRewardConfig levelReward,
            Random random)
        {
            _model = model;
            _wallet = wallet;
            _level = level;
            _levelReward = levelReward;
            _random = random;
        }

        /// <summary>A request that does not fit the state changes nothing and gives an empty chain.</summary>
        public RoundChain Handle(OpenChestRequest request)
        {
            var state = _model.Current;
            var index = request.ChestIndex;
            if (state.Phase != RoundPhase.Playing || index < 0 || index >= state.Chests.Count
                || state.Chests[index] != ChestState.Closed)
            {
                return _model.Apply(Array.Empty<IRoundCommand>());
            }

            var commands = new List<IRoundCommand>
            {
                new OpenChestCommand(index),
                new SpendAttemptCommand(),
                Grant(_level.ChestRewards)
            };

            if (index == state.WinningChest)
            {
                commands.Add(Grant(_levelReward.Rewards));
                commands.Add(new FinishRoundCommand(RoundPhase.Won));
            }
            else if (state.AttemptsLeft <= 1)
            {
                commands.Add(new FinishRoundCommand(RoundPhase.Lost));
            }

            return _model.Apply(commands);
        }

        private GrantRewardCommand Grant(IReadOnlyList<RewardDefinition> definitions)
        {
            var definition = definitions[_random.Next(definitions.Count)];
            var range = definition.MaxAmount - definition.MinAmount + 1;
            var amount = definition.MinAmount + (long)(_random.NextDouble() * range);
            _wallet.Add(definition.CurrencyId, amount);
            return new GrantRewardCommand(new Reward(definition.CurrencyId, amount));
        }
    }
}
