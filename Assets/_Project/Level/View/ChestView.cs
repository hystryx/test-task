using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TreasureHunt.Level
{
    /// <summary>World object: needs a Collider2D and a Physics2DRaycaster on the camera to be tapped.</summary>
    public sealed class ChestView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _rewardOrigin;

        public event Action Clicked;

        public Animator Animator => _animator;
        public Transform RewardOrigin => _rewardOrigin;

        void IPointerClickHandler.OnPointerClick(PointerEventData eventData) => Clicked?.Invoke();
    }
}
