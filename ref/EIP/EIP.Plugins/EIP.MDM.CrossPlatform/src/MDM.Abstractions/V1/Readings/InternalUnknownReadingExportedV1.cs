using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    public class InternalUnknownReadingExportedV1
    {
        public long Id { get; set; }
        public string DeviceSerialNumber { get; set; }
        public string RemoteReadingId { get; set; }
        public MdmReadingValidity? ValidationStatus { get; set; }
        public string ValidationDetail { get; set; }
        public DateTime? Timestamp { get; set; }
        public MdmReadingMeasureType? PhysicalQuantity { get; set; }
        public MdmReadingType? ReadingType { get; set; }
        public MdmReadingOrigin? Origin { get; set; }
        public double Value { get; set; }
        public double? ValueRate1 { get; set; }
        public double? ValueRate2 { get; set; }
        public double? ValueRate3 { get; set; }
        public double? ValueRate4 { get; set; }
        public double? ValueRate5 { get; set; }
        public double? ValueRate6 { get; set; }
        public MdmDeviceDataDestinationType DestinationType { get; set; }
        public MdmExternalDataSource? Source { get; set; }
        public string InternalCompanyId { get; set; }
        public MdmServiceKind Service { get; set; }
        public string SupplyPointCode { get; set; }
        public DateTime StartSendingDate { get; set; }
        public DateTime ReceivingDate { get; set; }
        public DateTime CreationDate { get; set; }
    }

    public class InternalUnknownReadingExportedSentToMDM2V1 : InternalUnknownReadingExportedV1
    {
        public DateTime ProcessingExportedDate { get; set; }

        public InternalUnknownReadingExportedSentToMDM2V1(InternalUnknownReadingExportedV1 unknownReading, DateTime processingExportedDate)
        {
            Id = unknownReading.Id;
            DeviceSerialNumber = unknownReading.DeviceSerialNumber;
            RemoteReadingId = unknownReading.RemoteReadingId;
            ValidationStatus = unknownReading.ValidationStatus;
            ValidationDetail = unknownReading.ValidationDetail;
            Timestamp = unknownReading.Timestamp;
            PhysicalQuantity = unknownReading.PhysicalQuantity;
            ReadingType = unknownReading.ReadingType;
            Origin = unknownReading.Origin;
            Value = unknownReading.Value;
            ValueRate1 = unknownReading.ValueRate1;
            ValueRate2 = unknownReading.ValueRate2;
            ValueRate3 = unknownReading.ValueRate3;
            ValueRate4 = unknownReading.ValueRate4;
            ValueRate5 = unknownReading.ValueRate5;
            ValueRate6 = unknownReading.ValueRate6;
            DestinationType = unknownReading.DestinationType;
            Source = unknownReading.Source;
            InternalCompanyId = unknownReading.InternalCompanyId;
            Service = unknownReading.Service;
            SupplyPointCode = unknownReading.SupplyPointCode;
            StartSendingDate = unknownReading.StartSendingDate;
            ReceivingDate = unknownReading.ReceivingDate;
            CreationDate = unknownReading.CreationDate;
            ProcessingExportedDate = processingExportedDate;
        }
    }
}
