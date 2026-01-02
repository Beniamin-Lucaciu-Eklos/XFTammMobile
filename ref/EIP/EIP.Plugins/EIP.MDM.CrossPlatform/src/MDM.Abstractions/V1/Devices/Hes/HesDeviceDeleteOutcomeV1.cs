using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Hes
{
    [ExcludeFromCodeCoverage]
    public class HesDeviceDeleteOutcomeV1
    {
        public bool Result { get; set; }
        public FailureInfoV1 FailureInfo { get; set; }
        public string RawRequest { get; set; }
        public string RawResponse { get; set; }

        public static HesDeviceDeleteOutcomeV1 BuildForFailedOutcome(FailureInfoV1 failureInfo, string rawRequest, string rawResponse)
        {
            return new HesDeviceDeleteOutcomeV1()
            {
                Result = false,
                FailureInfo = failureInfo,
                RawRequest = rawRequest,
                RawResponse = rawResponse,
            };
        }

        public static HesDeviceDeleteOutcomeV1 BuildForSuccessOutcome(string rawRequest, string rawResponse)
        {
            return new HesDeviceDeleteOutcomeV1()
            {
                Result = true,
                RawRequest = rawRequest,
                RawResponse = rawResponse,
            };
        }
    }
}
