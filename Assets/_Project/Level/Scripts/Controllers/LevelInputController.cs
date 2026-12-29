using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Wallet;
using UnityEngine.Pool;

namespace TreasureHunt.Level
{
    /// <summary>
    /// A tap starts an opening. A finished opening changes the round: the reward goes to the wallet at once, then the
    /// chain goes to the visuals.
    /// </summary>
    internal sealed class LevelInputController : ControllerBase<LevelView>
    {
        private readonly RoundModel _model;
        private readonly RoundScreen _screen;
        private readonly IWallet _wallet;
        private readonly LevelRewardConfig _levelReward;
        private readonly IPublisher<ChestOpeningCancelledMessage> _cancelled;
        private Opening _opening;
        private bool _stopping;

        public LevelInputController(IControllerFactory controllerFactory, RoundModel model,
            RoundScreen screen, IWallet wallet, LevelRewardConfig levelReward,
            IPublisher<ChestOpeningCancelledMessage> cancelled)
            : base(controllerFactory)
        {
            _model = model;
            _screen = screen;
            _wallet = wallet;
            _levelReward = levelReward;
            _cancelled = cancelled;
        }

        protected override void OnStart()
        {
            for (var i = 0; i < Args.Chests.Count; i++)
            {
                var index = i;
                var chest = Args.Chests[i];
                chest.Button.Subscribe(() => OpenChestAsync(index).Forget()).AddDisposables(this);
            }
        }

        protected override void OnStop()
        {
            _stopping = true;
            _opening?.Cancel();
        }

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
                // Leaving the round stops the controller too, and is not a move of the player to another chest.
                if (!_stopping)
                {
                    _cancelled.Publish(new ChestOpeningCancelledMessage { Chest = chest });
                }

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
            var won = chest == state.WinningChest;
            // Only the winning chest holds anything.
            Reward? content = won ? GiveReward() : null;
            using var pooled = ListPool<ICommand>.Get(out var commands);
            commands.Add(new OpenChestCommand(chest, content));
            commands.Add(new SpendAttemptCommand());
            if (content.HasValue)
            {
                commands.Add(new GrantRewardCommand(content.Value));
                commands.Add(new FinishRoundCommand(RoundPhase.Won));
            }
            else if (state.AttemptsLeft <= 1)
            {
                commands.Add(new FinishRoundCommand(RoundPhase.Lost));
            }

            _screen.Chains.Writer.TryWrite(_model.Apply(commands));
        }

        private Reward GiveReward()
        {
            var definitions = _levelReward.Rewards;
            var definition = definitions[_model.Random.Next(definitions.Count)];
            var range = definition.MaxAmount - definition.MinAmount + 1;
            var amount = definition.MinAmount + (long)(_model.Random.NextDouble() * range);
            _wallet.Add(definition.Currency, amount);
            return new Reward(definition.Currency, amount);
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
