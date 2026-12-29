using System;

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
}
