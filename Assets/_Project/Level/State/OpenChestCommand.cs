using System.Linq;

namespace TreasureHunt.Level
{
    public sealed class OpenChestCommand : IRoundCommand
    {
        public OpenChestCommand(int chestIndex)
        {
            ChestIndex = chestIndex;
        }

        public int ChestIndex { get; }

        public RoundState Apply(RoundState state)
        {
            var chests = state.Chests.ToArray();
            chests[ChestIndex] = ChestIndex == state.WinningChest ? ChestState.Winning : ChestState.Opened;
            return new RoundState(chests, state.AttemptsLeft, state.WinningChest, state.Phase);
        }
    }
}
