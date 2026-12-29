using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TreasureHunt.Common;
using TreasureHunt.Wallet;
using ZLinq;

namespace TreasureHunt.Level
{
    /// <summary>What the controllers of one round screen share. Filled by LevelSceneController.</summary>
    public sealed class RoundScreen
    {
        internal LevelView View { get; set; }
        internal bool HomeAfterWin { get; set; }
        /// <summary>The balances the counters show: a reward is added when it lands.</summary>
        internal Dictionary<Currency, long> ShownBalances { get; } = new();
        /// <summary>What the winning chest held.</summary>
        internal Reward Won { get; set; }
        /// <summary>The picture of a currency, taken from its counter. Null for a currency without a counter.</summary>
        internal CurrencyCounterView Counter(Currency currency) => View.Hud.Counters.Counters.AsValueEnumerable()
            .FirstOrDefault(counter => counter.Currency.Equals(currency));
        /// <summary>The applied commands waiting to be shown.</summary>
        internal Channel<CommandChain> Chains { get; } = Channel.CreateSingleConsumerUnbounded<CommandChain>();
        /// <summary>Set when the end of the round has been reached by the visuals.</summary>
        internal UniTaskCompletionSource<RoundPhase> Finished { get; } = new();
    }
}
