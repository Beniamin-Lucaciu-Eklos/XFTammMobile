using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceExpectedCommunicationSessionStatisticsV1 : ITrnDto
    {
        public string CompanyId { get; set; }

        public string WarehouseDeviceId { get; set; }

        /// <summary>
        /// DTLY (yyyyMMddHHmmss)
        /// </summary>
        public DateTime ReceivingDate { get; set; }

        /// <summary>
        /// NEXP
        /// </summary>
        public uint ExpectedDeviceCommunications { get; set; }

        /// <summary>
        /// DAT
        /// </summary>
        public InternalDailyDeviceCommunicationsComputationInfoV1 InformationsExpectedCommunications { get; set; }
    }
}
