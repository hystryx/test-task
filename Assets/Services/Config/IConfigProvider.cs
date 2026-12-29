using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt.Config
{
    /// <summary>One is registered per model, so each config can change its source.</summary>
    public interface IConfigProvider<TModel> where TModel : class
    {
        UniTask<TModel> LoadAsync(string key, CancellationToken ct);
    }
}
