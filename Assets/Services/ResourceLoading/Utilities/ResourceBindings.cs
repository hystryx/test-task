using VContainer;

namespace TreasureHunt.ResourceLoading
{
    public static class ResourceBindings
    {
        public static void BindResource(this IContainerBuilder builder, string id, string address) =>
            builder.RegisterBuildCallback(resolver => resolver.Resolve<ResourceAddresses>().Bind(id, address));
    }
}
