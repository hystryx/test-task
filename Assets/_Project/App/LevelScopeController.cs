using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Level;
using TreasureHunt.ResourceLoading;
using VContainer;

namespace TreasureHunt.App
{
    /// <summary>Loads the scene, builds its scope and runs the scene controller with the scope's factory.</summary>
    internal sealed class LevelScopeController : ControllerWithResultBase<LevelSceneArgs, LevelResult>
    {
        private readonly IObjectResolver _resolver;
        private readonly IResourceService _resources;
        private readonly LoadingScreenView _loadingScreen;

        public LevelScopeController(IControllerFactory controllerFactory, IObjectResolver resolver,
            IResourceService resources, LoadingScreenView loadingScreen) : base(controllerFactory)
        {
            _resolver = resolver;
            _resources = resources;
            _loadingScreen = loadingScreen;
        }

        protected override async UniTask OnFlowAsync(CancellationToken cancellationToken)
        {
            var scene = await _resources.LoadSceneAsync<SceneRootView>(LevelAssets.Scene, cancellationToken);
            AddDisposable(scene);
            var scope = _resolver.CreateScope(builder =>
            {
                builder.RegisterInstance(scene.Value);
                builder.RegisterInstance(Args.Level);
                builder.RegisterRoundLogic();
                builder.RegisterLevelScreen();
            });
            AddDisposable(scope);

            _loadingScreen.Root.SetActive(false);
            var result = await ExecuteAndWaitResultAsync<LevelSceneController, LevelSceneArgs, LevelResult>(Args,
                new ResolverControllerFactory(scope), cancellationToken);
            Complete(result);
        }
    }
}
