using UnityEngine;

namespace TreasureHunt.Common
{
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/DefaultSettings")]
    internal sealed class DefaultSettingsAsset : ScriptableObject
    {
        [SerializeField] private bool _sound;
        [SerializeField] private bool _music;
        [SerializeField] private bool _haptics;

        public bool Sound => _sound;
        public bool Music => _music;
        public bool Haptics => _haptics;
    }
}
