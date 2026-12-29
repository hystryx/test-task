using UnityEngine;

namespace TreasureHunt.Feedback
{
    /// <summary>How loud the sounds are and how long the device vibrates.</summary>
    [CreateAssetMenu(menuName = "Treasure Hunt/Configs/Feedback")]
    public sealed class FeedbackConfig : ScriptableObject
    {
        [SerializeField] private float _musicVolume;
        [SerializeField] private float _soundVolume;
        [SerializeField] private int _openMilliseconds;
        [SerializeField] private int _resultMilliseconds;

        public float MusicVolume => _musicVolume;
        public float SoundVolume => _soundVolume;
        public int OpenMilliseconds => _openMilliseconds;
        public int ResultMilliseconds => _resultMilliseconds;
    }
}
