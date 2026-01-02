using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnHealth : IDisposable
    {
        TrnHealthSettings Settings { get; }
    }

    [ExcludeFromCodeCoverage]
    public abstract class TrnHealth : ITrnHealth
    {
        private readonly object _lock = new object();

        public TrnHealth(TrnHealthSettings settings)
        {
            Settings = TrnHealthGuard.ThrowIfInvalid(settings, nameof(settings));
        }

        public TrnHealthSettings Settings { get; }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                lock (_lock)
                {
                    try
                    {
                    }
                    catch
                    {
                        //nothing to do here
                    }
                }
            }
        }
    }
}
