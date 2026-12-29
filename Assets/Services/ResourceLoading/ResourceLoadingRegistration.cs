using VContainer;

namespace TreasureHunt.ResourceLoading
{
    public static class ResourceLoadingRegistration
    {
        public static void RegisterResourceLoading(this IContainerBuilder builder)
        {
            builder.Register<IResourceService, AddressablesResourceService>(Lifetime.Singleton);
        }
    }
}
