using MessagePipe;
using VContainer;

namespace TreasureHunt.Common
{
    public static class SettingsRegistration
    {
        public static void RegisterSettings(this IContainerBuilder builder, MessagePipeOptions options)
        {
            builder.RegisterMessageBroker<SettingChanged>(options);
            builder.Register<ISettings, MockSettings>(Lifetime.Singleton);
        }
    }
}
