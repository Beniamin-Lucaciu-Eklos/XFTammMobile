using TammMobile.Core.Devices;

namespace TammMobile.Common.Devices
{
    public class MiniDLFlowComputer : IMiniDLFlowComputer
    {
        public MiniDLFlowComputer()
        {
            VolumesVMSet = new DeviceValue<int>("VolumesVmSet");
            VolumesClearVBNeeded = new DeviceValue<bool>("VolumesClearVBNeeded");
            VolumesClearVERRAndVBENeeded = new DeviceValue<bool>("VolumesClearVERRAndVBENeeded");
        }

        public IDeviceValue<int> VolumesVMSet { get; protected set; }
        public IDeviceValue<bool> VolumesClearVBNeeded { get; protected set; }
        public IDeviceValue<bool> VolumesClearVERRAndVBENeeded { get; protected set; }
    }
}