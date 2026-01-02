using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDeviceConfiguration
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class EndDeviceConfigurationWriteMeterRegistersOutcomeV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Result)]
        public bool Result { get; set; }

        [TrnMap(MdmProperty.FailureInfo)]
        public FailureInfoV1 FailureInfo { get; set; }

        [TrnMap(MdmProperty.RawTokenRequest)]
        public string RawTokenRequest { get; set; }

        [TrnMap(MdmProperty.RawTokenResponse)]
        public string RawTokenResponse { get; set; }

        [TrnMap(MdmProperty.RawRequest)]
        public string RawRequest { get; set; }

        [TrnMap(MdmProperty.RawResponse)]
        public string RawResponse { get; set; }

        [TrnMap(MdmProperty.ResponseBody)]
        public string ResponseBody { get; set; }

        public static EndDeviceConfigurationWriteMeterRegistersOutcomeV1 BuildForFailedOutcome(string responseBody, FailureInfoV1 failureInfo, string rawRequest, string rawResponse)
        {
            return new EndDeviceConfigurationWriteMeterRegistersOutcomeV1()
            {
                Result = false,
                FailureInfo = failureInfo,
                RawRequest = rawRequest,
                RawResponse = rawResponse,
                ResponseBody = responseBody,
            };
        }

        public static EndDeviceConfigurationWriteMeterRegistersOutcomeV1 BuildForSuccessOutcome(string responseBody, string rawRequest, string rawResponse)
        {
            return new EndDeviceConfigurationWriteMeterRegistersOutcomeV1()
            {
                Result = true,
                RawRequest = rawRequest,
                RawResponse = rawResponse,
                ResponseBody = responseBody,
            };
        }
    }
}