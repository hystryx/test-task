using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TreasureHunt.Config
{
    /// <summary>The source of every config. What it returns lives as long as the provider.</summary>
    public interface IConfigProvider
    {
        UniTask<TConfig> LoadAsync<TConfig>(CancellationToken ct) where TConfig : ScriptableObject;

        /// <summary>Loads every config it knows of, so that later loads do not wait.</summary>
        UniTask PreloadAsync(CancellationToken ct);
    }
}
