using TreasureHunt.ResourceLoading;
using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Common
{
    /// <summary>The addresses behind the resource ids of the module.</summary>
    public sealed class CommonResourcesInstaller : IInstaller
    {
        public const string SettingsPopupPath = "Assets/_Project/Common/Content/Prefabs/SettingsPopup.prefab";

        public void Install(IContainerBuilder builder)
        {
            builder.BindResource(SettingsPopupController.Popup, SettingsPopupPath);
        }
    }
}
