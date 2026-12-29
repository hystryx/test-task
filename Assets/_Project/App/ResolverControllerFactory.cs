using System;
using System.Collections.Generic;
using Playtika.Controllers;
using VContainer;
using VContainer.Internal;

namespace TreasureHunt.App
{
    /// <summary>
    /// Creates any controller with constructor injection from the given scope, without registration.
    /// The controller receives this factory, so its children are created from the same scope.
    /// </summary>
    internal sealed class ResolverControllerFactory : IControllerFactory
    {
        private readonly IObjectResolver _resolver;
        private readonly IReadOnlyList<IInjectParameter> _self;

        public ResolverControllerFactory(IObjectResolver resolver)
        {
            _resolver = resolver;
            _self = new IInjectParameter[] { new SelfParameter(this) };
        }

        public IController Create<T>() where T : class, IController =>
            (IController)InjectorCache.GetOrBuild(typeof(T)).CreateInstance(_resolver, _self);

        private sealed class SelfParameter : IInjectParameter
        {
            private readonly IControllerFactory _factory;

            public SelfParameter(IControllerFactory factory)
            {
                _factory = factory;
            }

            public bool Match(Type parameterType, string parameterName) => parameterType == typeof(IControllerFactory);

            public object GetValue(IObjectResolver resolver) => _factory;
        }
    }
}
