using System;

namespace TreasureHunt.Level
{
    public sealed class LevelDataException : Exception
    {
        public LevelDataException(int levelNumber, string field)
            : base($"Level {levelNumber}: invalid '{field}'")
        {
            LevelNumber = levelNumber;
            Field = field;
        }

        public int LevelNumber { get; }
        public string Field { get; }
    }
}
