#nullable enable
using UnityEngine;

namespace TreasureHunt.Common
{
    public static class SafeArea
    {
        private const float BannerEpsilonPx = 0.01f;
#if UNITY_IOS
        internal const bool FloorsApply = false;
#else
        internal const bool FloorsApply = true;
#endif

        private static float _bannerHeightPx;

        /// <summary>Replaces Screen.safeArea in tests: it cannot be faked otherwise.</summary>
        internal static Rect? SystemOverride;

        public static float BannerHeightPx => _bannerHeightPx;

        public static void SetBannerHeightPx(float px)
        {
            var value = SafeAreaCalculator.FloorOrZero(px);
            if (Mathf.Abs(value - _bannerHeightPx) < BannerEpsilonPx) return;
            _bannerHeightPx = value;
        }

        public static SafeAreaLayout For(Canvas? canvas, SafeAreaEdges edges, bool keepClearOfBanner)
        {
            var rootCanvas = canvas != null ? canvas.rootCanvas : null;
            var canvasScale = rootCanvas != null ? rootCanvas.scaleFactor : 0f;
#if UNITY_EDITOR
            if (!Application.isPlaying) return ForEditor(rootCanvas, canvasScale, edges, keepClearOfBanner);
#endif
            var dpi = Application.isEditor ? EditorDpi(Screen.width, Screen.height) : Screen.dpi;
            return Calculate(SystemOverride ?? Screen.safeArea, FloorsApply, Screen.width, Screen.height, dpi, canvasScale, _bannerHeightPx, edges, keepClearOfBanner);
        }

        public static SafeAreaLayout Calculate(Rect systemSafeArea, bool applyFloors, int screenWidth, int screenHeight, float dpi, float canvasScale, float bannerHeightPx, SafeAreaEdges edges, bool keepClearOfBanner)
        {
            var banner = SafeAreaCalculator.FloorOrZero(bannerHeightPx);
            var bottomFloor = !applyFloors || banner > 0f ? 0f : SafeAreaCalculator.DpToPixels(SafeAreaCalculator.MinBottomDp, dpi);
            var topFloor = applyFloors ? SafeAreaCalculator.DpToPixels(SafeAreaCalculator.MinTopDp, dpi) : 0f;
            var screen = SafeAreaCalculator.Sanitize(new Rect(0f, 0f, screenWidth, screenHeight), screenWidth, screenHeight);
            var safe = SafeAreaCalculator.ShrinkToMinInsets(systemSafeArea, screenWidth, screenHeight, 0f, bottomFloor, 0f, topFloor);

            var xMin = Takes(edges, SafeAreaEdges.Left) ? safe.xMin : screen.xMin;
            var xMax = Takes(edges, SafeAreaEdges.Right) ? safe.xMax : screen.xMax;
            var yMax = Takes(edges, SafeAreaEdges.Top) ? safe.yMax : screen.yMax;
            var yMin = (Takes(edges, SafeAreaEdges.Bottom) ? safe.yMin : screen.yMin) + (keepClearOfBanner ? banner : 0f);
            var rect = Rect.MinMaxRect(xMin, Mathf.Min(yMin, yMax), xMax, yMax);

            SafeAreaCalculator.CalculateAnchors(rect, screenWidth, screenHeight, out var anchorMin, out var anchorMax);
            return new SafeAreaLayout(new SafeAreaAnchors(anchorMin, anchorMax), BannerUnits(banner, canvasScale), rect);
        }

        public static float EditorBannerPx(float screenWidth, float screenHeight)
        {
            return (IsTabletAspect(screenWidth, screenHeight) ? BannerSizes.TabletDp : BannerSizes.PhoneDp) * EditorDensity(screenWidth, screenHeight);
        }

        internal static float EditorDensity(float screenWidth, float screenHeight)
        {
            if (!float.IsFinite(screenWidth) || screenWidth <= 0f) return 0f;
            if (IsTabletAspect(screenWidth, screenHeight)) return BannerSizes.TabletDensity * screenHeight / BannerSizes.TabletReferenceHeightPx;
            return BannerSizes.PhoneDensity * screenWidth / BannerSizes.PhoneReferenceWidthPx;
        }

        private static float EditorDpi(float screenWidth, float screenHeight)
        {
            return EditorDensity(screenWidth, screenHeight) * SafeAreaCalculator.DpReferenceDpi;
        }

        private static bool IsTabletAspect(float screenWidth, float screenHeight)
        {
            return screenHeight > 0f && screenWidth / screenHeight > BannerSizes.TabletMinAspect;
        }

        internal static bool Takes(SafeAreaEdges edges, SafeAreaEdges edge)
        {
            return (edges & edge) != 0;
        }

        private static float BannerUnits(float bannerPx, float canvasScale)
        {
            return float.IsFinite(canvasScale) && canvasScale > 0f ? bannerPx / canvasScale : 0f;
        }

#if UNITY_EDITOR
        private static SafeAreaLayout ForEditor(Canvas? rootCanvas, float canvasScale, SafeAreaEdges edges, bool keepClearOfBanner)
        {
            var screen = EditorScreen(rootCanvas);
            return Calculate(new Rect(0f, 0f, screen.x, screen.y), FloorsApply, screen.x, screen.y, EditorDpi(screen.x, screen.y), canvasScale, EditorBannerPx(screen.x, screen.y), edges, keepClearOfBanner);
        }

        private static Vector2Int EditorScreen(Canvas? rootCanvas)
        {
            return rootCanvas != null ? Vector2Int.RoundToInt(rootCanvas.pixelRect.size) : new Vector2Int(Screen.width, Screen.height);
        }
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            _bannerHeightPx = 0f;
            SystemOverride = null;
        }
    }
}
