using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using TreasureHunt.Common;

namespace TreasureHunt.Level
{
    internal sealed class MockLevelSource : ILevelSource
    {
        public UniTask<IReadOnlyList<LevelData>> LoadAsync(CancellationToken ct)
        {
            var rewards = new[] { new RewardDefinition(CurrencyIds.Coins, 5, 10) };
            IReadOnlyList<LevelData> levels = Enumerable.Range(0, 10)
                .Select(index => new LevelData(3 + index, 2, rewards))
                .ToArray();
            return UniTask.FromResult(levels);
        }
    }
}
