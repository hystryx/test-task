namespace TreasureHunt.Level
{
    /// <summary>How long the next visual waits after a chest is revealed.</summary>
    public sealed class ChestRevealConfig
    {
        public const string ConfigKey = "Assets/_Project/Level/Content/Configs/ChestReveal.asset";

        public ChestRevealConfig(float seconds)
        {
            Seconds = seconds;
        }

        public float Seconds { get; }
    }
}
