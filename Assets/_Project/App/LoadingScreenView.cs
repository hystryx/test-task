using UnityEngine;

namespace TreasureHunt.App
{
    internal sealed class LoadingScreenView : MonoBehaviour
    {
        [SerializeField] private GameObject _root;

        public GameObject Root => _root;
    }
}
