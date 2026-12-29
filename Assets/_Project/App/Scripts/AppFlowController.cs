using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Level;
using TreasureHunt.Meta;

namespace TreasureHunt.App
{
    /// <summary>Takes a module result and picks the next module. Modules know nothing about each other.</summary>
    internal sealed class AppFlowController : ControllerWithResultBase
    {
        private readonly IReadOnlyList<LevelData> _levels;
        private readonly LevelOrderConfig _order;
        private readonly LevelProgress _progress;
        private readonly LoadingScreenView _loadingScreen;

        public AppFlowController(IControllerFactory controllerFactory, IReadOnlyList<LevelData> levels,
            LevelOrderConfig order, LevelProgress progress, LoadingScreenView loadingScreen) : base(controllerFactory)
        {
            _levels = levels;
            _order = order;
            _progress = progress;
            _loadingScreen = loadingScreen;
        }

        protected override async UniTask OnFlowAsync(CancellationToken cancellationToken)
        {
            var state = AppConnector.Start;
            while (!cancellationToken.IsCancellationRequested)
            {
                _loadingScreen.Root.SetActive(true);
                state = state == AppState.Meta
                    ? await RunMetaAsync(cancellationToken)
                    : await RunLevelAsync(cancellationToken);
            }
        }

        private async UniTask<AppState> RunMetaAsync(CancellationToken cancellationToken)
        {
            var args = new MetaSceneArgs(_progress.Index + 1, _progress.Index < _levels.Count);
            await ExecuteAndWaitResultAsync<MetaScopeController, MetaSceneArgs, MetaResult>(args, cancellationToken);
            return AppState.Level;
        }

        private async UniTask<AppState> RunLevelAsync(CancellationToken cancellationToken)
        {
            var number = _progress.Index + 1;
            var homeAfterWin = number >= _order.HomeFromLevel || number >= _levels.Count;
            var args = new LevelSceneArgs(_levels[_progress.Index], number, homeAfterWin);
            var result = await ExecuteAndWaitResultAsync<LevelScopeController, LevelSceneArgs, LevelResult>(args,
                cancellationToken);

            switch (result)
            {
                case LevelResult.Won:
                    _progress.Advance();
                    return homeAfterWin ? AppState.Meta : AppState.Level;
                case LevelResult.Lost:
                    return AppState.Level;
                default:
                    return AppState.Meta;
            }
        }
    }
}
