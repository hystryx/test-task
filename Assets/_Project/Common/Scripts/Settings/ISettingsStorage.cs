using System.Collections.Generic;

namespace TreasureHunt.Common
{
    /// <summary>Keeps only what the player has saved. The rest comes from DefaultSettingsConfig.</summary>
    public interface ISettingsStorage
    {
        IReadOnlyDictionary<SettingId, bool> Load();
        void Save(IReadOnlyDictionary<SettingId, bool> saved);
    }
}
