using MessagePipe;
using VContainer;

namespace TreasureHunt.Wallet
{
    public static class WalletRegistration
    {
        public static void RegisterWallet(this IContainerBuilder builder, MessagePipeOptions options)
        {
            builder.RegisterMessageBroker<BalanceChangedMessage>(options);
            builder.Register<IWalletStorage>(_ => new PlayerPrefsWalletStorage(PlayerPrefsWalletStorage.DefaultKey),
                Lifetime.Singleton);
            builder.Register<IWallet, Wallet>(Lifetime.Singleton);
        }
    }
}
