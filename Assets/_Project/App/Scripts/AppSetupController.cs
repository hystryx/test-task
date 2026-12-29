using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using TreasureHunt.Level;
using TreasureHunt.Wallet;

namespace TreasureHunt.App
{
    /// <summary>Prepares the data parts of the app scope before the app flow starts.</summary>
    internal sealed class AppSetupController : ControllerWithResultBase
    {
        private readonly IWallet _wallet;

        private readonly LevelDatabase _levels;

        public AppSetupController(IControllerFactory controllerFactory, IWallet wallet, LevelDatabase levels)
            : base(controllerFactory)
        {
            _wallet = wallet;
            _levels = levels;
        }

        protected override async UniTask OnFlowAsync(CancellationToken ct)
        {
            await _wallet.InitializeAsync(ct);
            await _levels.LoadAsync(ct);
            Complete();
        }
    }
}
