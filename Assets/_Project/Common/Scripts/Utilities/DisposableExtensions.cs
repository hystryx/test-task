using System;
using Cysharp.Threading.Tasks;
using Playtika.Controllers;

namespace TreasureHunt.Common
{
    public static class DisposableExtensions
    {
        /// <summary>The controller disposes it when it stops.</summary>
        public static T AddDisposables<T>(this T disposable, ControllerBase controller) where T : IDisposable
        {
            controller.AddDisposable(disposable);
            return disposable;
        }

        public static async UniTask<T> AddDisposables<T>(this UniTask<T> loading, ControllerBase controller)
            where T : IDisposable => (await loading).AddDisposables(controller);
    }
}
