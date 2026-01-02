using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    public class InternalUnknownDeviceEventExportedV1
    {
        public long Id { get; set; }
        public string DeviceSerialNumber { get; set; }
        public string RemoteReadingId { get; set; }
        public MdmDeviceEvent? Value { get; set; }
        public string RawCode { get; set; }
        public string RawDescription { get; set; }
        public MdmDeviceEventTiming? Timing { get; set; }
        public MdmDeviceEventQueue? Queue { get; set; }
        public long? ProgressiveValue { get; set; }
        public string FurtherInfo { get; set; }
        public DateTime? Timestamp { get; set; }
        public DateTime? DeviceCommunicationDate { get; set; }
        public MdmDeviceDataDestinationType DestinationType { get; set; }
        public MdmExternalDataSource? Source { get; set; }
        public string InternalCompanyId { get; set; }
        public MdmServiceKind Service { get; set; }
        public string SupplyPointCode { get; set; }
        public DateTime StartSendingDate { get; set; }
        public DateTime ReceivingDate { get; set; }
        public DateTime CreationDate { get; set; }
    }

    public class InternalUnknownDeviceEventExportedSentToMDM2V1 : InternalUnknownDeviceEventExportedV1
    {
        public DateTime ProcessingExportedDate { get; set; }

        public InternalUnknownDeviceEventExportedSentToMDM2V1(InternalUnknownDeviceEventExportedV1 unknownDeviceEvent, DateTime processingExportedDate)
        {
            Id = unknownDeviceEvent.Id;
            DeviceSerialNumber = unknownDeviceEvent.DeviceSerialNumber;
            RemoteReadingId = unknownDeviceEvent.RemoteReadingId;
            Value = unknownDeviceEvent.Value;
            RawCode = unknownDeviceEvent.RawCode;
            RawDescription = unknownDeviceEvent.RawDescription;
            Timing = unknownDeviceEvent.Timing;
            Queue = unknownDeviceEvent.Queue;
            ProgressiveValue = unknownDeviceEvent.ProgressiveValue;
            FurtherInfo = unknownDeviceEvent.FurtherInfo;
            Timestamp = unknownDeviceEvent.Timestamp;
            DeviceCommunicationDate = unknownDeviceEvent.DeviceCommunicationDate;
            DestinationType = unknownDeviceEvent.DestinationType;
            Source = unknownDeviceEvent.Source;
            InternalCompanyId = unknownDeviceEvent.InternalCompanyId;
            Service = unknownDeviceEvent.Service;
            SupplyPointCode = unknownDeviceEvent.SupplyPointCode;
            StartSendingDate = unknownDeviceEvent.StartSendingDate;
            ReceivingDate = unknownDeviceEvent.ReceivingDate;
            CreationDate = unknownDeviceEvent.CreationDate;
            ProcessingExportedDate = processingExportedDate;
        }
    }
}
