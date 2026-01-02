using System;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnHealthFactory
    {
        ITrnHealth Build();

        void ForceReload();
    }
}
