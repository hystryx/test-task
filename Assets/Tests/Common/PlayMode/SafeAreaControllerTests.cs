using NUnit.Framework;
using UnityEngine;

namespace TreasureHunt.Common.Tests.PlayMode
{
    public sealed class SafeAreaControllerTests
    {
        [Test]
        public void Fit_AnchorsTheRootToTheSafeArea()
        {
            var root = new GameObject("Root", typeof(RectTransform)).GetComponent<RectTransform>();

            SafeAreaController.Fit(root, new Rect(0f, 100f, 1000f, 1800f), new Vector2(1000f, 2000f));

            Assert.AreEqual(new Vector2(0f, 0.05f), root.anchorMin);
            Assert.AreEqual(new Vector2(1f, 0.95f), root.anchorMax);
            Assert.AreEqual(Vector2.zero, root.offsetMin);
            Assert.AreEqual(Vector2.zero, root.offsetMax);
            Object.DestroyImmediate(root.gameObject);
        }
    }
}
