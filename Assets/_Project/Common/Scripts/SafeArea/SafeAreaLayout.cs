#nullable enable
using System;
using UnityEngine;

namespace TreasureHunt.Common
{
    public readonly struct SafeAreaAnchors
    {
        public readonly Vector2 Min;
        public readonly Vector2 Max;

        public SafeAreaAnchors(Vector2 min, Vector2 max)
        {
            Min = min;
            Max = max;
        }
    }

    public readonly struct SafeAreaLayout
    {
        public readonly SafeAreaAnchors Anchors;
        public readonly float BannerHeightUnits;
        public readonly Rect RectPx;

        public SafeAreaLayout(SafeAreaAnchors anchors, float bannerHeightUnits, Rect rectPx)
        {
            Anchors = anchors;
            BannerHeightUnits = bannerHeightUnits;
            RectPx = rectPx;
        }
    }

    public readonly struct SafeAreaInsets : IEquatable<SafeAreaInsets>
    {
        public readonly float Top;
        public readonly float Bottom;
        public readonly float Left;
        public readonly float Right;

        public SafeAreaInsets(float top, float bottom, float left, float right)
        {
            Top = top;
            Bottom = bottom;
            Left = left;
            Right = right;
        }

        public bool Equals(SafeAreaInsets other)
        {
            return Top == other.Top && Bottom == other.Bottom && Left == other.Left && Right == other.Right;
        }

        public override bool Equals(object? obj)
        {
            return obj is SafeAreaInsets other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Top, Bottom, Left, Right);
        }
    }
}
