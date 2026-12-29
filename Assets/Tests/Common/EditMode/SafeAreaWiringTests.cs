using NUnit.Framework;
using Superb.Core.Utilities;
using UnityEditor;
using UnityEngine;

namespace TreasureHunt.Common.Tests
{
    public sealed class SafeAreaWiringTests
    {
        [TestCase("Meta/Content/Prefabs/HomeScreen")]
        [TestCase("Level/Content/Prefabs/LevelScreen")]
        [TestCase("Level/Content/Prefabs/WinPopup")]
        [TestCase("Level/Content/Prefabs/LossPopup")]
        [TestCase("Common/Content/Prefabs/SettingsPopup")]
        public void TheScreenHasASafeAreaRoot(string path)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Project/{path}.prefab");

            var roots = prefab.GetComponentsInChildren<SafeAreaRoot>(true);

            Assert.AreEqual(1, roots.Length);
            Assert.AreEqual("SafeArea", roots[0].name);
        }
    }
}
