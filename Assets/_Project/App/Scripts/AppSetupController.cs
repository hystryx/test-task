using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Wallet;

namespace TreasureHunt.App
{
    /// <summary>Prepares the data parts of the app scope before the app flow starts.</summary>
    internal sealed class AppSetupController : ControllerWithResultBase
    {
        private readonly IWallet _wallet;

        public AppSetupController(IControllerFactory controllerFactory, IWallet wallet) : base(controllerFactory)
        {
            _wallet = wallet;
        }

        protected override async UniTask OnFlowAsync(CancellationToken ct)
        {
            await _wallet.InitializeAsync(ct);
            Complete();
        }
    }
}
