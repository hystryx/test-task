using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Meta
{
    public enum MetaResult
    {
        StartRequested
    }

    public readonly struct MetaSceneArgs
    {
        public MetaSceneArgs(int levelNumber, bool hasLevel)
        {
            LevelNumber = levelNumber;
            HasLevel = hasLevel;
        }

        public int LevelNumber { get; }
        /// <summary>False after the last level: Coming soon.</summary>
        public bool HasLevel { get; }
    }

    /// <summary>Home: counters, settings, the current level and the start button. Completes once.</summary>
    public sealed class MetaSceneController : ControllerWithResultBase<MetaSceneArgs, MetaResult>
    {
        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private readonly IPublisher<ButtonClickedMessage> _clicks;
        private bool _settingsOpen;
        private bool _started;

        public MetaSceneController(IControllerFactory controllerFactory, IResourceService resources,
            SceneRootView scene, IPublisher<ButtonClickedMessage> clicks) : base(controllerFactory)
        {
            _resources = resources;
            _scene = scene;
            _clicks = clicks;
        }

        protected override async UniTask OnFlowAsync(CancellationToken ct)
        {
            var screen = await _resources.InstantiateAsync<HomeView>(MetaResources.HomeScreen, _scene.ScreenRoot,
                ct).AddDisposables(this);
            var view = screen.Value;

            view.LevelText.text = $"Level {Args.LevelNumber}";
            view.LevelText.gameObject.SetActive(Args.HasLevel);
            view.StartButton.gameObject.SetActive(Args.HasLevel);
            view.ComingSoon.SetActive(!Args.HasLevel);
            view.StartButton.Subscribe(Start, _clicks).AddDisposables(this);
            view.SettingsButton.Subscribe(() => OpenSettingsAsync(ct).Forget(), _clicks).AddDisposables(this);
            Execute<CurrencyCountersController, CurrencyCountersArgs>(new CurrencyCountersArgs(view.Counters, true));
        }

        private void Start()
        {
            if (_started || !Args.HasLevel)
            {
                return;
            }
            _started = true;
            Complete(MetaResult.StartRequested);
        }

        private async UniTaskVoid OpenSettingsAsync(CancellationToken ct)
        {
            if (_settingsOpen || _started)
            {
                return;
            }
            _settingsOpen = true;
            await ExecuteAndWaitResultAsync<SettingsPopupController, SettingsPopupArgs, SettingsPopupResult>(
                new SettingsPopupArgs(false), ct);
            _settingsOpen = false;
        }
    }
}
