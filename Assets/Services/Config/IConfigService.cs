using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt.Config
{
    /// <summary>Returns plain models. The key is the address of the config for its provider.</summary>
    public interface IConfigService
    {
        UniTask<TModel> LoadAsync<TModel>(string key, CancellationToken ct) where TModel : class;
    }
}
