using System.Runtime.CompilerServices;
using VContainer;
using VContainer.Unity;

[assembly: InternalsVisibleTo("TreasureHunt.Services.Tests")]
[assembly: InternalsVisibleTo("TreasureHunt.Services.Tests.PlayMode")]

namespace TreasureHunt.ResourceLoading
{
    public sealed class ResourceLoadingInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<ResourceAddresses>(Lifetime.Singleton);
            builder.Register<IResourceService, AddressablesResourceService>(Lifetime.Singleton);
        }
    }
}
