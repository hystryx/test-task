using UnityEngine;

namespace TreasureHunt.Level
{
    internal static class EffectPlacement
    {
        /// <summary>Puts the effect at the position and scale of the chest.</summary>
        public static void PlaceAt(this EffectView effect, Transform chest)
        {
            effect.transform.position = chest.position;
            effect.transform.localScale = chest.localScale;
        }
    }
}
