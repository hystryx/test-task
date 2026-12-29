namespace TreasureHunt.App
{
    /// <summary>Index of the level to play. Not saved yet.</summary>
    internal sealed class LevelProgress
    {
        public int Index { get; private set; }

        public void Advance() => Index++;
    }
}
