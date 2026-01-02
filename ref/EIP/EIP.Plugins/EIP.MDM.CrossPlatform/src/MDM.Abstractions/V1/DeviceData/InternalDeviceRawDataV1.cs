using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceRawDataV1 : DeviceRawDataV1
    {
        public DateTime ReceivingDate { get; set; }

        public MdmExternalSoftware Source { get; set; }

        public MdmDataSourceKind DataSourceKind { get; set; }
    }
}
