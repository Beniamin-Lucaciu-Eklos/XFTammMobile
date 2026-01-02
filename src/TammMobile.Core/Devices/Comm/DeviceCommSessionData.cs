using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices.Comm
{
    public class DeviceCommSessionData : ITrnAcquireService<DeviceCommSessionData>, ITrnCloneService<DeviceCommSessionData>
    {
        private IDeviceIdentity _parent;

        public DeviceCommSessionData(IDeviceIdentity parent)
        {
            _parent = parent;
            Clear();
        }

        public void Clear()
        {
            IdentificationCanceled = false;
            IsConnected = false;
            CurrentBaudRate = 0;
            CurrentCommunicationMode = CommunicationMode.Undefined;
            SerialNumber.Invalidate();
            IMFrameCounter.Invalidate();
            MGFrameCounter.Invalidate();

            FirmwareVersionH.Invalidate();
            FirmwareVersionHAsBytes.Invalidate();
            FirmwareVersionL.Invalidate();
            FirmwareVersionLAsBytes.Invalidate();
        }

        public DeviceCommSessionData Clone()
        {
            //TODO
            return null;
        }

        public virtual DeviceCommSessionData Acquire(DeviceCommSessionData other)
        {
            if (other is not null && other != this)
            {
                IdentificationCanceled = other.IdentificationCanceled;
                IsConnected = other.IsConnected;
                CurrentBaudRate = other.CurrentBaudRate;
                CurrentCommunicationMode = other.CurrentCommunicationMode;
                SerialNumber.Acquire(other.SerialNumber);
                IMFrameCounter.Acquire(other.IMFrameCounter);
                MGFrameCounter.Acquire(other.MGFrameCounter);

                FirmwareVersionH.Acquire(other.FirmwareVersionH);
                FirmwareVersionHAsBytes.Acquire(other.FirmwareVersionHAsBytes);
                FirmwareVersionL.Acquire(other.FirmwareVersionL);
                FirmwareVersionLAsBytes.Acquire(other.FirmwareVersionLAsBytes);
            }

            return this;
        }

        public bool IdentificationCanceled { get; set; }

        public bool IsConnected { get; set; }

        public uint CurrentBaudRate { get; set; }

        public CommunicationMode CurrentCommunicationMode { get; set; }

        public IDeviceValue<string> SerialNumber { get { return _parent.SerialNumber; } }

        public IDeviceValue<uint> IMFrameCounter { get { return _parent.IMFrameCounter; } }
        public IDeviceValue<uint> MGFrameCounter { get { return _parent.MGFrameCounter; } }

        public IDeviceValue<string> FirmwareVersionH { get { return _parent.FirmwareVersionH; } }
        public IDeviceValue<byte[]> FirmwareVersionHAsBytes { get { return _parent.FirmwareVersionHAsBytes; } }
        public IDeviceValue<string> FirmwareVersionL { get { return _parent.FirmwareVersionL; } }
        public IDeviceValue<byte[]> FirmwareVersionLAsBytes { get { return _parent.FirmwareVersionLAsBytes; } }
    }
}