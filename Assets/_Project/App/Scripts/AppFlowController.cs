using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Level;
using TreasureHunt.Meta;
using TreasureHunt.ResourceLoading;
using UnityEngine;
using VContainer;

namespace TreasureHunt.App
{
    internal enum AppState
    {
        Meta,
        Level
    }

    /// <summary>Takes a module result and picks the next module. Modules know nothing about each other.</summary>
    internal sealed class AppFlowController : ControllerWithResultBase
    {
        private const AppState Start = AppState.Meta;

        private readonly LevelDatabase _levels;
        private readonly LevelOrderConfig _order;
        private readonly LevelProgress _progress;
        private readonly LoadingScreenView _loadingScreen;
        private readonly IObjectResolver _resolver;
        private readonly IResourceService _resources;

        public AppFlowController(IControllerFactory controllerFactory, LevelDatabase levels,
            LevelOrderConfig order, LevelProgress progress, LoadingScreenView loadingScreen, IObjectResolver resolver,
            IResourceService resources) : base(controllerFactory)
        {
            _levels = levels;
            _order = order;
            _progress = progress;
            _loadingScreen = loadingScreen;
            _resolver = resolver;
            _resources = resources;
        }

        protected override async UniTask OnFlowAsync(CancellationToken ct)
        {
            var state = Start;
            while (!ct.IsCancellationRequested)
            {
                _loadingScreen.Root.SetActive(true);
                state = state == AppState.Meta
                    ? await RunMetaAsync(ct)
                    : await RunLevelAsync(ct);
            }
        }

        private async UniTask<AppState> RunMetaAsync(CancellationToken ct)
        {
            var args = new MetaSceneArgs(_progress.Index + 1, _progress.Index < _levels.Count);
            // Leaving the method releases the scope and the scene, also on failure and cancellation.
            using var module = await ModuleScope.LoadAsync(_resources, _resolver, MetaSceneController.Scene, InstallerSets.Meta,
                null, ct);
            _loadingScreen.Root.SetActive(false);
            await ExecuteAndWaitResultAsync<MetaSceneController, MetaSceneArgs, MetaResult>(args,
                new ResolverControllerFactory(module.Resolver), ct);
            return AppState.Level;
        }

        private async UniTask<AppState> RunLevelAsync(CancellationToken ct)
        {
            var number = _progress.Index + 1;
            var homeAfterWin = number >= _order.HomeFromLevel || number >= _levels.Count;
            // Every round has its own seed, a retry too. It is logged, so that a round can be repeated.
            var seed = Guid.NewGuid().GetHashCode();
            Debug.Log($"Round started: level {number}, seed {seed}");
            var args = new LevelSceneArgs(_levels.Get(_progress.Index), number, homeAfterWin, seed);
            using var module = await ModuleScope.LoadAsync(_resources, _resolver, LevelSceneController.Scene, InstallerSets.Level,
                builder =>
                {
                    builder.RegisterInstance(args);
                    builder.RegisterInstance(args.Level);
                }, ct);
            _loadingScreen.Root.SetActive(false);
            var result = await ExecuteAndWaitResultAsync<LevelSceneController, LevelSceneArgs, LevelResult>(args,
                new ResolverControllerFactory(module.Resolver), ct);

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
