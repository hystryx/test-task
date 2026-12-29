using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Wallet;

namespace TreasureHunt.Level
{
    /// <summary>
    /// A tap starts an opening. A finished opening changes the round: the rewards go to the wallet at once, then the
    /// chain goes to the visuals.
    /// </summary>
    internal sealed class LevelInputController : ControllerBase<LevelView>
    {
        private readonly RoundModel _model;
        private readonly VisualCommandRunner _runner;
        private readonly IWallet _wallet;
        private readonly LevelData _level;
        private readonly LevelRewardConfig _levelReward;
        private Opening _opening;

        public LevelInputController(IControllerFactory controllerFactory, RoundModel model,
            VisualCommandRunner runner, IWallet wallet, LevelData level, LevelRewardConfig levelReward)
            : base(controllerFactory)
        {
            _model = model;
            _runner = runner;
            _wallet = wallet;
            _level = level;
            _levelReward = levelReward;
        }

        protected override void OnStart()
        {
            for (var i = 0; i < Args.Chests.Count; i++)
            {
                var index = i;
                var chest = Args.Chests[i];
                Action clicked = () => OpenChestAsync(index).Forget();
                chest.Clicked += clicked;
                new Subscription(() => chest.Clicked -= clicked).AddDisposables(this);
            }
        }

        protected override void OnStop() => _opening?.Cancel();

        /// <summary>A chest that cannot be opened and the one that is already opening are ignored.</summary>
        internal async UniTask OpenChestAsync(int chest)
        {
            if (!CanOpen(chest) || _opening?.Chest == chest)
            {
                return;
            }

            if (await TryFinishOpeningAsync(chest))
            {
                Open(chest);
            }
        }

        /// <summary>False when the opening was cancelled: by another chest or by leaving.</summary>
        private async UniTask<bool> TryFinishOpeningAsync(int chest)
        {
            // Cancelling is synchronous: the previous chest is closing before the next one starts.
            _opening?.Cancel();
            using var opening = new Opening(chest, CancellationToken);
            _opening = opening;
            try
            {
                await ExecuteAndWaitResultAsync<ChestOpeningController, int>(chest, opening.Token);
                return true;
            }
            catch (OperationCanceledException)
            {
                return false;
            }
            finally
            {
                if (_opening == opening)
                {
                    _opening = null;
                }
            }
        }

        private bool CanOpen(int chest)
        {
            var state = _model.Current;
            return state.Phase == RoundPhase.Playing && chest >= 0 && chest < state.Chests.Count
                   && state.Chests[chest] == ChestState.Closed;
        }

        private void Open(int chest)
        {
            var state = _model.Current;
            var commands = new List<ICommand>
            {
                new OpenChestCommand(chest),
                new SpendAttemptCommand(),
                Grant(_level.ChestRewards)
            };

            if (chest == state.WinningChest)
            {
                commands.Add(Grant(_levelReward.Rewards));
                commands.Add(new FinishRoundCommand(RoundPhase.Won));
            }
            else if (state.AttemptsLeft <= 1)
            {
                commands.Add(new FinishRoundCommand(RoundPhase.Lost));
            }

            _runner.Play(_model.Apply(commands));
        }

        private GrantRewardCommand Grant(IReadOnlyList<RewardDefinition> definitions)
        {
            var definition = definitions[_model.Random.Next(definitions.Count)];
            var range = definition.MaxAmount - definition.MinAmount + 1;
            var amount = definition.MinAmount + (long)(_model.Random.NextDouble() * range);
            _wallet.Add(definition.CurrencyId, amount);
            return new GrantRewardCommand(new Reward(definition.CurrencyId, amount));
        }

        private sealed class Opening : IDisposable
        {
            private readonly CancellationTokenSource _source;

            public Opening(int chest, CancellationToken lifetime)
            {
                Chest = chest;
                _source = CancellationTokenSource.CreateLinkedTokenSource(lifetime);
                Token = _source.Token;
            }

            public int Chest { get; }
            public CancellationToken Token { get; }

            public void Cancel() => _source.Cancel();

            public void Dispose() => _source.Dispose();
        }
    }
}
