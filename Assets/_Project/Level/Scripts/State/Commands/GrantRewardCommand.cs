using TreasureHunt.Wallet;

namespace TreasureHunt.Level
{
    /// <summary>Changes no state: it tells the visuals what the wallet has already received.</summary>
    public sealed class GrantRewardCommand : ICommand
    {
        public GrantRewardCommand(Reward reward)
        {
            Reward = reward;
        }

        public Reward Reward { get; }

        public RoundState Apply(RoundState state) => state;
    }
}
