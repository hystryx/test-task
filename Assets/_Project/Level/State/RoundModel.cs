using System.Collections.Generic;

namespace TreasureHunt.Level
{
    /// <summary>Holds the current state and changes it by applying commands.</summary>
    public sealed class RoundModel
    {
        public RoundModel(RoundState initial)
        {
            Current = initial;
        }

        public RoundState Current { get; private set; }

        public RoundChain Apply(IReadOnlyList<IRoundCommand> commands)
        {
            var initial = Current;
            var applied = new List<AppliedCommand>(commands.Count);
            foreach (var command in commands)
            {
                var before = Current;
                Current = command.Apply(before);
                applied.Add(new AppliedCommand(command, before, Current));
            }

            return new RoundChain(initial, applied);
        }
    }
}
