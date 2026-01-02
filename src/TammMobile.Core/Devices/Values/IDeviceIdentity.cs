using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Devices.Values.Historical;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Devices
{
    public interface IDeviceIdentity : ITrnAcquireService<IDeviceIdentity>, ITrnClearService<IDeviceIdentity>
    {
        string Id { get; }

        string CompanyId { get; }
        ProfValue Profile { get; }

        IDeviceSecurityKeys Keys { get; }

        bool MustUseKeys { get; }

        IDeviceValue<string> SerialNumber { get; }

        IDeviceValue<string> AssociatedMeterSerialNumber { get; }

        IDeviceValue<uint> IMFrameCounter { get; }
        IDeviceValue<uint> MGFrameCounter { get; }
        IDeviceValue<string> SupplyPointCode { get; }

        IDeviceValue<DeviceHistoricalScheme> HistoricalScheme { get; }

        IDeviceValue<string> MetrologicalFirmwareVersion { get; }
        IDeviceValue<string> NonMetrologicalFirmwareVersion { get; }
        IDeviceValue<string> FirmwareVersionH { get; }
        IDeviceValue<byte[]> FirmwareVersionHAsBytes { get; }
        IDeviceValue<string> FirmwareVersionL { get; }
        IDeviceValue<byte[]> FirmwareVersionLAsBytes { get; }
        IDeviceValue<string> FirmwareVersion { get; }

        IDeviceValue<string> DeviceId { get; }
        IDeviceValue<string> ManufacturerID { get; }

        IDeviceModel Model { get; }

        bool CanChangeDeviceModel { get; set; }

        DeviceCommSessionData CommSessionData { get; }

        bool IsWellFormed { get; }

        ITrnLogger Logger { get; }
    }
}
