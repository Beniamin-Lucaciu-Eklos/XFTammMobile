using System;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    /// <summary>
    /// Represents a service that is initialized during the application construction.
    /// </summary>
    /// <remarks>
    /// This service is initialized during the TrnAppBuilder.Build() method. It is
    /// executed once per application using the root service provider.
    /// </remarks>
    public interface ITrnDIInitializeService
    {
        void Initialize(IServiceProvider serviceProvider);
    }

    /// <summary>
    /// Represents a scoped service that is initialized 
    /// </summary>
    public interface ITrnDIInitializeScopedService
    {
        void Initialize(IServiceProvider serviceProvider);
    }
}
