using System;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnTracesFactory
    {
        ITrnTraces Build();

        void ForceReload();
    }
}
