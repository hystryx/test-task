using System;
using MessagePipe;
using Playtika.Controllers;
using TreasureHunt.Wallet;

namespace TreasureHunt.Common
{
    public readonly struct CurrencyCountersArgs
    {
        /// <param name="view">The counters to drive.</param>
        /// <param name="manual">Null: the counters follow the wallet. Otherwise they change only through it.</param>
        public CurrencyCountersArgs(CurrencyCountersView view, CurrencyCounterUpdates manual = null)
        {
            View = view;
            Manual = manual;
        }

        public CurrencyCountersView View { get; }
        public CurrencyCounterUpdates Manual { get; }
    }

    /// <summary>Updates counters by hand, as the round does when a reward lands.</summary>
    public sealed class CurrencyCounterUpdates
    {
        public event Action<string, long> Shown;

        public void Show(string currencyId, long balance) => Shown?.Invoke(currencyId, balance);
    }

    /// <summary>Shows the wallet balances, then follows the wallet or the manual updates until stopped.</summary>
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

            var manual = Args.Manual;
            if (manual == null)
            {
                AddDisposable(_changed.Subscribe(message => Show(message.CurrencyId, message.Balance)));
            }
            else
            {
                manual.Shown += Show;
            }
        }

        protected override void OnStop()
        {
            if (Args.Manual != null)
            {
                Args.Manual.Shown -= Show;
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
