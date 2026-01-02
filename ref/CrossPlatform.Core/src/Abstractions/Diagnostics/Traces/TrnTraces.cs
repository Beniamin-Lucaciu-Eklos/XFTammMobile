using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnTraces : IDisposable
    {
        TrnTracesSettings Settings { get; }
    }

    [ExcludeFromCodeCoverage]
    public abstract class TrnTraces : ITrnTraces
    {
        private readonly object _lock = new object();

        public TrnTraces(TrnTracesSettings settings)
        {
            Settings = TrnTracesGuard.ThrowIfInvalid(settings, nameof(settings));
        }

        public TrnTracesSettings Settings { get; }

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
