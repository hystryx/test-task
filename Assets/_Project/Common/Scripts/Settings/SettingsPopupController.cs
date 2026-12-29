using System;
using System.Threading;
using Cysharp.Threading.Tasks;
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
        private const float AnimationSeconds = 0.15f;
        private const float HiddenScale = 0.85f;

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
            var closing = new UniTaskCompletionSource<SettingsPopupResult>();
            view.CloseClicked += () => closing.TrySetResult(SettingsPopupResult.Closed);
            view.HomeClicked += () => closing.TrySetResult(SettingsPopupResult.LeaveToHome);

            var opening = AnimateAsync(view, 0f, 1f, cancellationToken).Preserve();
            var result = await closing.Task.AttachExternalCancellation(cancellationToken);
            await opening;
            view.Group.interactable = false;
            await AnimateAsync(view, 1f, 0f, cancellationToken);
            Complete(result);
        }

        private static async UniTask AnimateAsync(SettingsPopupView view, float from, float to,
            CancellationToken cancellationToken)
        {
            for (var time = 0f; time < AnimationSeconds; time += Time.unscaledDeltaTime)
            {
                Apply(view, Mathf.Lerp(from, to, time / AnimationSeconds));
                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
            }

            Apply(view, to);
        }

        private static void Apply(SettingsPopupView view, float shown)
        {
            view.Group.alpha = shown;
            view.Panel.localScale = Vector3.one * Mathf.Lerp(HiddenScale, 1f, shown);
        }
    }
}
