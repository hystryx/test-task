using System.Runtime.CompilerServices;
using TreasureHunt.Config;
using TreasureHunt.ResourceLoading;
using VContainer;
using VContainer.Unity;

[assembly: InternalsVisibleTo("TreasureHunt.Feedback.Tests.PlayMode")]

namespace TreasureHunt.Feedback
{
    /// <summary>Sound, music and haptics: their resources, config and outputs.</summary>
    public sealed class FeedbackInstaller : IInstaller
    {
        private const string Content = "Assets/_Project/Feedback/Content/";

        public void Install(IContainerBuilder builder)
        {
            builder.Register<IAudioOutput, AudioSourceOutput>(Lifetime.Singleton);
            builder.Register<IHaptics, DeviceHaptics>(Lifetime.Singleton);
            builder.BindConfig<FeedbackConfig>(Content + "Configs/Feedback.asset");
            builder
                .BindResource(FeedbackResources.View, Content + "Prefabs/Feedback.prefab")
                .BindResource(FeedbackResources.Music, Content + "Audio/MusicLoop.ogg")
                .BindResource(FeedbackResources.ButtonClick, Content + "Audio/ButtonClick.ogg")
                .BindResource(FeedbackResources.ChestOpen, Content + "Audio/ChestOpen.ogg")
                .BindResource(FeedbackResources.ChestOpenCancel, Content + "Audio/ChestOpenCancel.ogg")
                .BindResource(FeedbackResources.CoinReward, Content + "Audio/CoinReward.ogg")
                .BindResource(FeedbackResources.Win, Content + "Audio/Win.ogg")
                .BindResource(FeedbackResources.Loss, Content + "Audio/Loss.ogg");
        }
    }
}
