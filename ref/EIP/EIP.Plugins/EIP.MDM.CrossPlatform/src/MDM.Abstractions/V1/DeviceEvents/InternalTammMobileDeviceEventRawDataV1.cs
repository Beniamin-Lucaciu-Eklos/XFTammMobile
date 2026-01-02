using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    [ExcludeFromCodeCoverage]
    public class InternalTammMobileDeviceEventRawDataV1 : TammMobileDeviceEventRawDataV1
    {
        public DateTime ReceivingDate { get; set; }

        public MdmExternalDataSource Source { get; set; }
    }
}
