using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TreasureHunt.Level.Tests.PlayMode
{
    /// <summary>Pictures of what the camera sees, in Logs/Layout, to be looked at by eye.</summary>
    internal static class Screenshot
    {
        public static async UniTask SaveAsync(Camera camera, int width, int height, string name)
        {
            var target = new RenderTexture(width, height, 24);
            camera.targetTexture = target;
            await UniTask.DelayFrame(3);
            Save(camera, target, name);
            camera.targetTexture = null;
            target.Release();
        }

        public static void Save(Camera camera, RenderTexture target, string name,
            string folder = "Logs/Layout")
        {
            camera.Render();
            var previous = RenderTexture.active;
            RenderTexture.active = target;
            var picture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            RenderTexture.active = previous;
            Directory.CreateDirectory(folder);
            File.WriteAllBytes($"{folder}/{name}.png", picture.EncodeToPNG());
            Object.Destroy(picture);
        }
    }
}
