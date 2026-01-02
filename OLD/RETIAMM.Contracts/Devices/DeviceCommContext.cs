using TammMobile.Contracts.Comm.Layers;
using TammMobile.Contracts.Security;
using TammMobile.Contracts.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public abstract class DeviceCommContext : IDisposable
    {
        public DeviceCommContext(IPhysicalConnectionCreator physicalConnectionCreator,
                                            Func<IAMMServiceProxy> createSvcAMM)
        {
            PhysicalConnectionCreator = physicalConnectionCreator;
            CreateSvcAMM = createSvcAMM;
        }

        protected IPhysicalConnectionCreator PhysicalConnectionCreator { get; private set; }

        protected Func<IAMMServiceProxy> CreateSvcAMM { get; private set; }

        public IDeviceAdapter Adapter { get; set; }

        public IAMMServiceProxy AMMService { get; set; }

        public abstract void ForgetAdaptersAndProxies();

        public abstract void UseDevice(IDevice device);

        public abstract void StartBackgroundWorks();

        public abstract void PauseBackgroundWorks(int? timeoutMsecs);

        public abstract void Dispose();
    }
}