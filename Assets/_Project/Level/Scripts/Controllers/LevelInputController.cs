using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;

namespace TreasureHunt.Level
{
    /// <summary>A tap starts an opening; only a finished opening sends the request.</summary>
    internal sealed class LevelInputController : ControllerBase<LevelView>
    {
        private readonly RoundModel _model;
        private readonly RoundRequestHandler _handler;
        private readonly VisualCommandRunner _runner;
        private CancellationTokenSource _opening;
        private int _openingChest;

        public LevelInputController(IControllerFactory controllerFactory, RoundModel model,
            RoundRequestHandler handler, VisualCommandRunner runner) : base(controllerFactory)
        {
            _model = model;
            _handler = handler;
            _runner = runner;
        }

        protected override void OnStart()
        {
            for (var i = 0; i < Args.Chests.Count; i++)
            {
                var index = i;
                var chest = Args.Chests[i];
                Action clicked = () => OpenChestAsync(index).Forget();
                chest.Clicked += clicked;
                AddDisposable(new Subscription(() => chest.Clicked -= clicked));
            }
        }

        protected override void OnStop() => CancelOpening();

        private async UniTask OpenChestAsync(int chestIndex)
        {
            var state = _model.Current;
            if (state.Phase != RoundPhase.Playing || state.Chests[chestIndex] != ChestState.Closed)
            {
                return;
            }
            if (_opening != null && _openingChest == chestIndex)
            {
                return;
            }

            // Cancelling is synchronous: the previous chest is closing before the next one starts.
            CancelOpening();
            var opening = CancellationTokenSource.CreateLinkedTokenSource(CancellationToken);
            _opening = opening;
            _openingChest = chestIndex;
            try
            {
                await ExecuteAndWaitResultAsync<ChestOpeningController, int>(chestIndex, opening.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                if (_opening == opening)
                {
                    _opening = null;
                }
                opening.Dispose();
            }

            _runner.Play(_handler.Handle(new OpenChestRequest(chestIndex)));
        }

        private void CancelOpening()
        {
            var opening = _opening;
            _opening = null;
            opening?.Cancel();
        }

        private sealed class Subscription : IDisposable
        {
            private readonly Action _unsubscribe;

            public Subscription(Action unsubscribe)
            {
                _unsubscribe = unsubscribe;
            }

            public void Dispose() => _unsubscribe();
        }
    }
}
