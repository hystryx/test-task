using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;

namespace TreasureHunt.Feedback
{
    /// <summary>Lives as long as the app: loads the sources and runs music, sounds and haptics.</summary>
    public sealed class FeedbackController : ControllerBase
    {
        private readonly IResourceService _resources;
        private readonly IConfigService _configs;

        public FeedbackController(IControllerFactory controllerFactory, IResourceService resources,
            IConfigService configs) : base(controllerFactory)
        {
            _resources = resources;
            _configs = configs;
        }

        protected override void OnStart() => RunAsync(CancellationToken).Forget();

        private async UniTaskVoid RunAsync(CancellationToken ct)
        {
            var config = await _configs.LoadAsync<FeedbackConfig>(ct);
            var view = await _resources.InstantiateAsync<FeedbackView>(FeedbackResources.View, null, ct)
                .AddDisposables(this);
            var args = new FeedbackArgs(view.Value, config);
            Execute<MusicController, FeedbackArgs>(args);
            Execute<SoundController, FeedbackArgs>(args);
            Execute<HapticsController, FeedbackArgs>(args);
        }
    }

    internal readonly struct FeedbackArgs
    {
        public FeedbackArgs(FeedbackView view, FeedbackConfig config)
        {
            View = view;
            Config = config;
        }

        public FeedbackView View { get; }
        public FeedbackConfig Config { get; }
    }
}
