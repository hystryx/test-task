using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.ResourceLoading;
using UnityEngine;

namespace TreasureHunt.Feedback
{
    /// <summary>Plays the music loop; the Music toggle only mutes it, so it goes on from where it is.</summary>
    internal sealed class MusicController : ControllerBase<FeedbackArgs>
    {
        private readonly IResourceService _resources;
        private readonly ISettings _settings;
        private readonly IAudioOutput _output;
        private readonly ISubscriber<SettingChangedMessage> _changed;

        public MusicController(IControllerFactory controllerFactory, IResourceService resources, ISettings settings,
            IAudioOutput output, ISubscriber<SettingChangedMessage> changed) : base(controllerFactory)
        {
            _resources = resources;
            _settings = settings;
            _output = output;
            _changed = changed;
        }

        protected override void OnStart()
        {
            var source = Args.View.Music;
            source.volume = Args.Config.MusicVolume;
            source.mute = !_settings.IsEnabled(SettingId.Music);
            _changed.Subscribe(message =>
            {
                if (message.Id == SettingId.Music)
                {
                    source.mute = !message.Enabled;
                }
            }).AddDisposables(this);
            PlayAsync(source, CancellationToken).Forget();
        }

        private async UniTaskVoid PlayAsync(AudioSource source, CancellationToken ct)
        {
            var clip = await _resources.LoadAssetAsync<AudioClip>(FeedbackResources.Music, ct).AddDisposables(this);
            source.clip = clip.Value;
            _output.Play(source);
        }
    }
}
