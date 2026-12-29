using System;
using System.Collections.Generic;
using Playtika.Controllers;
using TreasureHunt.Common;
using TreasureHunt.Wallet;

namespace TreasureHunt.Level
{
    /// <summary>What the controllers of one round screen share. Filled by LevelSceneController.</summary>
    public sealed class RoundScreen
    {
        internal LevelView View { get; set; }
        internal bool HomeAfterWin { get; set; }
        /// <summary>The balances the counters show: a reward is added when it lands.</summary>
        internal Dictionary<Currency, long> ShownBalances { get; } = new();
        /// <summary>The rewards of the chest revealed last.</summary>
        internal List<Reward> LastRewards { get; } = new();
        /// <summary>The round screen: it disposes what has to outlive a visual controller.</summary>
        internal ControllerBase Owner { get; set; }
        /// <summary>Keeps a popup inside the safe area as long as the round screen lives.</summary>
        internal Action<SafeAreaView> FitSafeArea { get; set; }
        /// <summary>Completes the round screen.</summary>
        internal Action<LevelResult> Finish { get; set; }
    }
}
