using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using Playtika.Controllers;
using TreasureHunt.ResourceLoading;
using UnityEngine;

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

    /// <summary>
    /// Opens the popup in the current scene. Time.timeScale belongs to the caller: the popup animates on unscaled time.
    /// </summary>
    public sealed class SettingsPopupController : ControllerWithResultBase<SettingsPopupArgs, SettingsPopupResult>
    {
        private readonly IResourceService _resources;
        private readonly SceneRootView _scene;
        private readonly ISettings _settings;
        private readonly SettingsPopupConfig _config;
        private readonly IPublisher<ButtonClickedMessage> _clicks;

        public SettingsPopupController(IControllerFactory controllerFactory, IResourceService resources,
            SceneRootView scene, ISettings settings,
            SettingsPopupConfig config, IPublisher<ButtonClickedMessage> clicks) : base(controllerFactory)
        {
            _resources = resources;
            _scene = scene;
            _settings = settings;
            _config = config;
            _clicks = clicks;
        }

        protected override async UniTask OnFlowAsync(CancellationToken ct)
        {
            var popup = await _resources.InstantiateAsync<SettingsPopupView>(CommonResources.SettingsPopup,
                _scene.PopupRoot, ct).AddDisposables(this);
            var view = popup.Value;

            view.HomeButton.gameObject.SetActive(Args.CanLeave);
            foreach (SettingId id in Enum.GetValues(typeof(SettingId)))
            {
                var toggle = view.ToggleOf(id);
                toggle.SetIsOnWithoutNotify(_settings.IsEnabled(id));
                toggle.Subscribe(enabled =>
                {
                    _settings.SetEnabled(id, enabled);
                    // After the change: switching sounds off is silent, switching them on is heard.
                    _clicks.Publish(new ButtonClickedMessage());
                }).AddDisposables(this);
            }

            var closing = new UniTaskCompletionSource<SettingsPopupResult>();
            view.CloseButton.Subscribe(() => closing.TrySetResult(SettingsPopupResult.Closed), _clicks).AddDisposables(this);
            view.HomeButton.Subscribe(() => closing.TrySetResult(SettingsPopupResult.LeaveToHome), _clicks).AddDisposables(this);

            var opening = AnimateAsync(view, 0f, 1f, ct).Preserve();
            var result = await closing.Task.AttachExternalCancellation(ct);
            await opening;
            view.Group.interactable = false;
            await AnimateAsync(view, 1f, 0f, ct);
            Complete(result);
        }

        private async UniTask AnimateAsync(SettingsPopupView view, float from, float to,
            CancellationToken ct)
        {
            for (var time = 0f; time < _config.AnimationSeconds; time += Time.unscaledDeltaTime)
            {
                Apply(view, Mathf.Lerp(from, to, time / _config.AnimationSeconds));
                await UniTask.Yield(PlayerLoopTiming.Update, ct);
            }

            Apply(view, to);
        }

        private void Apply(SettingsPopupView view, float shown)
        {
            view.Group.alpha = shown;
            view.Panel.localScale = Vector3.one * Mathf.Lerp(_config.HiddenScale, 1f, shown);
        }
    }
}
