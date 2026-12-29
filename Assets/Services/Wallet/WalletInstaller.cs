using VContainer;
using VContainer.Unity;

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
