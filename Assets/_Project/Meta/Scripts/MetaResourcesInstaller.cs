using System.Runtime.CompilerServices;
using TreasureHunt.ResourceLoading;
using VContainer;
using VContainer.Unity;

[assembly: InternalsVisibleTo("TreasureHunt.Meta.Tests")]
[assembly: InternalsVisibleTo("TreasureHunt.Meta.Tests.PlayMode")]

namespace TreasureHunt.Meta
{
    /// <summary>The addresses behind the resource ids of the module.</summary>
    public sealed class MetaResourcesInstaller : IInstaller
    {
        public const string ScenePath = "Assets/_Project/Meta/Content/Scenes/Meta.unity";
        public const string HomePath = "Assets/_Project/Meta/Content/Prefabs/HomeScreen.prefab";

        public void Install(IContainerBuilder builder)
        {
            builder.BindResource(MetaSceneController.Scene, ScenePath);
            builder.BindResource(MetaSceneController.Home, HomePath);
        }
    }
}
