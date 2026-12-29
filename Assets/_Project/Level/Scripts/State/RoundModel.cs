using System;
using System.Collections.Generic;
using ZLinq;

namespace TreasureHunt.Level
{
    /// <summary>Holds the current state and changes it by applying commands.</summary>
    public sealed class RoundModel
    {
        /// <summary>The same level, seed and order of opened chests give the same round.</summary>
        public RoundModel(LevelData level, int seed) : this(level, new Random(seed))
        {
        }

        internal RoundModel(LevelData level, Random random)
        {
            Random = random;
            Current = new RoundState(ValueEnumerable.Repeat(ChestState.Closed, level.Chests).ToArray(),
                level.Attempts, random.Next(level.Chests), RoundPhase.Playing);
        }

        internal RoundModel(RoundState initial, Random random)
        {
            Random = random;
            Current = initial;
        }

        /// <summary>Picks the winner and rolls every reward of the round.</summary>
        public Random Random { get; }

        public RoundState Current { get; private set; }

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
