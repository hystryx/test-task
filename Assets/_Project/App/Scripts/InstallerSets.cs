using System.Collections.Generic;
using TreasureHunt.Common;
using TreasureHunt.Config;
using TreasureHunt.Feedback;
using TreasureHunt.Level;
using TreasureHunt.Meta;
using TreasureHunt.ResourceLoading;
using TreasureHunt.Wallet;
using VContainer.Unity;

namespace TreasureHunt.App
{
    /// <summary>What every scope is made of, in the order of installation.</summary>
    internal static class InstallerSets
    {
        public static readonly IReadOnlyList<IInstaller> Global = new IInstaller[]
        {
            new ResourceLoadingInstaller(),
            new CommonResourcesInstaller(),
            new LevelResourcesInstaller(),
            new MetaResourcesInstaller(),
            new ConfigInstaller(),
            new CommonConfigsInstaller(),
            new LevelConfigsInstaller(),
            new LevelSourceInstaller(),
            new FeedbackInstaller()
        };

        public static readonly IReadOnlyList<IInstaller> App = new IInstaller[]
        {
            new MessagePipeInstaller(),
            new WalletInstaller(),
            new SettingsInstaller(),
            new LevelProgressInstaller()
        };

        public static readonly IReadOnlyList<IInstaller> Meta = new IInstaller[0];

        public static readonly IReadOnlyList<IInstaller> Level = new IInstaller[]
        {
            new RoundLogicInstaller(),
            new LevelScreenInstaller()
        };
    }
}
