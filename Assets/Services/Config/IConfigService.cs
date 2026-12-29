using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TreasureHunt.Config
{
    public interface IConfigService
    {
        UniTask<TConfig> LoadAsync<TConfig>(CancellationToken ct) where TConfig : ScriptableObject;
    }
}
