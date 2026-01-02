using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceEventRawDataV1 : DeviceEventRawDataV1
    {
        public DateTime ReceivingDate { get; set; }

        public MdmExternalDataSource Source { get; set; }
    }
}
