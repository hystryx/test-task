using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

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
        private readonly IConfigProvider _provider;

        public ConfigService(IConfigProvider provider)
        {
            _provider = provider;
        }

        public async UniTask<TConfig> LoadAsync<TConfig>(CancellationToken ct) where TConfig : ScriptableObject
        {
            TConfig config;
            try
            {
                config = await _provider.LoadAsync<TConfig>(ct);
            }
            catch (Exception exception) when (exception is not (OperationCanceledException or ConfigLoadException))
            {
                throw new ConfigLoadException(typeof(TConfig), exception);
            }

            return config != null ? config : throw new ConfigLoadException(typeof(TConfig));
        }

        public UniTask PreloadAsync(CancellationToken ct) => _provider.PreloadAsync(ct);
    }
}
