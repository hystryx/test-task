using MessagePipe;
using VContainer;
using VContainer.Unity;

namespace TreasureHunt.App
{
    /// <summary>Brokers are open generics: any publisher or subscriber is injected without registration.</summary>
    internal sealed class MessagePipeInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder) => builder.RegisterMessagePipe();
    }
}
