namespace TreasureHunt.Level
{
    /// <summary>The setup of one round. The level number is its position in the list.</summary>
    public sealed class LevelData
    {
        public LevelData(int chests, int attempts)
        {
            Chests = chests;
            Attempts = attempts;
        }

        public int Chests { get; }
        public int Attempts { get; }
    }

}
