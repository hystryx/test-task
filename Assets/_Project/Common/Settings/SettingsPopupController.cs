using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Common
{
    public readonly struct SettingsPopupArgs
    {
        public SettingsPopupArgs(bool canLeave)
        {
            CanLeave = canLeave;
        }

        public bool CanLeave { get; }
    }

    public enum SettingsPopupResult
    {
        Closed,
        LeaveToHome
    }

    /// <summary>Opens the popup in the current scene. Time.timeScale belongs to the caller.</summary>
    public sealed class SettingsPopupController : ControllerWithResultBase<SettingsPopupArgs, SettingsPopupResult>
    {
        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private readonly ISettings _settings;

        public SettingsPopupController(IControllerFactory controllerFactory, IResourceService resources,
            SceneRootView scene, ISettings settings) : base(controllerFactory)
        {
            _resources = resources;
            _scene = scene;
            _settings = settings;
        }

        protected override async UniTask OnFlowAsync(CancellationToken cancellationToken)
        {
            var popup = await _resources.InstantiateAsync<SettingsPopupView>(CommonAssets.SettingsPopup,
                _scene.PopupRoot, cancellationToken);
            AddDisposable(popup);
            var view = popup.Value;

            Execute<SafeAreaController, SafeAreaView>(view.SafeArea);
            view.HomeButton.gameObject.SetActive(Args.CanLeave);
            foreach (SettingId id in Enum.GetValues(typeof(SettingId)))
                view.ToggleOf(id).SetIsOnWithoutNotify(_settings.IsEnabled(id));

            view.Toggled += _settings.SetEnabled;
            view.CloseClicked += () => Complete(SettingsPopupResult.Closed);
            view.HomeClicked += () => Complete(SettingsPopupResult.LeaveToHome);
        }
    }
}
