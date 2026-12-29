using TreasureHunt.ResourceLoading;
using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Common
{
    /// <summary>The addresses behind the resource ids of the module.</summary>
    public sealed class CommonResourcesInstaller : IInstaller
    {
        private const string Content = "Assets/_Project/Common/Content/";

        public void Install(IContainerBuilder builder)
        {
            builder
                .BindResource(CommonResources.SettingsPopup, Content + "Prefabs/SettingsPopup.prefab");
        }
    }
}
