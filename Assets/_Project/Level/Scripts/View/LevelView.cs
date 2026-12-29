using System.Collections.Generic;
using TreasureHunt.Common;
using UnityEngine;

namespace TreasureHunt.Level
{
    public sealed class LevelView : MonoBehaviour
    {
        [SerializeField] private SafeAreaView _safeArea;
        [SerializeField] private LevelHudView _hud;
        [SerializeField] private RectTransform _chestArea;

        public SafeAreaView SafeArea => _safeArea;
        public LevelHudView Hud => _hud;
        public RectTransform ChestArea => _chestArea;
        /// <summary>Chests of the current round, in index order. Set by the controller that creates them.</summary>
        public IReadOnlyList<ChestView> Chests { get; internal set; }
    }
}
