using VContainer;

namespace TreasureHunt.Level
{
    internal static class VisualBindings
    {
        /// <summary>TController shows TCommand.</summary>
        public static void BindVisual<TCommand, TController>(this IContainerBuilder builder)
            where TCommand : ICommand
            where TController : VisualCommandController<TCommand> =>
            builder.RegisterBuildCallback(resolver => resolver.Resolve<VisualCommandMap>().Bind<TCommand, TController>());
    }
}
