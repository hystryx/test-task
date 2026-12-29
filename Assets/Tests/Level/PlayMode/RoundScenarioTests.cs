using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TreasureHunt.Common;
using TreasureHunt.Wallet;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace TreasureHunt.Level.Tests.PlayMode
{
    /// <summary>The scenarios of the automated QA pass on the running round screen.</summary>
    public sealed class RoundScenarioTests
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
        public IEnumerator QuickTaps_OpenOnlyTheLastChest() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(Opening, 4, 3, 3);
            foreach (var chest in new[] { 0, 1, 2, 1, 0 })
            {
                _round.Tap(chest);
            }

            await Until(() => _round.Model.Current.Chests[0] == ChestState.Opened);
            await Seconds(Opening);
            Assert.AreEqual(2, _round.Model.Current.AttemptsLeft);
            CollectionAssert.AreEqual(new[] { ChestState.Opened, ChestState.Closed, ChestState.Closed, ChestState.Closed },
                _round.Model.Current.Chests);
            Assert.AreEqual(1, _round.Messages.Count(m => m == "Started OpenChestCommand"));
        });

        [UnityTest]
        public IEnumerator TapInTheLastMoments_CancelsTheOpening() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(Opening);
            _round.Tap(0);
            await Until(() => _round.IsIn(0, ChestView.Opening) && _round.Progress(0) > 0.85f);
            Assert.AreEqual(ChestState.Closed, _round.Model.Current.Chests[0]);
            _round.Tap(1);

            await Until(() => _round.Model.Current.Chests[1] == ChestState.Opened);
            Assert.AreEqual(ChestState.Closed, _round.Model.Current.Chests[0]);
            Assert.AreEqual(1, _round.Model.Current.AttemptsLeft);
        });

        [UnityTest]
        public IEnumerator LastAttemptWhileTheVisualsPlay_ShowsOneLoss() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(0f);
            _round.Tap(0);
            _round.Tap(1);

            await Find<LossPopupView>();
            Assert.AreEqual("Attempts: 0", _round.View.Hud.AttemptsText.text);
            Assert.AreEqual(1, Count<LossPopupView>());
            Assert.AreEqual(0, _round.Wallet.Adds);
        });

        [UnityTest]
        public IEnumerator OneAttempt_EndsAfterOneChest([Values(3, 12)] int chests, [Values(false, true)] bool wins) =>
            Run(async () =>
            {
                _round = await RoundHarness.StartAsync(0f, chests, 1, chests - 1);
                _round.Tap(wins ? chests - 1 : 0);

                Assert.AreEqual(wins ? RoundPhase.Won : RoundPhase.Lost, _round.Model.Current.Phase);
                if (wins)
                {
                    await Find<WinPopupView>();
                }
                else
                {
                    await Find<LossPopupView>();
                }
            });

        [UnityTest]
        public IEnumerator Reward_IsTheSameInTheChestThePopupAndTheWallet() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(0f);
            _round.Tap(0);
            _round.Tap(2);
            var popup = await Find<WinPopupView>();

            var counter = _round.View.Hud.Counters.Counters.First(c => c.Currency.Equals(Currency.Coins));
            Assert.IsTrue(_round.View.Chests[0].Contents.All(piece => !piece.enabled), "The empty chest is empty");
            Assert.IsTrue(_round.View.Chests[2].Contents.All(p => p.enabled && p.sprite == counter.Icon.sprite));
            Assert.IsTrue(popup.Loot.All(piece => piece.enabled && piece.sprite == counter.Icon.sprite));
            Assert.AreEqual($"+{_round.Wallet.GetBalance(Currency.Coins)} Coins", popup.RewardText.text);
            Assert.AreEqual(_round.Wallet.GetBalance(Currency.Coins).ToString(), counter.Amount.text);
        });

        [UnityTest]
        public IEnumerator SettingsDuringTheFlight_CannotLeaveTheWonRound() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(0f);
            _round.Tap(2);
            await Until(() => _round.Messages.Contains("Started GrantRewardCommand"));
            _round.View.Hud.SettingsButton.onClick.Invoke();
            var popup = await Find<SettingsPopupView>();

            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsFalse(popup.HomeButton.gameObject.activeSelf, "A finished round cannot be left");
            popup.CloseButton.onClick.Invoke();
            var win = await Find<WinPopupView>();
            Assert.AreEqual(1f, Time.timeScale);
            win.Button.onClick.Invoke();
            Assert.AreEqual(LevelResult.Won, _round.Result);
        });

        [UnityTest]
        public IEnumerator StoppingDuringTheFlight_KeepsTheReward() => Run(async () =>
        {
            _round = await RoundHarness.StartAsync(0f);
            _round.Tap(2);
            await Until(() => _round.Messages.Contains("Started GrantRewardCommand"));
            var wallet = _round.Wallet;
            await _round.StopAsync();
            _round = null;

            Assert.AreEqual(10, wallet.GetBalance(Currency.Coins));
            Assert.AreEqual(1, wallet.Adds);
        });

        [UnityTest]
        public IEnumerator ResultPopup_BlocksTheSettingsButtonAndTheChests([Values(false, true)] bool wins) =>
            Run(async () =>
            {
                _round = await RoundHarness.StartAsync(0f, attempts: 1);
                _round.Tap(wins ? 2 : 0);
                if (wins)
                {
                    await Find<WinPopupView>();
                }
                else
                {
                    await Find<LossPopupView>();
                }

                await UniTask.DelayFrame(2);
                var camera = _round.Scene.Camera;
                var targets = new List<Vector3> { _round.View.Hud.SettingsButton.transform.position };
                targets.AddRange(_round.View.Chests.Select(chest => chest.transform.position));
                var hits = new List<RaycastResult>();
                foreach (var target in targets)
                {
                    hits.Clear();
                    var data = new PointerEventData(EventSystem.current)
                    {
                        position = camera.WorldToScreenPoint(target)
                    };
                    EventSystem.current.RaycastAll(data, hits);
                    Assert.IsNotEmpty(hits);
                    var handler = ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
                    Assert.AreNotEqual(_round.View.Hud.SettingsButton.gameObject, handler);
                    Assert.IsFalse(handler != null && handler.GetComponent<ChestView>() != null, "A tap reaches a chest");
                }
                Assert.AreEqual(1f, Time.timeScale);
            });

        private static int Count<T>() where T : Object =>
            Object.FindObjectsByType<T>(FindObjectsSortMode.None).Length;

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
    }
}
