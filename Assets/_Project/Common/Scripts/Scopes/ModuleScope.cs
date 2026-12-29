using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using TreasureHunt.ResourceLoading;
using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Common
{
    /// <summary>The scene of a module and the scope over it. Disposing releases the scope, then the scene.</summary>
    public sealed class ModuleScope : IDisposable
    {
        private readonly IResource<SceneRootView> _scene;

        private ModuleScope(IResource<SceneRootView> scene, IObjectResolver resolver)
        {
            _scene = scene;
            Resolver = resolver;
        }

        public IObjectResolver Resolver { get; }

        /// <param name="instances">Registers what exists only at run time, next to the installers.</param>
        public static async UniTask<ModuleScope> LoadAsync(IResourceService resources, IObjectResolver parent,
            string sceneKey, IEnumerable<IInstaller> installers, Action<IContainerBuilder> instances,
            CancellationToken ct)
        {
            var scene = await resources.LoadSceneAsync<SceneRootView>(sceneKey, ct);
            try
            {
                var resolver = parent.CreateScope(builder =>
                {
                    builder.RegisterInstance(scene.Value);
                    instances?.Invoke(builder);
                    foreach (var installer in installers)
                    {
                        installer.Install(builder);
                    }
                });
                return new ModuleScope(scene, resolver);
            }
            catch
            {
                scene.Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            Resolver.Dispose();
            _scene.Dispose();
        }
    }
}
