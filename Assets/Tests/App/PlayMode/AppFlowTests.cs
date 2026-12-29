using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TreasureHunt.Common;
using TreasureHunt.Level;
using TreasureHunt.Meta;
using TreasureHunt.Wallet;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace TreasureHunt.App.Tests
{
    /// <summary>Runs the whole tree from the bootstrap scene. The winning chest is read from the running round.</summary>
    public sealed class AppFlowTests
    {
        private const float TimeoutSeconds = 30f;

        private string _walletSave;

        [SetUp]
        public void SetUp() => _walletSave = PlayerPrefs.GetString(PlayerPrefsWalletStorage.DefaultKey, null);

        /// <summary>The run earns rewards: put the player's wallet back.</summary>
        [TearDown]
        public void TearDown()
        {
            if (string.IsNullOrEmpty(_walletSave)) PlayerPrefs.DeleteKey(PlayerPrefsWalletStorage.DefaultKey);
            else PlayerPrefs.SetString(PlayerPrefsWalletStorage.DefaultKey, _walletSave);
            PlayerPrefs.Save();
        }

        [UnityTest]
        public IEnumerator Home_Loss_Retry_Wins_Home()
        {
            yield return SceneManager.LoadSceneAsync("Bootstrap", LoadSceneMode.Single);

            yield return WaitFor<HomeView>();
            Find<HomeView>().SettingsButton.onClick.Invoke();
            yield return WaitFor<SettingsPopupView>();
            Assert.IsFalse(Find<SettingsPopupView>().HomeButton.gameObject.activeSelf);
            Find<SettingsPopupView>().CloseButton.onClick.Invoke();
            yield return WaitForNone<SettingsPopupView>();
            Find<HomeView>().StartButton.onClick.Invoke();

            yield return Lose();
            yield return WaitFor<LossPopupView>();
            Find<LossPopupView>().RetryButton.onClick.Invoke();
            yield return WaitForNone<LossPopupView>();

            for (var level = 1; level <= 5; level++)
            {
                yield return WaitForChests();
                yield return Open(Round().Current.WinningChest);
                // The chest is open only when its opening animation has finished.
                Assert.AreEqual(RoundPhase.Playing, Round().Current.Phase);
                Assert.AreEqual($"Level {level}", Find<LevelView>().Hud.LevelText.text);
                yield return WaitFor<WinPopupView>();
                var popup = Find<WinPopupView>();
                Assert.AreEqual(level < 5 ? "Continue" : "Home", popup.ButtonText.text);
                popup.Button.onClick.Invoke();
                yield return WaitForNone<WinPopupView>();
            }

            yield return WaitFor<HomeView>();
            Assert.AreEqual("Level 6", Find<HomeView>().LevelText.text);

            // Leaving through settings costs no level and restores the time scale.
            Find<HomeView>().StartButton.onClick.Invoke();
            yield return WaitForChests();
            Find<LevelView>().Hud.SettingsButton.onClick.Invoke();
            yield return WaitFor<SettingsPopupView>();
            Assert.AreEqual(0f, Time.timeScale);
            Find<SettingsPopupView>().HomeButton.onClick.Invoke();
            yield return WaitFor<HomeView>();
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreEqual("Level 6", Find<HomeView>().LevelText.text);
        }

        private static IEnumerator Lose()
        {
            yield return WaitForChests();
            var round = Round();
            while (round.Current.Phase == RoundPhase.Playing)
            {
                var state = round.Current;
                var chest = Enumerable.Range(0, state.Chests.Count)
                    .First(i => i != state.WinningChest && state.Chests[i] == ChestState.Closed);
                yield return Open(chest);

                var deadline = Time.realtimeSinceStartup + TimeoutSeconds;
                while (round.Current.Chests[chest] == ChestState.Closed)
                {
                    Assert.Less(Time.realtimeSinceStartup, deadline, $"Chest {chest} stays closed");
                    yield return null;
                }
            }

            Assert.AreEqual(RoundPhase.Lost, round.Current.Phase);
        }

        /// <summary>
        /// The model of the running round: the one the controller tree holds. Containers are not searched,
        /// so it does not matter which controller keeps it.
        /// </summary>
        private static RoundModel Round()
        {
            var entryPoint = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
                .First(behaviour => behaviour.GetType().Name == "EntryPoint");
            var queue = new Queue<object>();
            var seen = new HashSet<object>();
            queue.Enqueue(Fields(entryPoint).First(value => value?.GetType().Name == "RootController"));
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (current is RoundModel model) return model;
                // Not IEnumerable: in the editor a controller enumerates its children instead of its fields.
                foreach (var value in current is ICollection items ? items.Cast<object>() : Fields(current))
                {
                    if (value == null || value is string || value is Object || value is Delegate
                        || value.GetType().Namespace?.StartsWith("VContainer") == true) continue;
                    if (seen.Add(value)) queue.Enqueue(value);
                }
            }

            Assert.Fail("No round model in the controller tree");
            return null;
        }

        private static IEnumerable<object> Fields(object target)
        {
            for (var type = target.GetType(); type != null; type = type.BaseType)
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
                                           | BindingFlags.DeclaredOnly;
                foreach (var field in type.GetFields(flags)) yield return field.GetValue(target);
            }
        }

        private static IEnumerator Open(int chest)
        {
            yield return WaitForChests();
            var view = Find<LevelView>().Chests[chest];
            ExecuteEvents.Execute(view.gameObject, new PointerEventData(EventSystem.current),
                ExecuteEvents.pointerClickHandler);
        }

        private static IEnumerator WaitForChests()
        {
            var deadline = Time.realtimeSinceStartup + TimeoutSeconds;
            // The HUD gets its text after all chests are created.
            while (Find<LevelView>() == null || Find<LevelView>().Chests == null)
            {
                Assert.Less(Time.realtimeSinceStartup, deadline, "No round screen");
                yield return null;
            }
        }

        private static IEnumerator WaitFor<T>() where T : MonoBehaviour
        {
            var deadline = Time.realtimeSinceStartup + TimeoutSeconds;
            while (Find<T>() == null)
            {
                Assert.Less(Time.realtimeSinceStartup, deadline, $"No {typeof(T).Name}");
                yield return null;
            }

            // One more frame: the controller subscribes right after the view is created.
            yield return null;
        }

        private static IEnumerator WaitForNone<T>() where T : MonoBehaviour
        {
            var deadline = Time.realtimeSinceStartup + TimeoutSeconds;
            while (Find<T>() != null)
            {
                Assert.Less(Time.realtimeSinceStartup, deadline, $"{typeof(T).Name} stays");
                yield return null;
            }
        }

        private static T Find<T>() where T : MonoBehaviour => Object.FindAnyObjectByType<T>();
    }
}
