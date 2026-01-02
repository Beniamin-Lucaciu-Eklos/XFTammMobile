using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceSecurityKeysSearchOnHesOutcomeV1 : ITrnDto
    {
        public DeviceSecurityKeysSearchOnHesOutcomeV1()
        {
            Keys = new List<SecurityKeyV1>();
        }

        [TrnMap(MdmProperty.Result)]
        public bool Result { get; set; }

        [TrnMap(MdmProperty.Keys)]
        public List<SecurityKeyV1> Keys { get; set; }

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

        public static DeviceSecurityKeysSearchOnHesOutcomeV1 BuildForFailedOutcome(FailureInfoV1 failureInfo, string rawRequest, string rawResponse)
        {
            return new DeviceSecurityKeysSearchOnHesOutcomeV1()
            {
                Result = false,
                FailureInfo = failureInfo,
                RawRequest = rawRequest,
                RawResponse = rawResponse,
            };
        }

        public static DeviceSecurityKeysSearchOnHesOutcomeV1 BuildForSuccessOutcome(List<SecurityKeyV1> keys, string rawRequest, string rawResponse)
        {
            return new DeviceSecurityKeysSearchOnHesOutcomeV1()
            {
                Result = true,
                Keys = keys ?? new List<SecurityKeyV1>(),
                RawRequest = rawRequest,
                RawResponse = rawResponse,
            };
        }
    }
}