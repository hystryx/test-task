using System;
using System.Collections.Generic;

namespace TreasureHunt.Level
{
    /// <summary>Holds the current state and changes it by applying commands.</summary>
    public sealed class RoundModel
    {
        /// <summary>Picks the winner and rolls every reward of the round. Null until the round has started.</summary>
        public Random Random { get; private set; }

        /// <summary>Null until the round has started.</summary>
        public RoundState Current { get; private set; }

        internal void Start(RoundState initial, Random random)
        {
            Current = initial;
            Random = random;
        }

        public CommandChain Apply(IReadOnlyList<ICommand> commands)
        {
            var initial = Current;
            var applied = new List<AppliedCommand>(commands.Count);
            foreach (var command in commands)
            {
                var before = Current;
                Current = command.Apply(before);
                applied.Add(new AppliedCommand(command, before, Current));
            }

            return new CommandChain(initial, applied);
        }
    }
}
