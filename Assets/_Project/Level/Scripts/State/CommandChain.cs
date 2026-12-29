using System.Collections.Generic;

namespace TreasureHunt.Level
{
    public interface ICommand
    {
        RoundState Apply(RoundState state);
    }

    public sealed class AppliedCommand
    {
        public AppliedCommand(ICommand command, RoundState before, RoundState after)
        {
            Command = command;
            Before = before;
            After = after;
        }

        public ICommand Command { get; }
        public RoundState Before { get; }
        public RoundState After { get; }
    }

    /// <summary>What one request did to the round. No commands when the request did not fit the state.</summary>
    public sealed class CommandChain
    {
        public CommandChain(RoundState initial, IReadOnlyList<AppliedCommand> commands)
        {
            Initial = initial;
            Commands = commands;
        }

        public RoundState Initial { get; }
        public IReadOnlyList<AppliedCommand> Commands { get; }
    }
}
