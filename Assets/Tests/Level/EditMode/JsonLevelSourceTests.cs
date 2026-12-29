using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TreasureHunt.ResourceLoading;
using UnityEngine;

namespace TreasureHunt.Level.Tests
{
    public sealed class JsonLevelSourceTests
    {
        [Test]
        public void LoadAsync_ParsesLevelsFileAndReleasesIt()
        {
            var resources = new FakeResources(
                "{\"levels\":[{\"chests\":3,\"attempts\":2," +
                "\"chestRewards\":[{\"currencyId\":\"coins\",\"min\":5,\"max\":10}]}]}");
            var source = new JsonLevelSource(resources, new LevelDataParser());

            var levels = source.LoadAsync(CancellationToken.None).GetAwaiter().GetResult();

            Assert.AreEqual(1, levels.Count);
            Assert.AreEqual(LevelAssets.Levels, resources.Key);
            Assert.IsTrue(resources.Released);
        }

        private sealed class FakeResources : IResourceService, IResource<TextAsset>
        {
            public FakeResources(string json) => Value = new TextAsset(json);

            public string Key { get; private set; }
            public bool Released { get; private set; }
            public TextAsset Value { get; }

            public void Dispose() => Released = true;

            public UniTask<IResource<T>> LoadAssetAsync<T>(string key, CancellationToken ct)
            {
                Key = key;
                return UniTask.FromResult((IResource<T>)(object)this);
            }

            public UniTask<IResource<T>> InstantiateAsync<T>(string key, Transform parent, CancellationToken ct) =>
                throw new System.NotSupportedException();

            public UniTask<IResource<T>> LoadSceneAsync<T>(string key, CancellationToken ct) =>
                throw new System.NotSupportedException();
        }
    }
}
