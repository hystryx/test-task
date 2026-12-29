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
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace TreasureHunt.App.Tests
{
    /// <summary>Runs the whole tree from the bootstrap scene. The winning chest is read from the running round.</summary>
    public sealed class AppFlowTests
    {
        private const float TimeoutSeconds = 30f;

        private const string SettingsKey = "TreasureHunt.Settings";
        /// <summary>The app assembly cannot be referenced from tests.</summary>
        private const string LevelKey = "TreasureHunt.LevelProgress";

        private string _walletSave;
        private string _settingsSave;
        private int? _levelSave;
        /// <summary>Sum of the rewards the win popups have shown, by currency name.</summary>
        private readonly Dictionary<string, long> _shown = new();

        /// <summary>Keeps the player's saves and starts the run as a fresh install.</summary>
        [SetUp]
        public void SetUp()
        {
            _walletSave = PlayerPrefs.GetString(PlayerPrefsWalletStorage.DefaultKey, null);
            _settingsSave = PlayerPrefs.GetString(SettingsKey, null);
            _levelSave = PlayerPrefs.HasKey(LevelKey) ? PlayerPrefs.GetInt(LevelKey) : null;
            PlayerPrefs.DeleteKey(PlayerPrefsWalletStorage.DefaultKey);
            PlayerPrefs.DeleteKey(SettingsKey);
            PlayerPrefs.DeleteKey(LevelKey);
            _shown.Clear();
            // The real app plays its music: a test run is silent. Not restored, the app outlives the test.
            AudioListener.volume = 0f;
        }

        [TearDown]
        public void TearDown()
        {
            Restore(PlayerPrefsWalletStorage.DefaultKey, _walletSave);
            Restore(SettingsKey, _settingsSave);
            if (_levelSave.HasValue)
            {
                PlayerPrefs.SetInt(LevelKey, _levelSave.Value);
            }
            else
            {
                PlayerPrefs.DeleteKey(LevelKey);
            }
            PlayerPrefs.Save();
        }

        private static void Restore(string key, string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                PlayerPrefs.DeleteKey(key);
            }
            else
            {
                PlayerPrefs.SetString(key, value);
            }
        }

        [UnityTest]
        public IEnumerator Home_Loss_Retry_Wins_Home_ComingSoon_Restart()
        {
            yield return SceneManager.LoadSceneAsync("Bootstrap", LoadSceneMode.Single);

            yield return WaitFor<HomeView>();
            var initial = Balances().Select(long.Parse).ToArray();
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
                yield return Win(level, level < 5 ? "Continue" : "Home");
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

            // From level 5 on every win leads Home.
            for (var level = 6; level <= 10; level++)
            {
                yield return WaitFor<HomeView>();
                Find<HomeView>().StartButton.onClick.Invoke();
                yield return Win(level, "Home");
            }

            yield return AssertComingSoon();

            yield return ToggleSound();
            var balances = Balances();
            var expected = Find<HomeView>().Counters.Counters.Select((counter, i) =>
                (initial[i] + _shown.GetValueOrDefault(counter.Currency.Name)).ToString()).ToArray();
            CollectionAssert.AreEqual(expected, balances, $"The wallet holds what the popups have shown: start {string.Join('/', initial)}, "
                + $"shown {string.Join('/', _shown)}");

            yield return SceneManager.LoadSceneAsync("Bootstrap", LoadSceneMode.Single);
            yield return AssertComingSoon();
            CollectionAssert.AreEqual(balances, Balances());
            Find<HomeView>().SettingsButton.onClick.Invoke();
            yield return WaitFor<SettingsPopupView>();
            Assert.IsFalse(SoundToggle().isOn);
            // Later tests must not find this popup.
            Find<SettingsPopupView>().CloseButton.onClick.Invoke();
            yield return WaitForNone<SettingsPopupView>();
        }

        [UnityTest]
        public IEnumerator EnteringAndLeavingTenTimes_LeaksNothing()
        {
            yield return SceneManager.LoadSceneAsync("Bootstrap", LoadSceneMode.Single);
            yield return WaitFor<HomeView>();
            (int operations, int subscriptions, int objects) first = default;
            for (var i = 0; i < 10; i++)
            {
                Find<HomeView>().StartButton.onClick.Invoke();
                yield return WaitForChests();
                // Leaving in the middle of an opening, every second time.
                if (i % 2 == 0)
                {
                    yield return Open(0);
                }
                Find<LevelView>().Hud.SettingsButton.onClick.Invoke();
                yield return WaitFor<SettingsPopupView>();
                Find<SettingsPopupView>().HomeButton.onClick.Invoke();
                yield return WaitFor<HomeView>();
                yield return new WaitForSecondsRealtime(0.5f);

                AssertOneModuleScene();
                Assert.AreEqual(1f, Time.timeScale);
                Assert.IsNull(Find<LevelView>());
                Assert.IsNull(Find<ChestView>());
                Assert.IsNull(Find<SettingsPopupView>());
                var now = (Operations(), BalanceSubscriptions(), Resources.FindObjectsOfTypeAll<RectTransform>().Length);
                if (i == 0)
                {
                    first = now;
                }
                Assert.AreEqual(first, now, $"Loaded assets, subscriptions or views grow, pass {i + 1}");
            }
        }

        /// <summary>The real toggles, with sound, music and haptics listening to them.</summary>
        [UnityTest]
        public IEnumerator LiveToggles_DuringAnOpening_AFlightAndOverAResult()
        {
            yield return SceneManager.LoadSceneAsync("Bootstrap", LoadSceneMode.Single);
            yield return WaitFor<HomeView>();
            Find<HomeView>().StartButton.onClick.Invoke();
            yield return WaitForChests();
            var round = Round();
            var winning = round.Current.WinningChest;

            yield return Open(winning);
            yield return ToggleAll(true, "settings-opening");
            Assert.AreEqual(RoundPhase.Playing, round.Current.Phase, "The opening waits for the popup");

            yield return WaitFor<FlyingRewardView>();
            yield return ToggleAll(false, "settings-flight");

            yield return WaitFor<WinPopupView>();
            // A tap cannot reach the gear under the result popup: the button is pressed in code.
            yield return ToggleAll(false, "settings-result");
            Assert.IsNotNull(Find<WinPopupView>());
            Find<WinPopupView>().Button.onClick.Invoke();
            yield return WaitForNone<WinPopupView>();
            // Stopping the game while the next level loads would leave its objects outside of the scene.
            yield return WaitForChests();
        }

        /// <summary>Opens the settings of the round, turns everything off and on again and closes them.</summary>
        private static IEnumerator ToggleAll(bool canLeave, string picture)
        {
            Find<LevelView>().Hud.SettingsButton.onClick.Invoke();
            yield return WaitFor<SettingsPopupView>();
            var popup = Find<SettingsPopupView>();
            Assert.AreEqual(0f, Time.timeScale);
            Assert.AreEqual(canLeave, popup.HomeButton.gameObject.activeSelf);
            yield return new WaitForSecondsRealtime(0.5f);
            var camera = popup.GetComponentInParent<Canvas>().rootCanvas.worldCamera;
            var target = new RenderTexture(1080, 1920, 24);
            camera.targetTexture = target;
            yield return new WaitForSecondsRealtime(0.2f);
            Picture(camera, target, picture);
            camera.targetTexture = null;
            target.Release();

            var sources = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
            Assert.IsNotEmpty(sources);
            foreach (var enabled in new[] { false, true })
            {
                foreach (SettingId id in Enum.GetValues(typeof(SettingId)))
                {
                    popup.ToggleOf(id).isOn = enabled;
                    Assert.AreEqual(enabled, popup.ToggleOf(id).isOn);
                }

                Assert.IsTrue(sources.All(source => source.mute != enabled), "The sources follow the toggles");
            }

            popup.CloseButton.onClick.Invoke();
            yield return WaitForNone<SettingsPopupView>();
            Assert.AreEqual(1f, Time.timeScale);
        }

        private static int Operations()
        {
            var manager = UnityEngine.AddressableAssets.Addressables.ResourceManager;
            var field = manager.GetType().GetField("m_AssetOperationCache",
                BindingFlags.Instance | BindingFlags.NonPublic);
            return ((ICollection)field!.GetValue(manager)).Count;
        }

        private static int BalanceSubscriptions()
        {
            var core = Reachable(value => value.GetType().Name.StartsWith("MessageBrokerCore")
                && value.GetType().GetGenericArguments()[0] == typeof(BalanceChangedMessage));
            var handlers = Fields(core).First(value => value?.GetType().Name.StartsWith("FreeList") == true);
            return Fields(handlers).OfType<Array>().First().Cast<object>().Count(value => value != null);
        }

        /// <summary>Pictures of Home and of its settings at the sizes of the design, in Logs/QA.</summary>
        [UnityTest]
        public IEnumerator PicturesOfHome()
        {
            yield return SceneManager.LoadSceneAsync("Bootstrap", LoadSceneMode.Single);
            yield return WaitFor<HomeView>();
            var camera = Find<HomeView>().GetComponentInParent<Canvas>().rootCanvas.worldCamera;
            var safeArea = Type.GetType("TreasureHunt.Common.SafeArea, TreasureHunt.Common")!.GetField("SystemOverride",
                BindingFlags.Static | BindingFlags.NonPublic)!;
            var sizes = new[]
            {
                ("9x16", 1080, 1920, 0, 0), ("notch", 1170, 2532, 141, 102), ("9x21", 1080, 2520, 0, 0),
                ("3x4", 1536, 2048, 0, 0)
            };
            try
            {
                foreach (var (name, width, height, top, bottom) in sizes)
                {
                    var share = (float)Screen.height / height;
                    safeArea.SetValue(null, (Rect?)new Rect(0f, bottom * share, Screen.width,
                        Screen.height - (top + bottom) * share));
                    var target = new RenderTexture(width, height, 24);
                    camera.targetTexture = target;
                    yield return new WaitForSecondsRealtime(0.3f);
                    Picture(camera, target, $"{name}-home");
                    Find<HomeView>().SettingsButton.onClick.Invoke();
                    yield return WaitFor<SettingsPopupView>();
                    yield return new WaitForSecondsRealtime(0.5f);
                    Picture(camera, target, $"{name}-home-settings");
                    Find<SettingsPopupView>().CloseButton.onClick.Invoke();
                    yield return WaitForNone<SettingsPopupView>();
                    camera.targetTexture = null;
                    target.Release();
                }
            }
            finally
            {
                safeArea.SetValue(null, null);
                camera.targetTexture = null;
            }
        }

        private static void Picture(Camera camera, RenderTexture target, string name)
        {
            camera.Render();
            var previous = RenderTexture.active;
            RenderTexture.active = target;
            var picture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            RenderTexture.active = previous;
            System.IO.Directory.CreateDirectory("Logs/QA");
            System.IO.File.WriteAllBytes($"Logs/QA/{name}.png", picture.EncodeToPNG());
            Object.Destroy(picture);
        }

        private IEnumerator Win(int level, string button)
        {
            yield return WaitForChests();
            yield return Open(Round().Current.WinningChest);
            // The chest is open only when its opening animation has finished.
            Assert.AreEqual(RoundPhase.Playing, Round().Current.Phase);
            Assert.AreEqual($"Level {level}", Find<LevelView>().Hud.LevelText.text);
            yield return WaitFor<WinPopupView>();
            AssertOneModuleScene();
            var popup = Find<WinPopupView>();
            var reward = popup.RewardText.text.Substring(1).Split(' ');
            _shown[reward[1]] = _shown.GetValueOrDefault(reward[1]) + long.Parse(reward[0]);
            Assert.AreEqual(button, popup.ButtonText.text);
            popup.Button.onClick.Invoke();
            yield return WaitForNone<WinPopupView>();
        }

        private static IEnumerator AssertComingSoon()
        {
            yield return WaitFor<HomeView>();
            AssertOneModuleScene();
            Assert.IsTrue(Find<HomeView>().ComingSoon.activeSelf);
            Assert.IsFalse(Find<HomeView>().StartButton.gameObject.activeSelf);
        }

        /// <summary>The scene of the previous module is released: only the bootstrap and the current one.</summary>
        private static void AssertOneModuleScene()
        {
            var loaded = Enumerable.Range(0, SceneManager.sceneCount).Select(SceneManager.GetSceneAt)
                .Count(scene => scene.isLoaded);
            Assert.AreEqual(2, loaded, "Scenes of earlier modules stay loaded");
        }

        private static IEnumerator ToggleSound()
        {
            Find<HomeView>().SettingsButton.onClick.Invoke();
            yield return WaitFor<SettingsPopupView>();
            Assert.IsTrue(SoundToggle().isOn);
            SoundToggle().isOn = false;
            Find<SettingsPopupView>().CloseButton.onClick.Invoke();
            yield return WaitForNone<SettingsPopupView>();
        }

        private static Toggle SoundToggle() => Find<SettingsPopupView>().ToggleOf(SettingId.Sound);

        private static string[] Balances() =>
            Find<HomeView>().Counters.Counters.Select(counter => counter.Amount.text).ToArray();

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
        private static RoundModel Round() => (RoundModel)Reachable(value => value is RoundModel);

        private static object Reachable(Func<object, bool> wanted)
        {
            var entryPoint = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
                .First(behaviour => behaviour.GetType().Name == "EntryPoint");
            var queue = new Queue<object>();
            var seen = new HashSet<object>();
            queue.Enqueue(Fields(entryPoint).First(value => value?.GetType().Name == "RootController"));
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (wanted(current))
                {
                    return current;
                }
                // Not IEnumerable: in the editor a controller enumerates its children instead of its fields.
                foreach (var value in current is ICollection items ? items.Cast<object>() : Fields(current))
                {
                    if (value == null || value is string || value is Object || value is Delegate
                        || value.GetType().Namespace?.StartsWith("VContainer") == true)
                    {
                        continue;
                    }
                    if (seen.Add(value))
                    {
                        queue.Enqueue(value);
                    }
                }
            }

            Assert.Fail("Not found in the controller tree");
            return null;
        }

        private static IEnumerable<object> Fields(object target)
        {
            for (var type = target.GetType(); type != null; type = type.BaseType)
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
                                           | BindingFlags.DeclaredOnly;
                foreach (var field in type.GetFields(flags))
                {
                    yield return field.GetValue(target);
                }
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
