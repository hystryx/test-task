using Playtika.Controllers;
using UnityEngine;

namespace TreasureHunt.Common
{
    /// <summary>Fits SafeAreaView.Root to Screen.safeArea once, when started.</summary>
    public sealed class SafeAreaController : ControllerBase<SafeAreaView>
    {
        public SafeAreaController(IControllerFactory controllerFactory) : base(controllerFactory)
        {
        }

        protected override void OnStart() =>
            Fit(Args.Root, Screen.safeArea, new Vector2(Screen.width, Screen.height));

        internal static void Fit(RectTransform root, Rect safeArea, Vector2 screenSize)
        {
            root.anchorMin = safeArea.min / screenSize;
            root.anchorMax = safeArea.max / screenSize;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;
        }
    }
}
