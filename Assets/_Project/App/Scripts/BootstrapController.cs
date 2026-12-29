using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Config;
using TreasureHunt.Feedback;
using TreasureHunt.Level;
using VContainer;

namespace TreasureHunt.App
{
    /// <summary>Loads configs, builds the app scope from them and runs the app flow in it.</summary>
    internal sealed class BootstrapController : ControllerWithResultBase
    {
        private readonly IObjectResolver _resolver;
        private readonly IConfigService _configs;

        public BootstrapController(IControllerFactory controllerFactory, IObjectResolver resolver,
            IConfigService configs) : base(controllerFactory)
        {
            _resolver = resolver;
            _configs = configs;
        }

        protected override async UniTask OnFlowAsync(CancellationToken ct)
        {
            await _configs.PreloadAsync(ct);
            var opening = await _configs.LoadAsync<ChestOpeningConfig>(ct);
            var order = await _configs.LoadAsync<LevelOrderConfig>(ct);
            var reward = await _configs.LoadAsync<LevelRewardConfig>(ct);
            var flight = await _configs.LoadAsync<RewardFlightConfig>(ct);
            var reveal = await _configs.LoadAsync<ChestRevealConfig>(ct);
            var layout = await _configs.LoadAsync<ChestLayoutConfig>(ct);
            var popup = await _configs.LoadAsync<SettingsPopupConfig>(ct);
            var settings = await _configs.LoadAsync<DefaultSettingsConfig>(ct);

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
                foreach (var installer in InstallerSets.App)
                {
                    installer.Install(builder);
                }
            });
            scope.AddDisposables(this);

            var factory = new ResolverControllerFactory(scope);
            await ExecuteAndWaitResultAsync<AppSetupController>(factory, ct);
            // Runs beside the flow for as long as the app does.
            Execute<FeedbackController>(factory);
            await ExecuteAndWaitResultAsync<AppFlowController>(factory, ct);
            Complete();
        }
    }
}
