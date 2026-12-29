namespace TreasureHunt.Common
{
    /// <summary>How the settings popup appears and disappears.</summary>
    public sealed class SettingsPopupConfig
    {
        public const string ConfigKey = "Assets/_Project/Common/Content/Configs/SettingsPopup.asset";

        public SettingsPopupConfig(float animationSeconds, float hiddenScale)
        {
            AnimationSeconds = animationSeconds;
            HiddenScale = hiddenScale;
        }

        public float AnimationSeconds { get; }
        public float HiddenScale { get; }
    }
}
