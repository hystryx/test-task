using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.ResourceLoading;
using UnityEngine;

namespace TreasureHunt.Level
{
    public enum LevelResult
    {
        Won,
        Lost,
        Left
    }

    public readonly struct LevelSceneArgs
    {
        public LevelSceneArgs(LevelData level, int levelNumber, bool homeAfterWin)
        {
            Level = level;
            LevelNumber = levelNumber;
            HomeAfterWin = homeAfterWin;
        }

        public LevelData Level { get; }
        public int LevelNumber { get; }
        /// <summary>The win button reads Home instead of Continue.</summary>
        public bool HomeAfterWin { get; }
    }

    /// <summary>
    /// Placeholder round screen: a tap opens at once, chests stay in a plain grid.
    /// Completes with Lost on Retry and with Won on Continue or Home.
    /// </summary>
    public sealed class LevelSceneController : ControllerWithResultBase<LevelSceneArgs, LevelResult>
    {
        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private readonly RoundModel _model;
        private readonly RoundRequestHandler _handler;
        private readonly VisualCommandRunner _runner;
        private LevelView _view;
        private bool _finished;
        private bool _settingsOpen;

        public LevelSceneController(IControllerFactory controllerFactory, IResourceService resources,
            SceneRootView scene, RoundModel model, RoundRequestHandler handler, VisualCommandRunner runner)
            : base(controllerFactory)
        {
            _resources = resources;
            _scene = scene;
            _model = model;
            _handler = handler;
            _runner = runner;
        }

        protected override async UniTask OnFlowAsync(CancellationToken cancellationToken)
        {
            var screen = await _resources.InstantiateAsync<LevelView>(LevelAssets.Screen, _scene.ScreenRoot,
                cancellationToken);
            AddDisposable(screen);
            _view = screen.Value;

            var chests = new ChestView[Args.Level.Chests];
            for (var i = 0; i < chests.Length; i++)
            {
                var chest = await _resources.InstantiateAsync<ChestView>(LevelAssets.Chest, _scene.WorldRoot,
                    cancellationToken);
                AddDisposable(chest);
                chests[i] = chest.Value;
                chests[i].transform.localPosition = GridPosition(i, chests.Length);
                var index = i;
                chests[i].Clicked += () => OnChestClicked(index);
            }

            _view.Chests = chests;
            _view.Hud.LevelText.text = $"Level {Args.LevelNumber}";
            ShowAttempts();
            _view.Hud.SettingsClicked += () => OpenSettingsAsync(cancellationToken).Forget();
            Execute<SafeAreaController, SafeAreaView>(_view.SafeArea);
            Execute<CurrencyCountersController, CurrencyCountersArgs>(new CurrencyCountersArgs(_view.Hud.Counters));
        }

        protected override void OnStop() => Time.timeScale = 1f;

        private static Vector3 GridPosition(int index, int count)
        {
            const int columns = 3;
            const float step = 1.7f;
            var rows = (count + columns - 1) / columns;
            var x = (index % columns - (columns - 1) / 2f) * step;
            var y = ((rows - 1) / 2f - index / columns) * step;
            return new Vector3(x, y, 0f);
        }

        private void OnChestClicked(int index)
        {
            var chain = _handler.Handle(new OpenChestRequest(index));
            if (chain.Commands.Count == 0) return;

            _runner.Play(chain);
            ShowAttempts();
            var opened = _model.Current.Chests[index] == ChestState.Winning
                ? ChestAnimation.Winning
                : ChestAnimation.Opened;
            _view.Chests[index].Animator.Play(opened);

            if (_model.Current.Phase != RoundPhase.Playing && !_finished)
            {
                _finished = true;
                ShowResultAsync(CancellationToken).Forget();
            }
        }

        private void ShowAttempts() => _view.Hud.AttemptsText.text = $"Attempts: {_model.Current.AttemptsLeft}";

        private async UniTaskVoid ShowResultAsync(CancellationToken cancellationToken)
        {
            if (_model.Current.Phase == RoundPhase.Won)
            {
                var popup = await _resources.InstantiateAsync<WinPopupView>(LevelAssets.WinPopup, _scene.PopupRoot,
                    cancellationToken);
                AddDisposable(popup);
                popup.Value.ButtonText.text = Args.HomeAfterWin ? "Home" : "Continue";
                popup.Value.Clicked += () => Complete(LevelResult.Won);
                Execute<SafeAreaController, SafeAreaView>(popup.Value.SafeArea);
            }
            else
            {
                var popup = await _resources.InstantiateAsync<LossPopupView>(LevelAssets.LossPopup, _scene.PopupRoot,
                    cancellationToken);
                AddDisposable(popup);
                popup.Value.RetryClicked += () => Complete(LevelResult.Lost);
                Execute<SafeAreaController, SafeAreaView>(popup.Value.SafeArea);
            }
        }

        private async UniTaskVoid OpenSettingsAsync(CancellationToken cancellationToken)
        {
            if (_settingsOpen) return;
            _settingsOpen = true;
            Time.timeScale = 0f;
            var result = await ExecuteAndWaitResultAsync<SettingsPopupController, SettingsPopupArgs,
                SettingsPopupResult>(new SettingsPopupArgs(true), cancellationToken);
            Time.timeScale = 1f;
            _settingsOpen = false;
            if (result == SettingsPopupResult.LeaveToHome) Complete(LevelResult.Left);
        }
    }
}
