using System;
using System.Collections.Generic;

namespace TreasureHunt.Level
{
    /// <summary>Which visual controller shows which logic command.</summary>
    public sealed class VisualCommandMap
    {
        private readonly Dictionary<Type, Type> _controllers = new();

        public void Bind<TCommand, TController>()
            where TCommand : IRoundCommand
            where TController : VisualCommandController<TCommand>
        {
            _controllers[typeof(TCommand)] = typeof(TController);
        }

        internal bool TryGet(Type commandType, out Type controllerType) =>
            _controllers.TryGetValue(commandType, out controllerType);
    }
}
