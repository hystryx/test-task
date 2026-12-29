using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TreasureHunt.Config
{
    /// <summary>The source of every config. What it returns lives as long as the provider.</summary>
    public interface IConfigProvider
    {
        UniTask<TConfig> LoadAsync<TConfig>(CancellationToken ct) where TConfig : ScriptableObject;
    }

    /// <summary>Registered for one config type, it replaces the source of that type only.</summary>
    public interface IConfigProvider<TConfig> where TConfig : ScriptableObject
    {
        UniTask<TConfig> LoadAsync(CancellationToken ct);
    }
}
