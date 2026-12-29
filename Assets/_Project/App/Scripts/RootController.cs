using Cysharp.Threading.Tasks;
using TreasureHunt.Common;
using VContainer;

namespace TreasureHunt.App
{
    /// <summary>Builds the global scope and runs the bootstrap in it.</summary>
    internal sealed class RootController : Playtika.Controllers.RootController
    {
        private readonly LoadingScreenView _loadingScreen;

        // The root has no factory of its own: its only child is created by the factory of the global scope.
        public RootController(LoadingScreenView loadingScreen) : base(null)
        {
            _loadingScreen = loadingScreen;
        }

        protected override void OnStart()
        {
            base.OnStart();
            var builder = new ContainerBuilder();
            builder.RegisterInstance(_loadingScreen);
            foreach (var installer in InstallerSets.Global)
            {
                installer.Install(builder);
            }

            var resolver = builder.Build();
            resolver.AddDisposables(this);
            ExecuteAndWaitResultAsync<BootstrapController>(new ResolverControllerFactory(resolver), CancellationToken)
                .Forget();
        }
    }
}
