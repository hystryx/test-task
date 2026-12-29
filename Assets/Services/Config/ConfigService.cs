using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace TreasureHunt.Config
{
    public sealed class ConfigLoadException : Exception
    {
        public ConfigLoadException(Type configType, Exception inner = null)
            : base($"Cannot load config of type {configType.Name}", inner)
        {
            ConfigType = configType;
        }

        public Type ConfigType { get; }
    }

    internal sealed class ConfigService : IConfigService
    {
        private readonly IObjectResolver _resolver;
        private readonly IConfigProvider _provider;

        public ConfigService(IObjectResolver resolver, IConfigProvider provider)
        {
            _resolver = resolver;
            _provider = provider;
        }

        public async UniTask<TConfig> LoadAsync<TConfig>(CancellationToken ct) where TConfig : ScriptableObject
        {
            TConfig config;
            try
            {
                config = _resolver.TryResolve<IConfigProvider<TConfig>>(out var own)
                    ? await own.LoadAsync(ct)
                    : await _provider.LoadAsync<TConfig>(ct);
            }
            catch (Exception exception) when (exception is not (OperationCanceledException or ConfigLoadException))
            {
                throw new ConfigLoadException(typeof(TConfig), exception);
            }

            return config != null ? config : throw new ConfigLoadException(typeof(TConfig));
        }
    }
}
