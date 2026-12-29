using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt.Level
{
    internal interface ILevelSource
    {
        UniTask<IReadOnlyList<LevelData>> LoadAsync(CancellationToken ct);
    }

    /// <summary>The levels of the game by index. Loaded once from the source, before the first round.</summary>
    public sealed class LevelDatabase
    {
        private readonly ILevelSource _source;
        private IReadOnlyList<LevelData> _levels = Array.Empty<LevelData>();

        internal LevelDatabase(ILevelSource source)
        {
            _source = source;
        }

        public int Count => _levels.Count;

        public async UniTask LoadAsync(CancellationToken ct) => _levels = await _source.LoadAsync(ct);

        public LevelData Get(int index)
        {
            if (index < 0 || index >= _levels.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, $"There are {_levels.Count} levels");
            }

            return _levels[index];
        }
    }
}
