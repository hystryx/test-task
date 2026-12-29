using TreasureHunt.ResourceLoading;
using VContainer;
using VContainer.Unity;

namespace TreasureHunt.Level
{
    /// <summary>The addresses behind the resource ids of the module.</summary>
    public sealed class LevelResourcesInstaller : IInstaller
    {
        public const string ScenePath = "Assets/_Project/Level/Content/Scenes/Level.unity";
        public const string ChestPath = "Assets/_Project/Level/Content/Prefabs/Chest.prefab";
        internal const string ScreenPath = "Assets/_Project/Level/Content/Prefabs/LevelScreen.prefab";
        internal const string LightEffectPath = "Assets/_Project/Level/Content/Prefabs/Effects/OpeningLight.prefab";
        internal const string TrailEffectPath = "Assets/_Project/Level/Content/Prefabs/Effects/FlyingReward.prefab";
        internal const string IconPath = "Assets/_Project/Level/Content/Prefabs/FlyingRewardIcon.prefab";
        internal const string WinEffectPath = "Assets/_Project/Level/Content/Prefabs/Effects/Win.prefab";
        internal const string DustEffectPath = "Assets/_Project/Level/Content/Prefabs/Effects/Dust.prefab";
        internal const string SpidersEffectPath = "Assets/_Project/Level/Content/Prefabs/Effects/Spiders.prefab";
        internal const string WinPopupPath = "Assets/_Project/Level/Content/Prefabs/WinPopup.prefab";
        internal const string LossPopupPath = "Assets/_Project/Level/Content/Prefabs/LossPopup.prefab";
        public const string LevelsPath = "Assets/_Project/Level/Content/levels.json";

        public void Install(IContainerBuilder builder)
        {
            builder.BindResource(LevelSceneController.Scene, ScenePath);
            builder.BindResource(LevelSceneController.Chest, ChestPath);
            builder.BindResource(LevelSceneController.Screen, ScreenPath);
            builder.BindResource(ChestOpeningController.LightEffect, LightEffectPath);
            builder.BindResource(GrantRewardVisualController.TrailEffect, TrailEffectPath);
            builder.BindResource(GrantRewardVisualController.Icon, IconPath);
            builder.BindResource(OpenChestVisualController.WinEffect, WinEffectPath);
            builder.BindResource(OpenChestVisualController.DustEffect, DustEffectPath);
            builder.BindResource(OpenChestVisualController.SpidersEffect, SpidersEffectPath);
            builder.BindResource(RoundResultPopupController.WinPopup, WinPopupPath);
            builder.BindResource(RoundResultPopupController.LossPopup, LossPopupPath);
            builder.BindResource(JsonLevelSource.Levels, LevelsPath);
        }
    }
}
