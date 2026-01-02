using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HandHeld;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    public enum TammMobileActivityResult
    {
        NotExecuted = -1,
        Failed = 0,
        Success = 1,
        PartialSuccess = 2
    }

    [ExcludeFromCodeCoverage]
    public class TammMobileActivityOutcomeV1
    {
        public bool Executed() => Result != (int)TammMobileActivityResult.NotExecuted;

        public string ActivityCode { get; set; }
        public DateTime? ExecutionTimestamp { get; set; }
        public TammMobileWorkOrderReducedV1 WorkOrder { get; set; }

        /// <summary>
        /// <see cref="TammMobileActivityResult"/>
        /// </summary>
        public int Result { get; set; }

        public TammMobileActivityDeviceDataV1 DeviceData { get; set; }
        public TammMobileActivityProgrammingParametersV1 ProgrammingParameters { get; set; }
        public TammMobileDeviceCommunicationSessionV1 DeviceCommunicationSession { get; set; }
        public string ExecutionStrategyCode { get; set; }
        public TammMobileInfoV1 ApplicationInfo { get; set; }
    }
}