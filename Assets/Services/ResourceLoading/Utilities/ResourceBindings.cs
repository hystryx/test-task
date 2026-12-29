using VContainer;

namespace TreasureHunt.ResourceLoading
{
    public static class ResourceBindings
    {
        public static IContainerBuilder BindResource(this IContainerBuilder builder, string id, string address)
        {
            builder.RegisterBuildCallback(resolver => resolver.Resolve<ResourceAddresses>().Bind(id, address));
            return builder;
        }
    }
}
