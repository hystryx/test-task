using Playtika.Controllers;
using UnityEngine;

namespace TreasureHunt.Common
{
    /// <summary>Fits SafeAreaView.Root to Screen.safeArea. Placeholder: fits once, on start.</summary>
    public sealed class SafeAreaController : ControllerBase<SafeAreaView>
    {
        public SafeAreaController(IControllerFactory controllerFactory) : base(controllerFactory)
        {
        }

        protected override void OnStart()
        {
            var area = Screen.safeArea;
            var size = new Vector2(Screen.width, Screen.height);
            Args.Root.anchorMin = area.min / size;
            Args.Root.anchorMax = area.max / size;
            Args.Root.offsetMin = Vector2.zero;
            Args.Root.offsetMax = Vector2.zero;
        }
    }
}
