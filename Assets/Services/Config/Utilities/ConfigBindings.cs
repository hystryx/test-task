using UnityEngine;
using VContainer;

namespace TreasureHunt.Config
{
    public static class ConfigBindings
    {
        public static void BindConfig<TConfig>(this IContainerBuilder builder, string path)
            where TConfig : ScriptableObject =>
            builder.RegisterBuildCallback(resolver => resolver.Resolve<ConfigPaths>().Bind(typeof(TConfig), path));
    }
}
