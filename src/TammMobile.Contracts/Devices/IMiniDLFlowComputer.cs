using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices
{
    public interface IMiniDLFlowComputer
    {
        IDeviceValue<int> VolumesVMSet { get; }

        IDeviceValue<bool> VolumesClearVBNeeded { get; }

        IDeviceValue<bool> VolumesClearVERRAndVBENeeded { get; }
    }
}
