using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly
{
    public class InternalUnknownHourlyLoadProfileExportedV1
    {
        public long Id { get; set; }
        public string DeviceSerialNumber { get; set; }
        public string RemoteReadingId { get; set; }
        public DateTime? Timestamp { get; set; }
        public MdmHourlyLoadProfilePhysicalQuantity? PhysicalQuantity { get; set; }
        public double?[] Values { get; set; }
        public MdmLoadProfileValidityRawData?[] Checks { get; set; }
        public MdmDeviceDataDestinationType DestinationType { get; set; }
        public MdmExternalDataSource? Source { get; set; }
        public string InternalCompanyId { get; set; }
        public MdmServiceKind Service { get; set; }
        public string SupplyPointCode { get; set; }
        public DateTime StartSendingDate { get; set; }
        public DateTime ReceivingDate { get; set; }
        public DateTime CreationDate { get; set; }
    }

    public class InternalUnknownHourlyLoadProfileExportedSentToMDM2V1 : InternalUnknownHourlyLoadProfileExportedV1
    {
        public DateTime ProcessingExportedDate { get; set; }

        public InternalUnknownHourlyLoadProfileExportedSentToMDM2V1(InternalUnknownHourlyLoadProfileExportedV1 unknownHourlyLoadProfile, DateTime processingExportedDate)
        {
            Id = unknownHourlyLoadProfile.Id;
            DeviceSerialNumber = unknownHourlyLoadProfile.DeviceSerialNumber;
            RemoteReadingId = unknownHourlyLoadProfile.RemoteReadingId;
            Timestamp = unknownHourlyLoadProfile.Timestamp;
            PhysicalQuantity = unknownHourlyLoadProfile.PhysicalQuantity;
            Values = unknownHourlyLoadProfile.Values;
            Checks = unknownHourlyLoadProfile.Checks;
            DestinationType = unknownHourlyLoadProfile.DestinationType;
            Source = unknownHourlyLoadProfile.Source;
            InternalCompanyId = unknownHourlyLoadProfile.InternalCompanyId;
            Service = unknownHourlyLoadProfile.Service;
            SupplyPointCode = unknownHourlyLoadProfile.SupplyPointCode;
            StartSendingDate = unknownHourlyLoadProfile.StartSendingDate;
            ReceivingDate = unknownHourlyLoadProfile.ReceivingDate;
            CreationDate = unknownHourlyLoadProfile.CreationDate;
            ProcessingExportedDate = processingExportedDate;
        }
    }
}
