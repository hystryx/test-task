namespace TreasureHunt.Level
{
    /// <summary>The flight of a reward to its counter. Arc: world units the path bends upwards.</summary>
    public sealed class RewardFlightConfig
    {
        public const string ConfigKey = "Assets/_Project/Level/Content/Configs/RewardFlight.asset";

        public RewardFlightConfig(float seconds, float arc, float iconSize)
        {
            Seconds = seconds;
            Arc = arc;
            IconSize = iconSize;
        }

        public float Seconds { get; }
        public float Arc { get; }
        public float IconSize { get; }
    }
}
