using System.Linq;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.ViewModels
{
    public interface IDeviceIdentificationInfo : ITrnAcquireService<IDeviceIdentificationInfo>, ITrnCloneService<IDeviceIdentificationInfo>
    {
        IdentifyReason IdentifyReason { get; set; }
        IDeviceModel DeviceModel { get; }
        bool CanChangeDeviceModel { get; }
        string SerialNumber { get; set; }
        bool IsMaintenanceOnProgrammedDevice { get; set; }

        IDeviceSecurityKeys Keys { get; }
        bool MustUseKeys { get; set; }
        bool MustDownloadKeys { get; set; }
        uint SelectedBaudRate { get; set; }
        ITrnLogger Logger { get; }
    }

    public class DeviceIdentificationInfo : IDeviceIdentificationInfo
    {
        public DeviceIdentificationInfo(IdentifyReason identifyReason, IDeviceIdentity device)
        {
            IdentifyReason = identifyReason;
            DeviceModel = new DeviceModel();
            DeviceModel.Acquire(device.Model);
            SerialNumber = device.SerialNumber.Value;
            IsMaintenanceOnProgrammedDevice = false;

            Keys = DeviceSecurityKeys.Create();
            Keys.Acquire(device.Keys);
            MustUseKeys = true;
            MustDownloadKeys = false;

            if (device.CommSessionData.CurrentBaudRate > 0)
            {
                SelectedBaudRate = device.CommSessionData.CurrentBaudRate;
            }
            else
            {
                SelectedBaudRate = device.Model.CommParameters.BaudRates.First();
            }

            Logger = device.Logger;
        }

        public virtual IDeviceIdentificationInfo Acquire(IDeviceIdentificationInfo other)
        {
            if (other is not null && other != this)
            {
                IdentifyReason = other.IdentifyReason;
                DeviceModel.Acquire(other.DeviceModel);
                SerialNumber = other.SerialNumber;
                IsMaintenanceOnProgrammedDevice = other.IsMaintenanceOnProgrammedDevice;

                Keys.Acquire(other.Keys);
                MustUseKeys = other.MustUseKeys;
                MustDownloadKeys = other.MustDownloadKeys;
                SelectedBaudRate = other.SelectedBaudRate;
                Logger = other.Logger;
            }

            return this;
        }

        public IDeviceIdentificationInfo Clone()
        {
            var device = new TMDevice(nameof(IDeviceIdentificationInfo), DeviceModel, Logger);

            device.SerialNumber.Value = SerialNumber;
            device.Keys.Acquire(Keys);

            return new DeviceIdentificationInfo(IdentifyReason, device)
                    .Acquire(this);
        }

        public IdentifyReason IdentifyReason { get; set; }

        public IDeviceModel DeviceModel { get; }

        public bool CanChangeDeviceModel => IdentifyReason == IdentifyReason.Detect;

        public string SerialNumber { get; set; }

        public bool IsMaintenanceOnProgrammedDevice { get; set; }

        public IDeviceSecurityKeys Keys { get; private set; }

        public bool MustUseKeys { get; set; }

        public bool MustDownloadKeys { get; set; }

        public uint SelectedBaudRate { get; set; }

        public ITrnLogger Logger { get; private set; }

        public override string ToString()
        {
            return new TrnStringBuilder(IdentifyReason)
                        .Add(DeviceModel.Kind)
                        .Add(SerialNumber)
                        .Add(nameof(IsMaintenanceOnProgrammedDevice), IsMaintenanceOnProgrammedDevice)
                        .Add(Keys)
                        .Add(nameof(MustUseKeys), MustUseKeys)
                        .Add(nameof(MustDownloadKeys), MustDownloadKeys);
        }
    }

    public class DeviceIdentificationOutcome
    {
        public ITMDevice Device { get; set; }

        public IDeviceActivity ActivityForReading { get; set; }
    }
}