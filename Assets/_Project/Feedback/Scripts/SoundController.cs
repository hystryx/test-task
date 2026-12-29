using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Level;
using TreasureHunt.ResourceLoading;
using UnityEngine;

namespace TreasureHunt.Feedback
{
    /// <summary>A sound for every event. The Sound toggle mutes them all at once.</summary>
    internal sealed class SoundController : ControllerBase<FeedbackArgs>
    {
        private readonly IResourceService _resources;
        private readonly ISettings _settings;
        private readonly IAudioOutput _output;
        private readonly ISubscriber<SettingChangedMessage> _changed;
        private readonly ISubscriber<ButtonClickedMessage> _clicked;
        private readonly ISubscriber<ChestOpeningCancelledMessage> _cancelled;
        private readonly ISubscriber<VisualCommandStartedMessage> _started;
        private readonly ISubscriber<VisualCommandFinishedMessage> _finished;

        public SoundController(IControllerFactory controllerFactory, IResourceService resources, ISettings settings,
            IAudioOutput output, ISubscriber<SettingChangedMessage> changed,
            ISubscriber<ButtonClickedMessage> clicked, ISubscriber<ChestOpeningCancelledMessage> cancelled,
            ISubscriber<VisualCommandStartedMessage> started,
            ISubscriber<VisualCommandFinishedMessage> finished) : base(controllerFactory)
        {
            _resources = resources;
            _settings = settings;
            _output = output;
            _changed = changed;
            _clicked = clicked;
            _cancelled = cancelled;
            _started = started;
            _finished = finished;
        }

        protected override void OnStart() => LoadAndListenAsync(CancellationToken).Forget();

        private async UniTaskVoid LoadAndListenAsync(CancellationToken ct)
        {
            var view = Args.View;
            await UniTask.WhenAll(
                LoadAsync(view.ButtonClick, FeedbackResources.ButtonClick, ct),
                LoadAsync(view.ChestOpen, FeedbackResources.ChestOpen, ct),
                LoadAsync(view.ChestOpenCancel, FeedbackResources.ChestOpenCancel, ct),
                LoadAsync(view.CoinReward, FeedbackResources.CoinReward, ct),
                LoadAsync(view.Win, FeedbackResources.Win, ct),
                LoadAsync(view.Loss, FeedbackResources.Loss, ct));

            Mute(!_settings.IsEnabled(SettingId.Sound));
            _changed.Subscribe(message =>
            {
                if (message.Id == SettingId.Sound)
                {
                    Mute(!message.Enabled);
                }
            }).AddDisposables(this);
            _clicked.Subscribe(_ => _output.Play(view.ButtonClick)).AddDisposables(this);
            _cancelled.Subscribe(_ => _output.Play(view.ChestOpenCancel)).AddDisposables(this);
            _started.Subscribe(message => OnStarted(message.Command)).AddDisposables(this);
            _finished.Subscribe(OnFinished).AddDisposables(this);
        }

        private async UniTask LoadAsync(AudioSource source, string key, CancellationToken ct)
        {
            var clip = await _resources.LoadAssetAsync<AudioClip>(key, ct).AddDisposables(this);
            source.clip = clip.Value;
            source.volume = Args.Config.SoundVolume;
        }

        private void OnStarted(ICommand command)
        {
            if (command is OpenChestCommand)
            {
                _output.Play(Args.View.ChestOpen);
            }
            else if (command is FinishRoundCommand finish)
            {
                _output.Play(finish.Result == RoundPhase.Won ? Args.View.Win : Args.View.Loss);
            }
        }

        /// <summary>The coins sound when the reward has reached the counter.</summary>
        private void OnFinished(VisualCommandFinishedMessage message)
        {
            if (message.Command is GrantRewardCommand && message.Outcome == VisualOutcome.Completed)
            {
                _output.Play(Args.View.CoinReward);
            }
        }

        private void Mute(bool mute)
        {
            var view = Args.View;
            view.ButtonClick.mute = mute;
            view.ChestOpen.mute = mute;
            view.ChestOpenCancel.mute = mute;
            view.CoinReward.mute = mute;
            view.Win.mute = mute;
            view.Loss.mute = mute;
        }
    }
}
