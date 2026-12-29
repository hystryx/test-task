using System.Collections.Generic;

namespace TreasureHunt.ResourceLoading
{
    /// <summary>Which address holds which resource id of the project. Filled by the installers of the modules.</summary>
    public sealed class ResourceAddresses
    {
        private readonly Dictionary<string, string> _addresses = new();

        public void Bind(string id, string address) => _addresses[id] = address;

        /// <summary>A key that is not a bound id is an address itself.</summary>
        public string Resolve(string key) => _addresses.TryGetValue(key, out var address) ? address : key;
    }
}
