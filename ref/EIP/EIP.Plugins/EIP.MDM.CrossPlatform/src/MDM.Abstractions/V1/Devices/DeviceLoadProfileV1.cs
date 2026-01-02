using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceLoadProfileForProcessingV1 : ITrnDto
    {
        public Guid? HesTicket { get; set; }
        public string CompanyId { get; set; }
        public string DeviceId { get; set; }
        public InternalQuarterHourLoadProfileRawDataV1 LoadProfile { get; set; }
    }
}
