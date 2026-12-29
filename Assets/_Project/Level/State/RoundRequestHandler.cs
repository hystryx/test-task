using System;
using TreasureHunt.Wallet;

namespace TreasureHunt.Level
{
    /// <summary>
    /// Placeholder rules: the winning chest wins, any other chest loses at once, no rewards.
    /// The real handler rolls the rewards and adds them to the wallet.
    /// </summary>
    public sealed class RoundRequestHandler
    {
        private readonly RoundModel _model;

        public RoundRequestHandler(RoundModel model, IWallet wallet)
        {
            _model = model;
        }

        public RoundChain Handle(OpenChestRequest request)
        {
            var state = _model.Current;
            if (state.Phase != RoundPhase.Playing)
                return _model.Apply(Array.Empty<IRoundCommand>());

            var result = request.ChestIndex == state.WinningChest ? RoundPhase.Won : RoundPhase.Lost;
            return _model.Apply(new IRoundCommand[]
            {
                new OpenChestCommand(request.ChestIndex),
                new SpendAttemptCommand(),
                new FinishRoundCommand(result)
            });
        }
    }
}
