using TammMobile.Contracts.Comm.Layers;
using TammMobile.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public class DeviceCommSessionData : ITakingValues<DeviceCommSessionData>
    {
        private IDeviceIdentity _parent;

        public DeviceCommSessionData(IDeviceIdentity parent)
        {
            _parent = parent;
            Clear();
        }

        public void Clear()
        {
            IsIdentified = false;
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

        public DeviceCommSessionData GetValuesFrom(DeviceCommSessionData other)
        {
            if (other != null)
            {
                IsIdentified = other.IsIdentified;
                IdentificationCanceled = other.IdentificationCanceled;
                IsConnected = other.IsConnected;
                CurrentBaudRate = other.CurrentBaudRate;
                CurrentCommunicationMode = other.CurrentCommunicationMode;
                SerialNumber.SetValue(other.SerialNumber.Value, other.SerialNumber.ValueException, other.SerialNumber.IsExpected);
                IMFrameCounter.SetValue(other.IMFrameCounter.Value, other.IMFrameCounter.ValueException, other.IMFrameCounter.IsExpected);
                MGFrameCounter.SetValue(other.MGFrameCounter.Value, other.MGFrameCounter.ValueException, other.MGFrameCounter.IsExpected);

                FirmwareVersionH.SetValue(other.FirmwareVersionH.Value, other.FirmwareVersionH.ValueException);
                FirmwareVersionHAsBytes.SetValue(other.FirmwareVersionHAsBytes.Value, other.FirmwareVersionHAsBytes.ValueException);
                FirmwareVersionL.SetValue(other.FirmwareVersionL.Value, other.FirmwareVersionL.ValueException);
                FirmwareVersionLAsBytes.SetValue(other.FirmwareVersionLAsBytes.Value, other.FirmwareVersionLAsBytes.ValueException);
            }

            return this;
        }

        public bool IsIdentified { get; set; }

        public bool IdentificationCanceled { get; set; }

        public bool IsConnected { get; set; }

        public int CurrentBaudRate { get; set; }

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