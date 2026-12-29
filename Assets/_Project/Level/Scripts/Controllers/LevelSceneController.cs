using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.ResourceLoading;
using TreasureHunt.Wallet;
using UnityEngine;
using UnityEngine.Pool;
using ZLinq;
using Random = System.Random;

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
        public LevelSceneArgs(LevelData level, int levelNumber, bool homeAfterWin, int seed)
        {
            Level = level;
            LevelNumber = levelNumber;
            HomeAfterWin = homeAfterWin;
            Seed = seed;
        }

        public LevelData Level { get; }
        public int LevelNumber { get; }
        /// <summary>The win button reads Home instead of Continue.</summary>
        public bool HomeAfterWin { get; }
        /// <summary>Of the random of this round.</summary>
        public int Seed { get; }
    }

    /// <summary>
    /// The round screen: sets up the view and runs its controllers.
    /// Completes with Lost on Retry, Won on Continue or Home, Left on leaving through settings.
    /// </summary>
    public sealed class LevelSceneController : ControllerWithResultBase<LevelSceneArgs, LevelResult>
    {
        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private readonly RoundModel _model;
        private readonly IWallet _wallet;
        private readonly RoundScreen _screen;
        private readonly IPublisher<ButtonClickedMessage> _clicks;
        private bool _settingsOpen;

        public LevelSceneController(IControllerFactory controllerFactory, IResourceService resources,
            SceneRootView scene, RoundModel model, IWallet wallet, RoundScreen screen,
            IPublisher<ButtonClickedMessage> clicks)
            : base(controllerFactory)
        {
            _resources = resources;
            _scene = scene;
            _model = model;
            _wallet = wallet;
            _screen = screen;
            _clicks = clicks;
        }

        protected override async UniTask OnFlowAsync(CancellationToken ct)
        {
            var random = new Random(Args.Seed);
            _model.Start(CreateState(Args.Level, random), random);

            var screenLoading = _resources
                .InstantiateAsync<LevelView>(LevelResources.LevelScreen, _scene.ScreenRoot, ct)
                .AddDisposables(this);
            UniTask<IResource<ChestView>[]> chestsLoading;
            // WhenAll copies the tasks at once, so the list is free again right after the call.
            using (ListPool<UniTask<IResource<ChestView>>>.Get(out var loading))
            {
                for (var i = 0; i < Args.Level.Chests; i++)
                {
                    loading.Add(_resources.InstantiateAsync<ChestView>(LevelResources.Chest, _scene.WorldRoot, ct)
                        .AddDisposables(this));
                }

                chestsLoading = UniTask.WhenAll(loading);
            }

            var (screen, loaded) = await UniTask.WhenAll(screenLoading, chestsLoading);
            var view = screen.Value;
            var chests = new ChestView[loaded.Length];
            for (var i = 0; i < chests.Length; i++)
            {
                chests[i] = loaded[i].Value;
                // The loads may finish in any order.
                chests[i].transform.SetAsLastSibling();
            }

            view.Chests = chests;
            view.Hud.LevelText.text = $"Level {Args.LevelNumber}";
            view.Hud.AttemptsText.text = SpendAttemptVisualController.Format(_model.Current.AttemptsLeft);
            view.Hud.SettingsButton.Subscribe(() => OpenSettingsAsync(ct).Forget(), _clicks).AddDisposables(this);

            _screen.View = view;
            _screen.HomeAfterWin = Args.HomeAfterWin;
            foreach (var counter in view.Hud.Counters.Counters)
            {
                _screen.ShownBalances[counter.Currency] = _wallet.GetBalance(counter.Currency);
            }

            Execute<CurrencyCountersController, CurrencyCountersArgs>(
                new CurrencyCountersArgs(view.Hud.Counters, false));
            Execute<ChestLayoutController, LevelView>(view);
            Execute<VisualPlaybackController>();
            Execute<LevelInputController, LevelView>(view);

            var phase = await _screen.Finished.Task.AttachExternalCancellation(ct);
            Complete(await ExecuteAndWaitResultAsync<RoundResultPopupController, RoundPhase, LevelResult>(phase, ct));
        }

        /// <summary>The same level, seed and order of opened chests give the same round.</summary>
        internal static RoundState CreateState(LevelData level, Random random) =>
            new(ValueEnumerable.Repeat(ChestState.Closed, level.Chests).ToArray(), level.Attempts,
                random.Next(level.Chests), RoundPhase.Playing);

        protected override void OnStop() => Time.timeScale = 1f;

        private async UniTaskVoid OpenSettingsAsync(CancellationToken ct)
        {
            if (_settingsOpen)
            {
                return;
            }
            _settingsOpen = true;
            Time.timeScale = 0f;
            // A round that has ended cannot be left: the popup offers Home only while it is played.
            var result = await ExecuteAndWaitResultAsync<SettingsPopupController, SettingsPopupArgs,
                SettingsPopupResult>(new SettingsPopupArgs(_model.Current.Phase == RoundPhase.Playing), ct);
            Time.timeScale = 1f;
            _settingsOpen = false;
            if (result == SettingsPopupResult.LeaveToHome)
            {
                Complete(LevelResult.Left);
            }
        }
    }
}
