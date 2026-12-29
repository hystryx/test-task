using MessagePipe;
using Playtika.Controllers;
using TreasureHunt.Wallet;

namespace TreasureHunt.Common
{
    public readonly struct CurrencyCountersArgs
    {
        /// <param name="view">The counters to drive.</param>
        /// <param name="followsWallet">False: after the start balances the caller sets the texts itself.</param>
        public CurrencyCountersArgs(CurrencyCountersView view, bool followsWallet)
        {
            View = view;
            FollowsWallet = followsWallet;
        }

        public CurrencyCountersView View { get; }
        public bool FollowsWallet { get; }
    }

    /// <summary>Shows the wallet balances, then follows the wallet until stopped, if asked to.</summary>
    public sealed class CurrencyCountersController : ControllerBase<CurrencyCountersArgs>
    {
        private readonly IWallet _wallet;
        private readonly ISubscriber<BalanceChangedMessage> _changed;

        public CurrencyCountersController(IControllerFactory controllerFactory, IWallet wallet,
            ISubscriber<BalanceChangedMessage> changed) : base(controllerFactory)
        {
            _wallet = wallet;
            _changed = changed;
        }

        protected override void OnStart()
        {
            foreach (var counter in Args.View.Counters)
            {
                Show(counter.CurrencyId, _wallet.GetBalance(counter.CurrencyId));
            }

            if (Args.FollowsWallet)
            {
                _changed.Subscribe(message => Show(message.CurrencyId, message.Balance)).AddDisposables(this);
            }
        }

        private void Show(string currencyId, long balance)
        {
            foreach (var counter in Args.View.Counters)
            {
                if (counter.CurrencyId == currencyId)
                {
                    counter.Amount.text = balance.ToString();
                }
            }
        }
    }
}
