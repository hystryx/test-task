using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Config;
using TreasureHunt.Level;
using TreasureHunt.Wallet;
using VContainer;

namespace TreasureHunt.App
{
    /// <summary>Loads configs and levels, builds the app scope from them and runs the app flow in it.</summary>
    internal sealed class BootstrapController : ControllerWithResultBase
    {
        private readonly IObjectResolver _resolver;
        private readonly IConfigService _configs;
        private readonly ILevelSource _levelSource;

        public BootstrapController(IControllerFactory controllerFactory, IObjectResolver resolver,
            IConfigService configs, ILevelSource levelSource) : base(controllerFactory)
        {
            _resolver = resolver;
            _configs = configs;
            _levelSource = levelSource;
        }

        protected override async UniTask OnFlowAsync(CancellationToken cancellationToken)
        {
            var opening = await _configs.LoadAsync<ChestOpeningConfig>(ChestOpeningConfig.ConfigKey,
                cancellationToken);
            var order = await _configs.LoadAsync<LevelOrderConfig>(LevelOrderConfig.ConfigKey, cancellationToken);
            var reward = await _configs.LoadAsync<LevelRewardConfig>(LevelRewardConfig.ConfigKey, cancellationToken);
            var levels = await _levelSource.LoadAsync(cancellationToken);

            var scope = _resolver.CreateScope(builder =>
            {
                var messages = builder.RegisterMessagePipe();
                builder.RegisterWallet(messages);
                builder.RegisterSettings(messages);
                builder.RegisterLevelMessages(messages);
                builder.RegisterInstance(opening);
                builder.RegisterInstance(order);
                builder.RegisterInstance(reward);
                builder.RegisterInstance(levels);
                builder.Register<ILevelProgressStorage, PlayerPrefsLevelProgressStorage>(Lifetime.Singleton);
                builder.Register<LevelProgress>(Lifetime.Singleton);
            });
            AddDisposable(scope);

            await scope.Resolve<IWallet>().InitializeAsync(cancellationToken);
            await ExecuteAndWaitResultAsync<AppFlowController>(new ResolverControllerFactory(scope),
                cancellationToken);
            Complete();
        }
    }
}
