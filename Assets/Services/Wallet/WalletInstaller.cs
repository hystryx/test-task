using System.Runtime.CompilerServices;
using VContainer;
using VContainer.Unity;

[assembly: InternalsVisibleTo("TreasureHunt.Services.Tests")]
[assembly: InternalsVisibleTo("TreasureHunt.Services.Tests.PlayMode")]
[assembly: InternalsVisibleTo("TreasureHunt.App.Tests.PlayMode")]

namespace TreasureHunt.Wallet
{
    public sealed class WalletInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<IWalletStorage>(_ => new PlayerPrefsWalletStorage(PlayerPrefsWalletStorage.DefaultKey),
                Lifetime.Singleton);
            builder.Register<IWallet, Wallet>(Lifetime.Singleton);
        }
    }
}
