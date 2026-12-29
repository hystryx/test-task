namespace TreasureHunt.App
{
    internal enum AppState
    {
        Meta,
        Level
    }

    /// <summary>Data only.</summary>
    internal static class AppConnector
    {
        public const AppState Start = AppState.Meta;
    }
}
