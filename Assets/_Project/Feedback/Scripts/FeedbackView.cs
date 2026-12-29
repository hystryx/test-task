using UnityEngine;

namespace TreasureHunt.Feedback
{
    /// <summary>One source per sound, so that sounds do not cut each other.</summary>
    public sealed class FeedbackView : MonoBehaviour
    {
        [SerializeField] private AudioSource _music;
        [SerializeField] private AudioSource _buttonClick;
        [SerializeField] private AudioSource _chestOpen;
        [SerializeField] private AudioSource _chestOpenCancel;
        [SerializeField] private AudioSource _coinReward;
        [SerializeField] private AudioSource _win;
        [SerializeField] private AudioSource _loss;

        public AudioSource Music => _music;
        public AudioSource ButtonClick => _buttonClick;
        public AudioSource ChestOpen => _chestOpen;
        public AudioSource ChestOpenCancel => _chestOpenCancel;
        public AudioSource CoinReward => _coinReward;
        public AudioSource Win => _win;
        public AudioSource Loss => _loss;
    }
}
