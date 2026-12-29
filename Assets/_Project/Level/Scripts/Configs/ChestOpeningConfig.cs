namespace TreasureHunt.Level
{
    public sealed class ChestOpeningConfig
    {
        public const string ConfigKey = "Assets/_Project/Level/Content/Configs/ChestOpening.asset";

        public ChestOpeningConfig(float openingSeconds)
        {
            OpeningSeconds = openingSeconds;
        }

        /// <summary>0 or less opens the chest at once.</summary>
        public float OpeningSeconds { get; }
    }
}
