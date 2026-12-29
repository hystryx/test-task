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
        private const string Content = "Assets/_Project/Meta/Content/";

        public void Install(IContainerBuilder builder)
        {
            builder
                .BindResource(MetaResources.MetaScene, Content + "Scenes/Meta.unity")
                .BindResource(MetaResources.HomeScreen, Content + "Prefabs/HomeScreen.prefab");
        }
    }
}
