using System.Threading;
using Cysharp.Threading.Tasks;
using TreasureHunt.Common;
using TreasureHunt.Config;

namespace TreasureHunt.Level
{
    internal sealed class MockLevelConfigProvider : IConfigProvider<ChestOpeningConfig>,
        IConfigProvider<LevelOrderConfig>, IConfigProvider<LevelRewardConfig>
    {
        UniTask<ChestOpeningConfig> IConfigProvider<ChestOpeningConfig>.LoadAsync(string key, CancellationToken ct) =>
            UniTask.FromResult(new ChestOpeningConfig(1f));

        UniTask<LevelOrderConfig> IConfigProvider<LevelOrderConfig>.LoadAsync(string key, CancellationToken ct) =>
            UniTask.FromResult(new LevelOrderConfig(5));

        UniTask<LevelRewardConfig> IConfigProvider<LevelRewardConfig>.LoadAsync(string key, CancellationToken ct) =>
            UniTask.FromResult(new LevelRewardConfig(new[]
            {
                new RewardDefinition(CurrencyIds.Coins, 50, 100),
                new RewardDefinition(CurrencyIds.Gems, 1, 3)
            }));
    }
}
