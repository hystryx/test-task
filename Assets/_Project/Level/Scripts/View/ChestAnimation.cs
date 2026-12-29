namespace TreasureHunt.Level
{
    /// <summary>State and parameter names of the chest Animator.</summary>
    public static class ChestAnimation
    {
        public const string Closed = "Closed";
        public const string Opening = "Opening";
        public const string Closing = "Closing";
        public const string Opened = "Opened";
        public const string Winning = "Winning";
        /// <summary>Float multiplying the speed of Opening: clip length / OpeningSeconds.</summary>
        public const string OpeningSpeed = "OpeningSpeed";
    }
}
