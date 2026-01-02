using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceEventProcessingDataV1
    {
        public string Id { get; set; }

        public string DeviceId { get; set; }

        public MdmDeviceEventProcessingStatus ProcessingStatus { get; set; }

        [TrnMap(TammSharedProperty.Info)]
        public DeviceEventInfoV1 Info { get; set; }

        [TrnMap(TammSharedProperty.FurtherInfo)]
        public string FurtherInfo { get; set; }

        [TrnMap(TammSharedProperty.Timestamp)]
        public DateTime? Timestamp { get; set; }
   
        [TrnMap(TammSharedProperty.DeviceCommunicationDate)]
        public DateTime? DeviceCommunicationDate { get; set; }

        public DateTime ReceivingDate { get; set; }

        public MdmExternalDataSource Source { get; set; }
    }
}
