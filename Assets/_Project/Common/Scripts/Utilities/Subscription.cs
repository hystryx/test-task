using System;

namespace TreasureHunt.Common
{
    /// <summary>A manual subscription as an IDisposable, to dispose with its owner.</summary>
    public sealed class Subscription : IDisposable
    {
        private readonly Action _unsubscribe;

        public Subscription(Action unsubscribe)
        {
            _unsubscribe = unsubscribe;
        }

        public void Dispose() => _unsubscribe();
    }
}
