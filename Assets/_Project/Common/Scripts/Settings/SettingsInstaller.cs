using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Common
{
    public sealed class SettingsInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<ISettingsStorage>(
                _ => new PlayerPrefsSettingsStorage(PlayerPrefsSettingsStorage.DefaultKey), Lifetime.Singleton);
            builder.Register<ISettings, Settings>(Lifetime.Singleton);
        }
    }
}
