namespace TreasureHunt.Level
{
    public readonly struct OpenChestRequest
    {
        public OpenChestRequest(int chestIndex)
        {
            ChestIndex = chestIndex;
        }

        public int ChestIndex { get; }
    }
}
