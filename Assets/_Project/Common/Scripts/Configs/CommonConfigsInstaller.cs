using System.Runtime.CompilerServices;
using TreasureHunt.Config;
using TreasureHunt.Wallet;
using VContainer;
using VContainer.Unity;

[assembly: InternalsVisibleTo("TreasureHunt.Common.Tests")]
[assembly: InternalsVisibleTo("TreasureHunt.Common.Tests.PlayMode")]
[assembly: InternalsVisibleTo("TreasureHunt.Level.Tests.PlayMode")]

namespace TreasureHunt.Common
{
    public sealed class CommonConfigsInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.BindConfig<DefaultBalancesConfig>("Assets/_Project/Common/Content/Configs/DefaultBalances.asset");
            builder.BindConfig<DefaultSettingsConfig>("Assets/_Project/Common/Content/Configs/DefaultSettings.asset");
            builder.BindConfig<SettingsPopupConfig>("Assets/_Project/Common/Content/Configs/SettingsPopup.asset");
        }
    }
}
