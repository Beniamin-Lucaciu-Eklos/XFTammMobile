using System;
using TammMobile.Core.Devices.Comm;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace TammMobile.Comm.Device
{
    public class DeviceCommContextHolder : TrnDisposableAction, IDeviceCommContextHolder
    {
        public DeviceCommContextHolder(IDeviceCommContext context, Action disposeDelegate)
            : base(disposeDelegate)
        {
            Context = context;
        }

        public IDeviceCommContext Context { get; }

        public bool ContextAcquired { get { return Context is not null; } }
    }
}
