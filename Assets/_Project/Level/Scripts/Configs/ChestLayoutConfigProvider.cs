using UnityEngine;
using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Level
{
    internal sealed class ChestLayoutConfigProvider : ScriptableConfigProvider<ChestLayoutAsset, ChestLayoutConfig>
    {
        public ChestLayoutConfigProvider(IResourceService resources) : base(resources)
        {
        }

        protected override ChestLayoutConfig Map(ChestLayoutAsset asset) => new(asset.CellSize, asset.MaxScale);
    }
}
