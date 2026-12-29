using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Meta;
using TreasureHunt.ResourceLoading;
using VContainer;

namespace TreasureHunt.App
{
    /// <summary>Loads the scene, builds its scope and runs the scene controller with the scope's factory.</summary>
    internal sealed class MetaScopeController : ControllerWithResultBase<MetaSceneArgs, MetaResult>
    {
        private readonly IObjectResolver _resolver;
        private readonly IResourceService _resources;
        private readonly LoadingScreenView _loadingScreen;

        public MetaScopeController(IControllerFactory controllerFactory, IObjectResolver resolver,
            IResourceService resources, LoadingScreenView loadingScreen) : base(controllerFactory)
        {
            _resolver = resolver;
            _resources = resources;
            _loadingScreen = loadingScreen;
        }

        protected override async UniTask OnFlowAsync(CancellationToken cancellationToken)
        {
            var scene = await _resources.LoadSceneAsync<SceneRootView>(MetaAssets.Scene, cancellationToken);
            AddDisposable(scene);
            var scope = _resolver.CreateScope(builder =>
            {
                builder.RegisterInstance(scene.Value);
                builder.RegisterMetaScreen();
            });
            AddDisposable(scope);

            _loadingScreen.Root.SetActive(false);
            var result = await ExecuteAndWaitResultAsync<MetaSceneController, MetaSceneArgs, MetaResult>(Args,
                new ResolverControllerFactory(scope), cancellationToken);
            Complete(result);
        }
    }
}
