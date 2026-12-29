using System.Runtime.CompilerServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.ResourceLoading;

[assembly: InternalsVisibleTo("TreasureHunt.Meta.Tests")]
[assembly: InternalsVisibleTo("TreasureHunt.Meta.Tests.PlayMode")]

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
        public const string Scene = "Assets/_Project/Meta/Content/Scenes/Meta.unity";
        private const string Home = "Assets/_Project/Meta/Content/Prefabs/HomeScreen.prefab";

        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private bool _settingsOpen;
        private bool _started;

        public MetaSceneController(IControllerFactory controllerFactory, IResourceService resources,
            SceneRootView scene) : base(controllerFactory)
        {
            _resources = resources;
            _scene = scene;
        }

        protected override async UniTask OnFlowAsync(CancellationToken ct)
        {
            var screen = await _resources.InstantiateAsync<HomeView>(Home, _scene.ScreenRoot,
                ct).AddDisposables(this);
            var view = screen.Value;

            view.LevelText.text = $"Level {Args.LevelNumber}";
            view.LevelText.gameObject.SetActive(Args.HasLevel);
            view.StartButton.gameObject.SetActive(Args.HasLevel);
            view.ComingSoon.SetActive(!Args.HasLevel);
            view.StartButton.Subscribe(Start).AddDisposables(this);
            view.SettingsButton.Subscribe(() => OpenSettingsAsync(ct).Forget()).AddDisposables(this);
            Execute<SafeAreaController, SafeAreaView>(view.SafeArea);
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
