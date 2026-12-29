using MessagePipe;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Level;

namespace TreasureHunt.Feedback
{
    /// <summary>A short vibration on an opened chest, a longer one on the end of a round.</summary>
    internal sealed class HapticsController : ControllerBase<FeedbackArgs>
    {
        private readonly ISettings _settings;
        private readonly IHaptics _haptics;
        private readonly ISubscriber<VisualCommandStartedMessage> _started;

        public HapticsController(IControllerFactory controllerFactory, ISettings settings, IHaptics haptics,
            ISubscriber<VisualCommandStartedMessage> started) : base(controllerFactory)
        {
            _settings = settings;
            _haptics = haptics;
            _started = started;
        }

        protected override void OnStart() =>
            _started.Subscribe(message => OnStarted(message.Command)).AddDisposables(this);

        private void OnStarted(ICommand command)
        {
            if (!_settings.IsEnabled(SettingId.Haptics))
            {
                return;
            }

            if (command is OpenChestCommand)
            {
                _haptics.Vibrate(Args.Config.OpenMilliseconds);
            }
            else if (command is FinishRoundCommand)
            {
                _haptics.Vibrate(Args.Config.ResultMilliseconds);
            }
        }
    }
}
