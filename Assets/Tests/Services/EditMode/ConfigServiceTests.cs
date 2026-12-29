using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TreasureHunt.ResourceLoading;
using UnityEngine;
using VContainer;

namespace TreasureHunt.Config.Tests
{
    public sealed class ConfigServiceTests
    {
        [Test]
        public void Load_ReturnsTheModelOfTheRegisteredProvider()
        {
            var model = new Model();
            using var resolver = Build(builder => builder.RegisterInstance<IConfigProvider<Model>>(
                new StubProvider(() => model)));

            Assert.AreSame(model, Load(resolver));
        }

        [Test]
        public void Load_WithoutProvider_Throws()
        {
            using var resolver = Build(_ => { });

            var exception = Assert.Throws<ConfigLoadException>(() => Load(resolver));

            Assert.AreEqual("key", exception.Key);
            Assert.AreEqual(typeof(Model), exception.ModelType);
        }

        [Test]
        public void Load_WhenTheProviderHasNoConfig_Throws()
        {
            using var resolver = Build(builder => builder.RegisterInstance<IConfigProvider<Model>>(
                new StubProvider(() => null)));

            Assert.Throws<ConfigLoadException>(() => Load(resolver));
        }

        [Test]
        public void ScriptableProvider_WhenTheAssetCannotBeLoaded_Throws()
        {
            var provider = new Provider(new FailingResourceService());

            var exception = Assert.Throws<ConfigLoadException>(() =>
                provider.LoadAsync("key", CancellationToken.None).GetAwaiter().GetResult());

            Assert.AreEqual("key", exception.Key);
        }

        private static IObjectResolver Build(Action<IContainerBuilder> register)
        {
            var builder = new ContainerBuilder();
            new ConfigInstaller().Install(builder);
            register(builder);
            return builder.Build();
        }

        private static Model Load(IObjectResolver resolver) => resolver.Resolve<IConfigService>()
            .LoadAsync<Model>("key", CancellationToken.None).GetAwaiter().GetResult();

        private sealed class Model
        {
        }

        private sealed class StubProvider : IConfigProvider<Model>
        {
            private readonly Func<Model> _load;

            public StubProvider(Func<Model> load)
            {
                _load = load;
            }

            public UniTask<Model> LoadAsync(string key, CancellationToken ct) => UniTask.FromResult(_load());
        }

        private sealed class Provider : ScriptableConfigProvider<ScriptableObject, Model>
        {
            public Provider(IResourceService resources) : base(resources)
            {
            }

            protected override Model Map(ScriptableObject asset) => new();
        }

        private sealed class FailingResourceService : IResourceService
        {
            public UniTask<IResource<T>> LoadAssetAsync<T>(string key, CancellationToken ct) =>
                throw new InvalidOperationException("No asset");

            public UniTask<IResource<T>> InstantiateAsync<T>(string key, Transform parent, CancellationToken ct) =>
                throw new NotSupportedException();

            public UniTask<IResource<T>> LoadSceneAsync<T>(string key, CancellationToken ct) =>
                throw new NotSupportedException();
        }
    }
}
