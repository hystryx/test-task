using System.Threading;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;
using UnityEngine;

namespace TreasureHunt.Common
{
    /// <summary>Fits SafeAreaView.Root to Screen.safeArea and refits when the screen or the safe area changes.</summary>
    public sealed class SafeAreaController : ControllerBase<SafeAreaView>
    {
        public SafeAreaController(IControllerFactory controllerFactory) : base(controllerFactory)
        {
        }

        protected override void OnStart() => FollowAsync(CancellationToken).Forget();

        internal static void Fit(RectTransform root, Rect safeArea, Vector2 screenSize)
        {
            root.anchorMin = safeArea.min / screenSize;
            root.anchorMax = safeArea.max / screenSize;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;
        }

        private async UniTaskVoid FollowAsync(CancellationToken cancellationToken)
        {
            var area = default(Rect);
            var size = default(Vector2);
            // The view can be destroyed before the controller is stopped.
            while (!cancellationToken.IsCancellationRequested && Args != null)
            {
                var currentSize = new Vector2(Screen.width, Screen.height);
                if (Screen.safeArea != area || currentSize != size)
                {
                    area = Screen.safeArea;
                    size = currentSize;
                    Fit(Args.Root, area, size);
                }

                await UniTask.Yield();
            }
        }
    }
}
