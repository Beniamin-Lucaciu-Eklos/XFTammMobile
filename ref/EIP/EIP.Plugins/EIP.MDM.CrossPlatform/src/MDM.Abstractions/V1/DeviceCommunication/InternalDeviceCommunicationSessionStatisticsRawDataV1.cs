using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceCommunicationSessionStatisticsRawDataV1 : ITrnDto
    {
        public DeviceCommunicationSessionStatisticsRawDataV1 RawData { get; set; }
        public DateTime ReceivingDate { get; set; }
    }
}
