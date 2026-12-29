using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using UnityEngine;

namespace TreasureHunt.Level
{
    /// <summary>Queues the commands of the chains, runs them one by one and publishes their messages.</summary>
    public sealed class VisualCommandRunner
    {
        private readonly RoundModel _model;
        private readonly VisualCommandMap _map;
        private readonly IPublisher<VisualCommandStartedMessage> _started;
        private readonly IPublisher<VisualCommandFinishedMessage> _finished;
        private readonly Queue<(IRoundCommand command, VisualStates states)> _queue = new();
        private UniTaskCompletionSource _added;

        public VisualCommandRunner(RoundModel model, VisualCommandMap map, IPublisher<VisualCommandStartedMessage> started,
            IPublisher<VisualCommandFinishedMessage> finished)
        {
            _model = model;
            _map = map;
            _started = started;
            _finished = finished;
        }

        public void Play(RoundChain chain)
        {
            foreach (var applied in chain.Commands)
            {
                _queue.Enqueue((applied.Command,
                    new VisualStates(chain.Initial, applied.Before, applied.After, _model)));
            }

            _added?.TrySetResult();
        }

        internal async UniTask RunAsync(VisualPlaybackController host, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                if (_queue.Count == 0)
                {
                    _added = new UniTaskCompletionSource();
                    await _added.Task.AttachExternalCancellation(ct);
                    continue;
                }

                var (command, states) = _queue.Dequeue();
                var outcome = VisualOutcome.Cancelled;
                try
                {
                    outcome = await _map.Get(command.GetType())(host, command, states,
                        () => _started.Publish(new VisualCommandStartedMessage
                        {
                            Command = command,
                            States = states
                        }), ct);
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    // One broken visual must not hold back the rest, the result popup above all.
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
}
