using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer;

namespace TreasureHunt.Config
{
    internal sealed class MockConfigService : IConfigService
    {
        private readonly IObjectResolver _resolver;

        public MockConfigService(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public UniTask<TModel> LoadAsync<TModel>(string key, CancellationToken ct) where TModel : class
        {
            return _resolver.Resolve<IConfigProvider<TModel>>().LoadAsync(key, ct);
        }
    }
}
