using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Core.Comm;

namespace TammMobile.Contracts.Devices
{
    public abstract class DeviceCommContext : IDisposable
    {
        public DeviceCommContext(IPhysicalConnectionCreator physicalConnectionCreator)
        {
            PhysicalConnectionCreator = physicalConnectionCreator;
        }

        protected IPhysicalConnectionCreator PhysicalConnectionCreator { get; private set; }

        public IDeviceAdapter Adapter { get; set; }

        public abstract void ForgetAdaptersAndProxies();

        public abstract void UseDevice(ITMUnitOfWork unitOfWork);

        public abstract void StartBackgroundWorks();

        public abstract void PauseBackgroundWorks(int? timeoutMsecs);

        public abstract void Dispose();
    }
}