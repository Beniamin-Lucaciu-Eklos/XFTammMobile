using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters
{
    public class InternalSupplyPointMeterForTammSynchronizationV1 : ICoreTablesSynchronizationFields
    {
        public string SupplyPointId { get; set; }

        public string DeviceId { get; set; }
        public DateTime? InstallationDate { get; set; }

        public DateTime? RemovalDate { get; set; }

        public string IpAddress { get; set; }

        public string IpPort { get; set; }

        public string PrimaryPhoneNumber { get; set; }

        public string SecondaryPhoneNumber { get; set; }

        public string CommunicationModeForElectricService { get; set; }

        public string HesProtocolCode { get; set; }

        public string RemoteReadingId { get; set; }

        public int? PhysicalAddress { get; set; }

        public MdmServiceKind ServiceKind { get; set; }

        public MdmPhysicalDeliveryPointsCategory? PhysicalDeliveryPointsCategory { get; set; }

        public string SerialNumber { get; set; }

        public MdmDeviceStatusKind? DeviceStatus { get; set; }

        public bool DisableClockSynchronization { get; set; }

        public string ConvertToLiteral()
        {
            return @$"{ (InstallationDate.HasValue ? InstallationDate.Value.ToString("yyyyMMddHHmmss") : "" ) }|{ (RemovalDate.HasValue ? RemovalDate.Value.ToString("yyyyMMddHHmmss") : "") }|{IpAddress}|{IpPort}|{PrimaryPhoneNumber}|{SecondaryPhoneNumber}|{CommunicationModeForElectricService}|{PhysicalAddress}";
        }

        public string BuildFullIpAddress()
        {
            if (IpAddress.IsNullOrWhiteSpace())
                return string.Empty;

            if (IpPort.IsNullOrWhiteSpace())
                return IpAddress;
            else
                return $"{IpAddress}:{IpPort}";
        }
    }
}
