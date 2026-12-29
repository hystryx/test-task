using TreasureHunt.Wallet;
using ZLinq;

namespace TreasureHunt.Level
{
    public sealed class OpenChestCommand : ICommand
    {
        public OpenChestCommand(int chestIndex, Reward? content = null)
        {
            ChestIndex = chestIndex;
            Content = content;
        }

        public int ChestIndex { get; }
        /// <summary>Null for an empty chest.</summary>
        public Reward? Content { get; }

        public RoundState Apply(RoundState state)
        {
            var chests = state.Chests.AsValueEnumerable().ToArray();
            chests[ChestIndex] = ChestIndex == state.WinningChest ? ChestState.Winning : ChestState.Opened;
            return new RoundState(chests, state.AttemptsLeft, state.WinningChest, state.Phase);
        }
    }
}
