using System.Collections;
using System.Linq;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using Superb.Core.Utilities;
using UnityEngine;
using UnityEngine.TestTools;

namespace TreasureHunt.Level.Tests.PlayMode
{
    /// <summary>A phone with a top cutout. The picture is written to Logs/Layout.</summary>
    public sealed class SafeAreaTests
    {
        // Shares of the screen height: 177 and 102 of 2532 pixels, as on a phone with a Dynamic Island.
        private const float Top = 0.07f;
        private const float Bottom = 0.04f;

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

        [UnityTest]
        public IEnumerator TheTopBarAndTheChestsStayClearOfTheCutout() => UniTask.ToCoroutine(async () =>
        {
            SafeArea.SystemOverride = new Rect(0f, Screen.height * Bottom, Screen.width,
                Screen.height * (1f - Top - Bottom));
            _round = await RoundHarness.StartAsync(0f, 10);
            var view = _round.View;
            var camera = _round.Scene.Camera;
            _target = new RenderTexture(1170, 2532, 24);
            camera.targetTexture = _target;
            await UniTask.DelayFrame(3);
            _round.FitChests();

            var canvas = Corners((RectTransform)view.GetComponentInParent<Canvas>().rootCanvas.transform);
            var height = canvas.height;
            var top = canvas.yMax - height * Top + 0.001f;
            foreach (var element in new[]
                     {
                         view.Hud.Counters.transform, view.Hud.SettingsButton.transform,
                         view.Hud.LevelText.transform, view.Hud.AttemptsText.transform, view.ChestArea
                     })
            {
                Assert.LessOrEqual(Corners((RectTransform)element).yMax, top, element.name);
            }

            var area = Corners(view.ChestArea);
            Assert.GreaterOrEqual(area.yMin, canvas.yMin + height * Bottom - 0.001f);
            Physics2D.SyncTransforms();
            foreach (var bounds in view.Chests.Select(chest => chest.GetComponent<Collider2D>().bounds))
            {
                Assert.LessOrEqual(bounds.max.y, area.yMax);
                Assert.GreaterOrEqual(bounds.min.y, area.yMin);
            }

            Screenshot.Save(camera, _target, "cutout");
        });

        private static Rect Corners(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }
    }
}
