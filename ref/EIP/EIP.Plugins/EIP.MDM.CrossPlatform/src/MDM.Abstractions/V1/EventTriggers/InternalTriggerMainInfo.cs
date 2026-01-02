using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    public class InternalTriggerMainInfo
    {
        public string WarehouseDeviceId { get; set; }

        public MdmServiceKind ServiceKind { get; set; }

        public string SupplyPointCode { get; set; }

        public string OldRemoteReadingId { get; set; }
        public string RemoteReadingId { get; set; }

        public string OldHesProtocolCode { get; set; }
        public string HesProtocolCode { get; set; }

        public DateTime? OldInstallationDate { get; set; }
        public DateTime? InstallationDate { get; set; }

        public string OldSerialNumber { get; set; }
        public string SerialNumber { get; set; }

        public MdmDeviceStatusKind? OldDeviceStatus { get; set; }
        public MdmDeviceStatusKind? DeviceStatus { get; set; }

        public bool DisableClockSynchronization { get; set; }
        public bool OldDisableClockSynchronization { get; set; }

        public string OldIpAddress { get; set; }
        public string IpAddress { get; set; }

        public string OldIpPort { get; set; }
        public string IpPort { get; set; }

        public string OldPrimaryPhoneNumber { get; set; }
        public string PrimaryPhoneNumber { get; set; }

        public string OldSecondaryPhoneNumber { get; set; }
        public string SecondaryPhoneNumber { get; set; }

        public string OldCommunicationModeForElectricService { get; set; }
        public string CommunicationModeForElectricService { get; set; }

        public int? OldPhysicalAddress { get; set; }
        public int? PhysicalAddress { get; set; }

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
