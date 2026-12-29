using System.Collections;
using System.Linq;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using Superb.Core.Utilities;
using TMPro;
using TreasureHunt.Common;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace TreasureHunt.Level.Tests.PlayMode
{
    /// <summary>
    /// The round screen and its popups at the sizes of the design. The pictures are written to Logs/QA, and every
    /// button and text must stay inside the safe area.
    /// </summary>
    public sealed class ScreenPicturesTests
    {
        private RoundHarness _round;
        private RenderTexture _target;

        [UnityTearDown]
        public IEnumerator TearDown() => UniTask.ToCoroutine(async () =>
        {
            SafeArea.SystemOverride = null;
            if (_round != null)
            {
                await _round.StopAsync();
            }
            _round = null;
            if (_target != null)
            {
                _target.Release();
            }
        });

        /// <param name="screen">Name, width, height, cutout and home indicator in pixels.</param>
        [UnityTest]
        public IEnumerator EverythingStaysInTheSafeArea(
            [Values("9x16:1080:1920:0:0", "notch:1170:2532:141:102", "9x21:1080:2520:0:0", "3x4:1536:2048:0:0")]
            string screen,
            [Values("round3", "round12", "settings", "win", "loss")] string shown) => UniTask.ToCoroutine(async () =>
        {
            var parts = screen.Split(':');
            var (width, height) = (int.Parse(parts[1]), int.Parse(parts[2]));
            var (top, bottom) = (float.Parse(parts[3]) / height, float.Parse(parts[4]) / height);
            SafeArea.SystemOverride = new Rect(0f, Screen.height * bottom, Screen.width,
                Screen.height * (1f - top - bottom));

            var chests = shown == "round12" ? 12 : 3;
            _round = await RoundHarness.StartAsync(0f, chests, 1, chests - 1);
            var camera = _round.Scene.Camera;
            _target = new RenderTexture(width, height, 24);
            camera.targetTexture = _target;
            await UniTask.DelayFrame(3);
            _round.FitChests();

            MonoBehaviour root = _round.View;
            if (shown == "settings")
            {
                _round.View.Hud.SettingsButton.onClick.Invoke();
                root = await Find<SettingsPopupView>();
            }
            else if (shown == "win")
            {
                _round.Tap(chests - 1);
                root = await Find<WinPopupView>();
            }
            else if (shown == "loss")
            {
                _round.Tap(0);
                root = await Find<LossPopupView>();
            }

            // Popup animations and effects.
            await UniTask.Delay(500, DelayType.UnscaledDeltaTime);
            Screenshot.Save(camera, _target, $"{parts[0]}-{shown}", "Logs/QA");

            var canvas = Corners((RectTransform)root.GetComponentInParent<Canvas>().rootCanvas.transform);
            var limit = Rect.MinMaxRect(canvas.xMin - 0.01f, canvas.yMin + canvas.height * bottom - 0.01f,
                canvas.xMax + 0.01f, canvas.yMax - canvas.height * top + 0.01f);
            var elements = root.GetComponentsInChildren<Button>().Select(button => button.transform)
                .Concat(root.GetComponentsInChildren<TMP_Text>().Select(text => text.transform));
            foreach (var element in elements)
            {
                var rect = Corners((RectTransform)element);
                Assert.IsTrue(limit.Contains(rect.min) && limit.Contains(rect.max),
                    $"{element.name} leaves the safe area: {rect} not in {limit}");
            }
        });

        private static Rect Corners(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        private static async UniTask<T> Find<T>() where T : MonoBehaviour
        {
            var deadline = Time.realtimeSinceStartup + 10f;
            while (Object.FindAnyObjectByType<T>() == null)
            {
                Assert.Less(Time.realtimeSinceStartup, deadline, "Timed out");
                await UniTask.Yield();
            }
            await UniTask.Yield();
            return Object.FindAnyObjectByType<T>();
        }
    }
}
