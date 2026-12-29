using UnityEngine;

namespace Superb.Core.Utilities
{
    internal readonly struct SafeAreaAdjustment
    {
        public readonly Vector2 SizeDelta;
        public readonly Vector2 AnchoredPosition;

        public SafeAreaAdjustment(Vector2 sizeDelta, Vector2 anchoredPosition)
        {
            SizeDelta = sizeDelta;
            AnchoredPosition = anchoredPosition;
        }
    }

    internal static class SafeAreaCalculator
    {
        public const float DpReferenceDpi = 160f;
        public const float MinBottomDp = 34f;
        public const float MinTopDp = 34f;

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private static bool IsFinite(Rect rect)
        {
            return IsFinite(rect.xMin) && IsFinite(rect.yMin) && IsFinite(rect.xMax) && IsFinite(rect.yMax);
        }

        private static bool IsValidScreen(float screenWidth, float screenHeight)
        {
            return IsFinite(screenWidth) && IsFinite(screenHeight) && screenWidth > 0f && screenHeight > 0f;
        }

        internal static float FloorOrZero(float value)
        {
            return IsFinite(value) && value > 0f ? value : 0f;
        }

        public static Rect Sanitize(Rect safeArea, float screenWidth, float screenHeight)
        {
            if (!IsValidScreen(screenWidth, screenHeight))
                return new Rect(0f, 0f, IsFinite(screenWidth) ? Mathf.Max(0f, screenWidth) : 0f, IsFinite(screenHeight) ? Mathf.Max(0f, screenHeight) : 0f);

            if (!IsFinite(safeArea))
                return new Rect(0f, 0f, screenWidth, screenHeight);

            var xMin = Mathf.Clamp(safeArea.xMin, 0f, screenWidth);
            var yMin = Mathf.Clamp(safeArea.yMin, 0f, screenHeight);
            var xMax = Mathf.Clamp(safeArea.xMax, 0f, screenWidth);
            var yMax = Mathf.Clamp(safeArea.yMax, 0f, screenHeight);

            if (xMax <= xMin || yMax <= yMin)
                return new Rect(0f, 0f, screenWidth, screenHeight);

            return Rect.MinMaxRect(xMin, yMin, xMax, yMax);
        }

        public static float DpToPixels(float dp, float dpi)
        {
            if (!IsFinite(dp) || dp <= 0f)
                return 0f;

            var factor = IsFinite(dpi) && dpi > 0f ? dpi / DpReferenceDpi : 1f;
            return dp * factor;
        }

        public static Rect ShrinkToMinInsets(
            Rect safeArea,
            float screenWidth,
            float screenHeight,
            float minLeft,
            float minBottom,
            float minRight,
            float minTop)
        {
            var safe = Sanitize(safeArea, screenWidth, screenHeight);

            if (!IsValidScreen(screenWidth, screenHeight))
                return safe;

            var xMin = Mathf.Max(safe.xMin, FloorOrZero(minLeft));
            var yMin = Mathf.Max(safe.yMin, FloorOrZero(minBottom));
            var xMax = Mathf.Min(safe.xMax, screenWidth - FloorOrZero(minRight));
            var yMax = Mathf.Min(safe.yMax, screenHeight - FloorOrZero(minTop));

            if (xMax <= xMin)
            {
                xMin = safe.xMin;
                xMax = safe.xMax;
            }

            if (yMax <= yMin)
            {
                yMin = safe.yMin;
                yMax = safe.yMax;
            }

            return Rect.MinMaxRect(xMin, yMin, xMax, yMax);
        }

        public static SafeAreaAdjustment CalculateAdjustment(
            Rect safeArea,
            float screenWidth,
            float screenHeight,
            SafeAreaEdges edges,
            Vector2 pivot,
            Vector2 originalSizeDelta,
            Vector2 originalAnchoredPosition)
        {
            if (!IsValidScreen(screenWidth, screenHeight) || !IsFinite(safeArea))
                return new SafeAreaAdjustment(originalSizeDelta, originalAnchoredPosition);

            var safe = Sanitize(safeArea, screenWidth, screenHeight);

            var sizeDelta = Vector2.zero;
            var position = Vector2.zero;

            if ((edges & SafeAreaEdges.Bottom) != 0)
            {
                var inset = safe.yMin;
                sizeDelta.y -= inset;
                position.y += inset * (1f - pivot.y);
            }

            if ((edges & SafeAreaEdges.Top) != 0)
            {
                var inset = screenHeight - safe.yMax;
                sizeDelta.y -= inset;
                position.y -= inset * pivot.y;
            }

            if ((edges & SafeAreaEdges.Left) != 0)
            {
                var inset = safe.xMin;
                sizeDelta.x -= inset;
                position.x += inset * (1f - pivot.x);
            }

            if ((edges & SafeAreaEdges.Right) != 0)
            {
                var inset = screenWidth - safe.xMax;
                sizeDelta.x -= inset;
                position.x -= inset * pivot.x;
            }

            return new SafeAreaAdjustment(
                originalSizeDelta + sizeDelta,
                originalAnchoredPosition + position);
        }

        public static void CalculateAnchors(
            Rect safeArea,
            float screenWidth,
            float screenHeight,
            out Vector2 anchorMin,
            out Vector2 anchorMax)
        {
            if (!IsValidScreen(screenWidth, screenHeight))
            {
                anchorMin = Vector2.zero;
                anchorMax = Vector2.one;
                return;
            }

            var safe = Sanitize(safeArea, screenWidth, screenHeight);
            anchorMin = new Vector2(safe.xMin / screenWidth, safe.yMin / screenHeight);
            anchorMax = new Vector2(safe.xMax / screenWidth, safe.yMax / screenHeight);
        }
    }
}
