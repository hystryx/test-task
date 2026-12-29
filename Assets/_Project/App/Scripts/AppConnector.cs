namespace TreasureHunt.App
{
    internal enum AppState
    {
        Meta,
        Level
    }

    /// <summary>
    /// Data only. Each state has its scope controller: Meta is MetaScopeController,
    /// Level is LevelScopeController.
    /// </summary>
    internal static class AppConnector
    {
        public const AppState Start = AppState.Meta;
    }
}
