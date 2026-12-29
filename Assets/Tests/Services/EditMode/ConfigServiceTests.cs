using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TreasureHunt.ResourceLoading;
using UnityEngine;
using VContainer;
using Object = UnityEngine.Object;

namespace TreasureHunt.Config.Tests
{
    public sealed class ConfigServiceTests
    {
        private Model _model;

        [SetUp]
        public void SetUp() => _model = ScriptableObject.CreateInstance<Model>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_model);

        [Test]
        public void Load_TakesTheAssetOfTheBoundPath_Once_AndReleasesItWithTheScope()
        {
            var resources = new Resources(_model);
            var resolver = Build(resources, builder => builder.BindConfig<Model>("path"));

            Assert.AreSame(_model, Load(resolver));
            Assert.AreSame(_model, Load(resolver));
            Assert.AreEqual("path", resources.Path);
            Assert.AreEqual(1, resources.Loads);
            Assert.AreEqual(0, resources.Releases);

            resolver.Dispose();

            Assert.AreEqual(1, resources.Releases);
        }

        [Test]
        public void Preload_LoadsEveryBoundConfig_AndLaterLoadsTakeIt()
        {
            var resources = new Resources(_model);
            using var resolver = Build(resources, builder => builder.BindConfig<Model>("path"));

            resolver.Resolve<IConfigService>().PreloadAsync(CancellationToken.None).GetAwaiter().GetResult();
            Assert.AreEqual(1, resources.Loads);

            Assert.AreSame(_model, Load(resolver));
            Assert.AreEqual(1, resources.Loads);
        }

        [Test]
        public void Preload_WhenAnAssetCannotBeLoaded_Throws()
        {
            using var resolver = Build(new Resources(null), builder => builder.BindConfig<Model>("path"));

            var exception = Assert.Throws<ConfigLoadException>(() =>
                resolver.Resolve<IConfigService>().PreloadAsync(CancellationToken.None).GetAwaiter().GetResult());

            Assert.AreEqual(typeof(Model), exception.ConfigType);
        }

        [Test]
        public void Load_WithoutBinding_Throws()
        {
            using var resolver = Build(new Resources(_model), _ => { });

            var exception = Assert.Throws<ConfigLoadException>(() => Load(resolver));

            Assert.AreEqual(typeof(Model), exception.ConfigType);
        }

        [Test]
        public void Load_WhenTheAssetCannotBeLoaded_Throws()
        {
            using var resolver = Build(new Resources(null), builder => builder.BindConfig<Model>("path"));

            var exception = Assert.Throws<ConfigLoadException>(() => Load(resolver));

            Assert.AreEqual(typeof(Model), exception.ConfigType);
        }

        [Test]
        public void Load_WithAnotherProvider_ReplacesTheSource()
        {
            var resources = new Resources(null);
            using var resolver = Build(resources,
                builder => builder.RegisterInstance<IConfigProvider>(new StubProvider(_model)));

            Assert.AreSame(_model, Load(resolver));
            Assert.AreEqual(0, resources.Loads);
        }

        [Test]
        public void Load_WhenTheProviderHasNoConfig_Throws()
        {
            using var resolver = Build(new Resources(null),
                builder => builder.RegisterInstance<IConfigProvider>(new StubProvider(null)));

            Assert.Throws<ConfigLoadException>(() => Load(resolver));
        }

        private static IObjectResolver Build(IResourceService resources, Action<IContainerBuilder> register)
        {
            var builder = new ContainerBuilder();
            new ConfigInstaller().Install(builder);
            builder.RegisterInstance(resources);
            register(builder);
            return builder.Build();
        }

        private static Model Load(IObjectResolver resolver) => resolver.Resolve<IConfigService>()
            .LoadAsync<Model>(CancellationToken.None).GetAwaiter().GetResult();

        private sealed class Model : ScriptableObject
        {
        }

        private sealed class StubProvider : IConfigProvider
        {
            private readonly Model _model;

            public StubProvider(Model model)
            {
                _model = model;
            }

            public UniTask<TConfig> LoadAsync<TConfig>(CancellationToken ct) where TConfig : ScriptableObject =>
                UniTask.FromResult((TConfig)(ScriptableObject)_model);

            public UniTask PreloadAsync(CancellationToken ct) => UniTask.CompletedTask;
        }

        /// <summary>Gives the model, or fails when there is none.</summary>
        private sealed class Resources : IResourceService, IResource<Model>
        {
            private readonly Model _model;

            public Resources(Model model)
            {
                _model = model;
            }

            public string Path { get; private set; }
            public int Loads { get; private set; }
            public int Releases { get; private set; }
            public Model Value => _model;

            public void Dispose() => Releases++;

            public UniTask<IResource<T>> LoadAssetAsync<T>(string key, CancellationToken ct)
            {
                if (_model == null)
                {
                    throw new InvalidOperationException("No asset");
                }

                Path = key;
                Loads++;
                return UniTask.FromResult((IResource<T>)(object)this);
            }

            public UniTask<IResource<T>> InstantiateAsync<T>(string key, Transform parent, CancellationToken ct) =>
                throw new NotSupportedException();

            public UniTask<IResource<T>> LoadSceneAsync<T>(string key, CancellationToken ct) =>
                throw new NotSupportedException();
        }
    }
}
