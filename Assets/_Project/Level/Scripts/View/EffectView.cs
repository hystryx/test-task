using UnityEngine;

namespace TreasureHunt.Level
{
    public sealed class EffectView : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _particles;

        public ParticleSystem Particles => _particles;
    }
}
