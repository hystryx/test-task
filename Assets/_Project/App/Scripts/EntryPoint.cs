using UnityEngine;

namespace TreasureHunt.App
{
    /// <summary>In the bootstrap scene: launches the controller tree and stops it with the scene.</summary>
    internal sealed class EntryPoint : MonoBehaviour
    {
        [SerializeField] private LoadingScreenView _loadingScreen;

        private RootController _root;

        private void Start()
        {
            _root = new RootController(_loadingScreen);
            _root.LaunchTree(destroyCancellationToken);
        }
    }
}
