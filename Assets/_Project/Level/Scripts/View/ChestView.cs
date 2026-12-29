using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Level
{
    /// <summary>World object: needs a Collider2D and a Physics2DRaycaster on the camera to be tapped.</summary>
    public sealed class ChestView : MonoBehaviour
    {
        /// <summary>The states and the parameter of the chest animator.</summary>
        public const string Closed = "Closed";
        public const string Opening = "Opening";
        public const string Closing = "Closing";
        public const string Opened = "Opened";
        public const string Winning = "Winning";
        public const string OpeningSpeed = "OpeningSpeed";

        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _rewardOrigin;
        [SerializeField] private Button _button;
        [SerializeField] private SpriteRenderer[] _contents;

        public Animator Animator => _animator;
        public Transform RewardOrigin => _rewardOrigin;
        public Button Button => _button;
        /// <summary>The pile inside the open chest: its pictures are those of the reward.</summary>
        public SpriteRenderer[] Contents => _contents;
    }
}
