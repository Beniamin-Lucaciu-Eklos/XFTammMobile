using System;

namespace TammMobile.Core.Devices.Comm
{
    public interface IDeviceCommContextHolder : IDisposable
    {
        IDeviceCommContext Context { get; }

        bool ContextAcquired { get; }
    }
}
