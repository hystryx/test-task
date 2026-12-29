using System;
using System.Collections.Generic;

namespace TreasureHunt.Config
{
    /// <summary>Which asset holds which config. Filled by the installers of the modules.</summary>
    internal sealed class ConfigPaths
    {
        private readonly Dictionary<Type, string> _paths = new();

        public void Bind(Type configType, string path) => _paths[configType] = path;

        public bool TryGet(Type configType, out string path) => _paths.TryGetValue(configType, out path);
    }
}
