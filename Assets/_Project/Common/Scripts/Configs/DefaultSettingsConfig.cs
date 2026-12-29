using UnityEngine;

namespace TreasureHunt.Common
{
    /// <summary>Toggle values for what is missing in the save.</summary>
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/DefaultSettings")]
    public sealed class DefaultSettingsConfig : ScriptableObject
    {
        [SerializeField] private bool _sound;
        [SerializeField] private bool _music;
        [SerializeField] private bool _haptics;

        public bool IsEnabled(SettingId id) => id switch
        {
            SettingId.Sound => _sound,
            SettingId.Music => _music,
            _ => _haptics
        };
    }
}
