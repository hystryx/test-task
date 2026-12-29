using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TreasureHunt.Level
{
    /// <summary>World object: needs a Collider2D and a Physics2DRaycaster on the camera to be tapped.</summary>
    public sealed class ChestView : MonoBehaviour, IPointerClickHandler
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

        public event Action Clicked;

        public Animator Animator => _animator;
        public Transform RewardOrigin => _rewardOrigin;

        void IPointerClickHandler.OnPointerClick(PointerEventData eventData) => Clicked?.Invoke();
    }
}
