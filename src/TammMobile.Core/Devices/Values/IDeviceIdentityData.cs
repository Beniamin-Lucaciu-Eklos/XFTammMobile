namespace TammMobile.Core.Devices
{
    public interface IDeviceIdentityData
    {
        IDeviceModel Model { get; }

        bool MustUseKeys { get; }

        ushort FrameCounterShift { get; }

        uint CurrentBaudRate { get; }

        bool IsIdentified { get; set; }
    }

    public abstract class DeviceIdentityData : IDeviceIdentityData
    {
        public DeviceIdentityData(ITMDevice device)
        {
            Device = device;
        }

        public IDeviceModel Model => Device.Model;

        public bool MustUseKeys => Device.MustUseKeys;

        public ushort FrameCounterShift => Device.Model.FrameCounterShift;

        public uint CurrentBaudRate => Device.CommSessionData.CurrentBaudRate;

        protected ITMDevice Device { get; }

        public bool IsIdentified { get; set; }
    }
}
