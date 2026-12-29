namespace TreasureHunt.Level
{
    public sealed class LevelOrderConfig
    {
        public const string ConfigKey = "Assets/_Project/Level/Content/Configs/LevelOrder.asset";

        public LevelOrderConfig(int homeFromLevel)
        {
            HomeFromLevel = homeFromLevel;
        }

        /// <summary>A win on this level number or above leads to Home.</summary>
        public int HomeFromLevel { get; }
    }
}
