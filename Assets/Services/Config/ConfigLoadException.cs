using System;

namespace TreasureHunt.Config
{
    public sealed class ConfigLoadException : Exception
    {
        public ConfigLoadException(string key, Type modelType, Exception inner = null)
            : base($"Cannot load config '{key}' of type {modelType.Name}", inner)
        {
            Key = key;
            ModelType = modelType;
        }

        public string Key { get; }
        public Type ModelType { get; }
    }
}
