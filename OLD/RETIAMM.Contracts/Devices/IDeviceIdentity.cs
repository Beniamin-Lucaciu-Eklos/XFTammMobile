using TammMobile.Contracts.IValue;
using TammMobile.Contracts.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public interface IDeviceIdentity : IClearable, ITakingValues<IDeviceIdentity>
    {
        string Idn { get; }
        PROFValues Profile { get; }

        IDeviceKeys Keys { get; }

        IDeviceValue<string> SerialNumber { get; }
        IDeviceValue<uint> IMFrameCounter { get; }
        IDeviceValue<uint> MGFrameCounter { get; }
        IDeviceValue<string> MeteringPointID { get; }
        IDeviceValue<string> MetrologicalFirmwareVersion { get; }
        IDeviceValue<string> NonMetrologicalFirmwareVersion { get; }
        IDeviceValue<string> FirmwareVersionH { get; }
        IDeviceValue<byte[]> FirmwareVersionHAsBytes { get; }
        IDeviceValue<string> FirmwareVersionL { get; }
        IDeviceValue<byte[]> FirmwareVersionLAsBytes { get; }
        IDeviceValue<string> FirmwareVersion { get; }

        IDeviceValue<string> DeviceID { get; }
        IDeviceValue<string> ManufacturerID { get; }

        IDeviceModel Model { get; }

        bool CanChangeDeviceModel { get; set; }

        DeviceCommSessionData CommSessionData { get; }

        bool IsWellFormed { get; }
    }
}
