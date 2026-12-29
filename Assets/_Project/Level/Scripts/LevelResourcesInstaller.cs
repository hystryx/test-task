using TreasureHunt.ResourceLoading;
using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Level
{
    /// <summary>The addresses behind the resource ids of the module.</summary>
    public sealed class LevelResourcesInstaller : IInstaller
    {
        private const string Content = "Assets/_Project/Level/Content/";

        public void Install(IContainerBuilder builder)
        {
            builder
                .BindResource(LevelResources.LevelScene, Content + "Scenes/Level.unity")
                .BindResource(LevelResources.Chest, Content + "Prefabs/Chest.prefab")
                .BindResource(LevelResources.LevelScreen, Content + "Prefabs/LevelScreen.prefab")
                .BindResource(LevelResources.OpeningLight, Content + "Prefabs/Effects/OpeningLight.prefab")
                .BindResource(LevelResources.FlyingRewardTrail, Content + "Prefabs/Effects/FlyingReward.prefab")
                .BindResource(LevelResources.FlyingRewardIcon, Content + "Prefabs/FlyingRewardIcon.prefab")
                .BindResource(LevelResources.WinEffect, Content + "Prefabs/Effects/Win.prefab")
                .BindResource(LevelResources.DustEffect, Content + "Prefabs/Effects/Dust.prefab")
                .BindResource(LevelResources.SpidersEffect, Content + "Prefabs/Effects/Spiders.prefab")
                .BindResource(LevelResources.WinPopup, Content + "Prefabs/WinPopup.prefab")
                .BindResource(LevelResources.LossPopup, Content + "Prefabs/LossPopup.prefab")
                .BindResource(LevelResources.Levels, Content + "levels.json");
        }
    }
}
