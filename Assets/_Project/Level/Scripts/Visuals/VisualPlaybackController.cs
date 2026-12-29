using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using Playtika.Controllers;
using UnityEngine;

namespace TreasureHunt.Level
{
    /// <summary>
    /// Plays the chains of the round screen: the visual controllers run one by one, in the order of the commands,
    /// and their messages are published.
    /// </summary>
    internal sealed class VisualPlaybackController : ControllerBase
    {
        private readonly RoundScreen _screen;
        private readonly RoundModel _model;
        private readonly VisualCommandMap _map;
        private readonly IPublisher<VisualCommandStartedMessage> _started;
        private readonly IPublisher<VisualCommandFinishedMessage> _finished;

        public VisualPlaybackController(IControllerFactory controllerFactory, RoundScreen screen, RoundModel model,
            VisualCommandMap map, IPublisher<VisualCommandStartedMessage> started,
            IPublisher<VisualCommandFinishedMessage> finished) : base(controllerFactory)
        {
            _screen = screen;
            _model = model;
            _map = map;
            _started = started;
            _finished = finished;
        }

        protected override void OnStart() => PlayChainsAsync(CancellationToken).Forget();

        internal UniTask<VisualOutcome> RunAsync<TController, TCommand>(VisualCommandArgs<TCommand> args,
            CancellationToken ct)
            where TController : VisualCommandController<TCommand>
            where TCommand : ICommand =>
            ExecuteAndWaitResultAsync<TController, VisualCommandArgs<TCommand>, VisualOutcome>(args,
                ct);

        private async UniTaskVoid PlayChainsAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                var chain = await _screen.Chains.Reader.ReadAsync(ct);
                foreach (var applied in chain.Commands)
                {
                    await PlayAsync(applied.Command,
                        new VisualStates(chain.Initial, applied.Before, applied.After, _model), ct);
                }
            }
        }

        private async UniTask PlayAsync(ICommand command, VisualStates states, CancellationToken ct)
        {
            var outcome = VisualOutcome.Cancelled;
            try
            {
                outcome = await _map.Get(command.GetType())(this, command, states,
                    () => _started.Publish(new VisualCommandStartedMessage { Command = command, States = states }), ct);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                // One broken visual must not hold back the rest, the end of the round above all.
                Debug.LogException(exception);
            }
            finally
            {
                _finished.Publish(new VisualCommandFinishedMessage
                {
                    Command = command,
                    States = states,
                    Outcome = outcome
                });
            }
        }
    }
}
