using TreasureHunt.Common;
using TreasureHunt.Config;
using TreasureHunt.Level;
using TreasureHunt.ResourceLoading;
using UnityEngine;
using VContainer;

namespace TreasureHunt.App
{
    /// <summary>In the bootstrap scene: builds the global scope and launches the controller tree.</summary>
    internal sealed class EntryPoint : MonoBehaviour
    {
        [SerializeField] private LoadingScreenView _loadingScreen;

        private IObjectResolver _resolver;
        private RootController _root;

        private void Start()
        {
            var builder = new ContainerBuilder();
            builder.RegisterInstance(_loadingScreen);
            builder.RegisterResourceLoading();
            builder.RegisterConfig();
            builder.RegisterDefaultBalances();
            builder.RegisterLevelConfigs();
            builder.RegisterLevelSource();
            _resolver = builder.Build();

            _root = new RootController(new ResolverControllerFactory(_resolver));
            _root.LaunchTree(destroyCancellationToken);
        }

        private void OnDestroy()
        {
            _resolver?.Dispose();
        }
    }
}
