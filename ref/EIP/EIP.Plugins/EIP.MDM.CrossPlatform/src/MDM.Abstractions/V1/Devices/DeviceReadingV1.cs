using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceReadingV1 : ITrnDto
    {
        public string CompanyId { get; set; }
        public string DeviceId { get; set; }
        public InternalReadingRawDataV1 Reading { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class InternalDeviceReadingForProcessingV1 : ITrnDto
    {
        public Guid? HesTicket { get; set; }
        public string CompanyId { get; set; }
        public string DeviceId { get; set; }
        public InternalReadingRawDataV1 Reading { get; set; }
    }
}
