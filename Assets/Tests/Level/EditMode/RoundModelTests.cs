using NUnit.Framework;

namespace TreasureHunt.Level.Tests
{
    public sealed class RoundModelTests
    {
        [Test]
        public void Apply_KeepsEarlierSnapshots()
        {
            var initial = new RoundState(new[] { ChestState.Closed, ChestState.Closed }, 1, 0, RoundPhase.Playing);
            var model = new RoundModel();
            model.Start(initial, new System.Random(0));

            var chain = model.Apply(new ICommand[] { new OpenChestCommand(0), new SpendAttemptCommand() });

            Assert.AreEqual(ChestState.Closed, initial.Chests[0]);
            Assert.AreEqual(1, chain.Commands[0].After.AttemptsLeft);
            Assert.AreEqual(ChestState.Winning, model.Current.Chests[0]);
            Assert.AreEqual(0, model.Current.AttemptsLeft);
        }
    }
}
