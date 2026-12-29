using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using TreasureHunt.ResourceLoading;
using UnityEngine;

namespace TreasureHunt.Level
{
    internal sealed class JsonLevelSource : ILevelSource
    {
        private readonly IResourceService _resources;
        private readonly LevelDataParser _parser = new();

        public JsonLevelSource(IResourceService resources)
        {
            _resources = resources;
        }

        public async UniTask<IReadOnlyList<LevelData>> LoadAsync(CancellationToken ct)
        {
            using var file = await _resources.LoadAssetAsync<TextAsset>(LevelResources.Levels, ct);
            return _parser.Parse(file.Value.text);
        }
    }
}
