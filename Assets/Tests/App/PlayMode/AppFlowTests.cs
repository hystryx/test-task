using System.Collections;
using NUnit.Framework;
using TreasureHunt.Common;
using TreasureHunt.Level;
using TreasureHunt.Meta;
using TreasureHunt.Wallet;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace TreasureHunt.App.Tests
{
    /// <summary>Runs the whole tree from the bootstrap scene. Relies on the first chest winning (mock rules).</summary>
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

            yield return Open(1);
            yield return WaitFor<LossPopupView>();
            Find<LossPopupView>().RetryButton.onClick.Invoke();
            yield return WaitForNone<LossPopupView>();

            for (var level = 1; level <= 5; level++)
            {
                yield return Open(0);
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
