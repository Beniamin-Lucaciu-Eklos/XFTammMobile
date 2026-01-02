using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceSecurityTokenOnHesOutcomeV1 : ITrnDto
    {
        public DeviceSecurityTokenOnHesOutcomeV1()
        {
            Token = null;
        }

        [TrnMap(MdmProperty.Result)]
        public bool Result { get; set; }

        [TrnMap(MdmProperty.Keys)]
        public string Token { get; set; }

        [TrnMap(MdmProperty.FailureInfo)]
        public FailureInfoV1 FailureInfo { get; set; }

        [TrnMap(MdmProperty.RawRequest)]
        public string RawRequest { get; set; }

        [TrnMap(MdmProperty.RawResponse)]
        public string RawResponse { get; set; }

        public static DeviceSecurityTokenOnHesOutcomeV1 BuildForFailedOutcome(FailureInfoV1 failureInfo, string rawRequest, string rawResponse)
        {
            return new DeviceSecurityTokenOnHesOutcomeV1()
            {
                Result = false,
                FailureInfo = failureInfo,
                RawRequest = rawRequest,
                RawResponse = rawResponse,
            };
        }

        public static DeviceSecurityTokenOnHesOutcomeV1 BuildForSuccessOutcome(string token, string rawRequest, string rawResponse)
        {
            return new DeviceSecurityTokenOnHesOutcomeV1()
            {
                Result = true,
                Token = token,
                RawRequest = rawRequest,
                RawResponse = rawResponse,
            };
        }
    }
}