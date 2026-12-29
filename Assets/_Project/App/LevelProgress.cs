using System;

namespace TreasureHunt.App
{
    internal interface ILevelProgressStorage
    {
        int Load();
        void Save(int index);
    }

    /// <summary>Index of the level to play, saved on every change.</summary>
    internal sealed class LevelProgress
    {
        private readonly ILevelProgressStorage _storage;

        public LevelProgress(ILevelProgressStorage storage)
        {
            _storage = storage;
            Index = Math.Max(0, storage.Load());
        }

        public int Index { get; private set; }

        public void Advance() => _storage.Save(++Index);
    }
}
