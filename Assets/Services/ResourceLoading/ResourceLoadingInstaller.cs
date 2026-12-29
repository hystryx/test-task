using VContainer;
using VContainer.Unity;

namespace TreasureHunt.ResourceLoading
{
    public sealed class ResourceLoadingInstaller : IInstaller
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<IResourceService, AddressablesResourceService>(Lifetime.Singleton);
        }
    }
}
