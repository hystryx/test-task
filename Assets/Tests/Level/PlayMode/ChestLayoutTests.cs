using System.Collections;
using System.Linq;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace TreasureHunt.Level.Tests.PlayMode
{
    /// <summary>
    /// Renders the round at the screen sizes of the design. The pictures are written to Logs/Layout.
    /// </summary>
    public sealed class ChestLayoutTests
    {
        private RoundHarness _round;
        private RenderTexture _target;

        [UnityTearDown]
        public IEnumerator TearDown() => UniTask.ToCoroutine(async () =>
        {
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

        /// <param name="top">Notch inset, pixels.</param>
        /// <param name="bottom">Home indicator inset, pixels.</param>
        [UnityTest]
        public IEnumerator ChestsFitTheArea(
            [Values("9x16:1080:1920:0:0", "notch:1080:2340:130:100", "island:1179:2556:177:102",
                "9x21:1080:2520:120:100", "3x4:1536:2048:48:40")]
            string screen,
            [Values(3, 12)] int chests) => UniTask.ToCoroutine(async () =>
        {
            var parts = screen.Split(':');
            var (width, height) = (int.Parse(parts[1]), int.Parse(parts[2]));
            var (top, bottom) = (int.Parse(parts[3]), int.Parse(parts[4]));

            _round = await RoundHarness.StartAsync(0f, chests);
            var camera = _round.Scene.Camera;
            _target = new RenderTexture(width, height, 24);
            camera.targetTexture = _target;
            await UniTask.DelayFrame(3);

            // Screen.safeArea cannot be faked, so the insets are put on the screen root.
            var root = (RectTransform)_round.View.transform;
            var scale = root.GetComponentInParent<Canvas>().scaleFactor;
            root.offsetMin = new Vector2(0f, bottom / scale);
            root.offsetMax = new Vector2(0f, -top / scale);
            await UniTask.DelayFrame(3);
            _round.FitChests();

            var corners = new Vector3[4];
            _round.View.ChestArea.GetWorldCorners(corners);
            // The game syncs the colliders on the next physics step.
            Physics2D.SyncTransforms();
            var bounds = _round.View.Chests.Select(chest => chest.GetComponent<Collider2D>().bounds).ToArray();
            Screenshot.Save(camera, _target, $"{parts[0]}-{chests}");

            foreach (var chest in bounds)
            {
                Assert.GreaterOrEqual(camera.WorldToScreenPoint(chest.min).y, bottom, "Under the home indicator");
                Assert.LessOrEqual(camera.WorldToScreenPoint(chest.max).y, height - top, "Under the cutout");
            }

            foreach (var chest in bounds)
            {
                Assert.GreaterOrEqual(chest.min.x, corners[0].x);
                Assert.GreaterOrEqual(chest.min.y, corners[0].y);
                Assert.LessOrEqual(chest.max.x, corners[2].x);
                Assert.LessOrEqual(chest.max.y, corners[2].y);
            }

            for (var i = 0; i < bounds.Length; i++)
            {
                for (var j = i + 1; j < bounds.Length; j++)
                {
                    Assert.IsFalse(bounds[i].Intersects(bounds[j]), $"Chests {i} and {j} overlap");
                }
            }

            Assert.LessOrEqual(_round.View.Chests[0].transform.localScale.x, RoundHarness.MaxChestScale);
        });
    }
}
