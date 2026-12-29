using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Config;
using TreasureHunt.Level;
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

        protected override async UniTask OnFlowAsync(CancellationToken ct)
        {
            var opening = await _configs.LoadAsync<ChestOpeningConfig>(ChestOpeningConfig.ConfigKey,
                ct);
            var order = await _configs.LoadAsync<LevelOrderConfig>(LevelOrderConfig.ConfigKey, ct);
            var reward = await _configs.LoadAsync<LevelRewardConfig>(LevelRewardConfig.ConfigKey, ct);
            var flight = await _configs.LoadAsync<RewardFlightConfig>(RewardFlightConfig.ConfigKey, ct);
            var reveal = await _configs.LoadAsync<ChestRevealConfig>(ChestRevealConfig.ConfigKey, ct);
            var layout = await _configs.LoadAsync<ChestLayoutConfig>(ChestLayoutConfig.ConfigKey, ct);
            var popup = await _configs.LoadAsync<SettingsPopupConfig>(SettingsPopupConfig.ConfigKey, ct);
            var settings = await _configs.LoadAsync<DefaultSettingsConfig>(DefaultSettingsConfig.ConfigKey, ct);
            var levels = await _levelSource.LoadAsync(ct);

            var scope = _resolver.CreateScope(builder =>
            {
                builder.RegisterInstance(opening);
                builder.RegisterInstance(order);
                builder.RegisterInstance(reward);
                builder.RegisterInstance(flight);
                builder.RegisterInstance(reveal);
                builder.RegisterInstance(layout);
                builder.RegisterInstance(popup);
                builder.RegisterInstance(settings);
                builder.RegisterInstance(levels);
                foreach (var installer in InstallerSets.App)
                {
                    installer.Install(builder);
                }
            });
            AddDisposable(scope);

            var factory = new ResolverControllerFactory(scope);
            await ExecuteAndWaitResultAsync<AppSetupController>(factory, ct);
            await ExecuteAndWaitResultAsync<AppFlowController>(factory, ct);
            Complete();
        }
    }
}
