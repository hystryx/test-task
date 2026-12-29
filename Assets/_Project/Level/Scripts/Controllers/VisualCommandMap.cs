using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt.Level
{
    /// <summary>Which visual controller shows which logic command.</summary>
    public sealed class VisualCommandMap
    {
        internal delegate UniTask<VisualOutcome> Launch(VisualPlaybackController host, IRoundCommand command,
            VisualStates states, Action started, CancellationToken cancellationToken);

        private readonly Dictionary<Type, Launch> _launches = new();

        public void Bind<TCommand, TController>()
            where TCommand : IRoundCommand
            where TController : VisualCommandController<TCommand>
        {
            _launches[typeof(TCommand)] = (host, command, states, started, cancellationToken) =>
                host.RunAsync<TController, TCommand>(
                    new VisualCommandArgs<TCommand>((TCommand)command, states, started), cancellationToken);
        }

        internal Launch Get(Type commandType) => _launches[commandType];
    }
}
