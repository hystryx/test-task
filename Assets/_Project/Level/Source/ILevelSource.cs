using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt.Level
{
    public interface ILevelSource
    {
        UniTask<IReadOnlyList<LevelData>> LoadAsync(CancellationToken ct);
    }
}
