using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer;

namespace TreasureHunt.Config
{
    internal sealed class ConfigService : IConfigService
    {
        private readonly IObjectResolver _resolver;

        public ConfigService(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public async UniTask<TModel> LoadAsync<TModel>(string key, CancellationToken ct) where TModel : class
        {
            if (!_resolver.TryResolve<IConfigProvider<TModel>>(out var provider))
            {
                throw new ConfigLoadException(key, typeof(TModel),
                    new InvalidOperationException("No provider is registered"));
            }

            TModel model;
            try
            {
                model = await provider.LoadAsync(key, ct);
            }
            catch (Exception exception) when (exception is not (OperationCanceledException or ConfigLoadException))
            {
                throw new ConfigLoadException(key, typeof(TModel), exception);
            }

            return model ?? throw new ConfigLoadException(key, typeof(TModel));
        }
    }
}
