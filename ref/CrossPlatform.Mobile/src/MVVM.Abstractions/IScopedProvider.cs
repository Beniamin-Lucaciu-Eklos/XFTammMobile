using System;

namespace Terranova.CrossPlatform.Mobile.MVVM.Ioc;

public interface IScopedProvider : IContainerProvider, IDisposable
{
    bool IsAttached { get; set; }

    IScopedProvider CreateChildScope();
}
