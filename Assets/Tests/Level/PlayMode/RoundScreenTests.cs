using System;
using System.Collections;
using System.Linq;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TreasureHunt.Common;
using TreasureHunt.Wallet;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace TreasureHunt.Level.Tests.PlayMode
{
    public sealed class RoundScreenTests
    {
        private const float Opening = 0.6f;

        private RoundHarness _round;

        [UnityTearDown]
        public IEnumerator TearDown() => UniTask.ToCoroutine(async () =>
        {
            if (_round != null)
            {
                await _round.StopAsync();
            }
            _round = null;
        });

        [UnityTest]
        public IEnumerator TapOnAnotherChest_CancelsTheOpening() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(Opening);
            _round.Tap(0);
            await Seconds(Opening / 2);
            _round.Tap(1);
            await UniTask.DelayFrame(2);
            Assert.IsFalse(_round.IsIn(0, ChestView.Opening));
            Assert.IsTrue(_round.IsIn(1, ChestView.Opening));

            await Until(() => _round.Model.Current.Chests[1] == ChestState.Opened);
            await Seconds(Opening);
            Assert.AreEqual(ChestState.Closed, _round.Model.Current.Chests[0]);
            Assert.IsTrue(_round.IsIn(0, ChestView.Closed));
            Assert.AreEqual(1, _round.Model.Current.AttemptsLeft);
            Assert.AreEqual(0, _round.Wallet.Adds, "An empty chest pays nothing");
            CollectionAssert.AreEqual(new[] { 0 }, _round.CancelledChests);
        });

        [UnityTest]
        public IEnumerator TapDuringClosing_StartsTheOpeningAgain() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(Opening);
            _round.Tap(0);
            await Seconds(Opening / 2);
            _round.Tap(1);
            _round.Tap(0);
            await UniTask.DelayFrame(2);
            Assert.IsTrue(_round.IsIn(0, ChestView.Opening));
            Assert.Less(_round.Progress(0), 0.5f);

            await Until(() => _round.Model.Current.Chests[0] == ChestState.Opened);
            Assert.AreEqual(ChestState.Closed, _round.Model.Current.Chests[1]);
        });

        [UnityTest]
        public IEnumerator TapOnTheOpeningChest_DoesNothing() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(Opening);
            _round.Tap(0);
            await Seconds(Opening / 2);
            var progress = _round.Progress(0);
            _round.Tap(0);
            await UniTask.DelayFrame(2);
            Assert.IsTrue(_round.IsIn(0, ChestView.Opening));
            Assert.GreaterOrEqual(_round.Progress(0), progress, "The opening did not restart");

            await Until(() => _round.Model.Current.Chests[0] == ChestState.Opened);
            Assert.AreEqual(1, _round.Model.Current.AttemptsLeft);
        });

        [UnityTest]
        public IEnumerator TapOnAnOpenChest_DoesNotCancelTheOpening() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(Opening, attempts: 3);
            _round.Tap(0);
            await Until(() => _round.Model.Current.Chests[0] == ChestState.Opened);
            _round.Tap(1);
            await Seconds(Opening / 2);
            _round.Tap(0);
            await UniTask.DelayFrame(2);
            Assert.IsTrue(_round.IsIn(1, ChestView.Opening));

            await Until(() => _round.Model.Current.Chests[1] == ChestState.Opened);
            Assert.AreEqual(1, _round.Model.Current.AttemptsLeft);
        });

        [UnityTest]
        public IEnumerator TapAfterTheEnd_DoesNothing() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(0f, attempts: 1);
            _round.Tap(0);
            Assert.AreEqual(RoundPhase.Lost, _round.Model.Current.Phase);
            _round.Tap(1);
            await UniTask.DelayFrame(3);
            Assert.IsTrue(_round.IsIn(1, ChestView.Closed));
            Assert.AreEqual(0, _round.Model.Current.AttemptsLeft);
        });

        [UnityTest]
        public IEnumerator NoOpeningTime_OpensAtOnce([Values(0f, -1f)] float seconds) => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(seconds);
            _round.Tap(0);
            Assert.AreEqual(ChestState.Opened, _round.Model.Current.Chests[0]);
            await Until(() => _round.IsIn(0, ChestView.Opened));
        });

        [UnityTest]
        public IEnumerator Visuals_ShowTheAttemptsAndTheLandedReward() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(0f);
            var coins = _round.View.Hud.Counters.Counters.First(c => c.Currency.Equals(Currency.Coins));
            Assert.AreEqual("Attempts: 2", _round.View.Hud.AttemptsText.text);
            _round.Tap(2);
            Assert.AreEqual("0", coins.Amount.text, "The counter waits for the reward");

            await Until(() => _round.Messages.Contains("Completed GrantRewardCommand"));
            Assert.AreEqual("Attempts: 1", _round.View.Hud.AttemptsText.text);
            Assert.AreEqual("10", coins.Amount.text);
            Assert.AreEqual(0, _round.Scene.RewardRoot.childCount, "The flying icon is gone");
            // A popup still loading when the scene closes would be created outside of any canvas.
            await Find<WinPopupView>();
        });

        [UnityTest]
        public IEnumerator OutdatedCommands_AreSkippedAndPublishOnlyFinished() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(0f, attempts: 3);
            // Two chains applied before either is shown.
            var first = Miss(0);
            var second = Miss(1);
            _round.Play(first);
            _round.Play(second);
            await Until(() => _round.Messages.Count(m => m == "Completed SpendAttemptCommand") == 1);

            var attempts = _round.Messages.Where(m => m.EndsWith(nameof(SpendAttemptCommand))).ToArray();
            CollectionAssert.AreEqual(new[]
            {
                "Skipped SpendAttemptCommand",
                "Started SpendAttemptCommand",
                "Completed SpendAttemptCommand"
            }, attempts);
            Assert.AreEqual("Attempts: 1", _round.View.Hud.AttemptsText.text);
        });

        [UnityTest]
        public IEnumerator LeavingDuringAnOpening_SendsNoRequest() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(Opening);
            _round.Tap(0);
            await Seconds(Opening / 2);
            var popup = await OpenSettings();
            Assert.AreEqual(0f, Time.timeScale);
            popup.HomeButton.onClick.Invoke();

            await Until(() => _round.Result != null);
            Assert.AreEqual(LevelResult.Left, _round.Result);
            Assert.AreEqual(1f, Time.timeScale);
            await Seconds(Opening);
            CollectionAssert.IsEmpty(_round.CancelledChests, "Leaving is not a cancelled opening");
            Assert.AreEqual(ChestState.Closed, _round.Model.Current.Chests[0]);
            Assert.AreEqual(2, _round.Model.Current.AttemptsLeft);
            Assert.AreEqual(0, _round.Wallet.Adds);
            Assert.IsNull(Object.FindAnyObjectByType<LevelView>());
            Assert.IsNull(Object.FindAnyObjectByType<EffectView>());
        });

        [UnityTest]
        public IEnumerator Settings_PauseTheOpeningAndRestoreTheTimeScale() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(Opening);
            _round.Tap(0);
            await Seconds(Opening / 2);
            var popup = await OpenSettings();
            var progress = _round.Progress(0);
            await UniTask.Delay(TimeSpan.FromSeconds(Opening), DelayType.UnscaledDeltaTime);
            Assert.AreEqual(progress, _round.Progress(0), 0.05f, "The opening is frozen");
            Assert.AreEqual(ChestState.Closed, _round.Model.Current.Chests[0]);

            popup.CloseButton.onClick.Invoke();
            await Until(() => Time.timeScale == 1f);
            await Until(() => _round.Model.Current.Chests[0] == ChestState.Opened);
        });

        [UnityTest]
        public IEnumerator Win_ShowsTheRewardsOfTheLastChest([Values(false, true)] bool home) => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(0f, homeAfterWin: home);
            _round.Tap(0);
            _round.Tap(2);
            var popup = await Find<WinPopupView>();
            Assert.AreEqual(home ? "Home" : "Continue", popup.ButtonText.text);
            Assert.AreEqual("+10 Coins", popup.RewardText.text);
            await Picture(home ? "win-home" : "win-continue");
            popup.Button.onClick.Invoke();
            Assert.AreEqual(LevelResult.Won, _round.Result);
        });

        [UnityTest]
        public IEnumerator Loss_RetryCompletesWithLost() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(0f, attempts: 1);
            _round.Tap(0);
            var popup = await Find<LossPopupView>();
            await Picture("loss");
            popup.RetryButton.onClick.Invoke();
            Assert.AreEqual(LevelResult.Lost, _round.Result);
        });

        private CommandChain Miss(int chest) => _round.Model.Apply(new ICommand[]
        {
            new OpenChestCommand(chest),
            new SpendAttemptCommand()
        });

        private UniTask Picture(string name) => Screenshot.SaveAsync(_round.Scene.Camera, 1080, 1920, name);

        private static IEnumerator Run(Func<UniTask> test) => UniTask.ToCoroutine(test);

        private static UniTask Seconds(float seconds) => UniTask.Delay(TimeSpan.FromSeconds(seconds));

        private static async UniTask Until(Func<bool> condition)
        {
            var deadline = Time.realtimeSinceStartup + 10f;
            while (!condition())
            {
                Assert.Less(Time.realtimeSinceStartup, deadline, "Timed out");
                await UniTask.Yield();
            }
        }

        private static async UniTask<T> Find<T>() where T : MonoBehaviour
        {
            await Until(() => Object.FindAnyObjectByType<T>() != null);
            await UniTask.Yield();
            return Object.FindAnyObjectByType<T>();
        }

        private async UniTask<SettingsPopupView> OpenSettings()
        {
            _round.View.Hud.SettingsButton.onClick.Invoke();
            return await Find<SettingsPopupView>();
        }
    }
}
