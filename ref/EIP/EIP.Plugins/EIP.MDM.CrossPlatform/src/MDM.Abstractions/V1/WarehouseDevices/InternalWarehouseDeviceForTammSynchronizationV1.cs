using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices
{
    public class InternalWarehouseDeviceForTammSynchronizationV1 : ICoreTablesSynchronizationFields
    {
        public MdmServiceKind Service { get; set; }

        public string HesProtocolCode { get; set; }

        public string RemoteReadingId { get; set; }

        public bool DisableClockSynchronization { get; set; }

        public DateTime? InstallationDate { get; set; }

        public DateTime? RemovalDate { get; set; }

        public string SerialNumber { get; set; }

        public MdmDeviceStatusKind? DeviceStatus { get; set; }

        public MdmCommunicationModeForElectricService? CommunicationModeForElectricDevices { get; set; }

        public string ConvertToLiteral()
        {
            return @$"{HesProtocolCode}|{RemoteReadingId}|{DisableClockSynchronization}|{SerialNumber}|{DeviceStatus}";
        }
    }
}
