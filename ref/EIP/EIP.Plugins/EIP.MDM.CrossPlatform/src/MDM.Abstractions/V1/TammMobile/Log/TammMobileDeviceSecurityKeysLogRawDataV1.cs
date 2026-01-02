using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log
{
    [ExcludeFromCodeCoverage]
    public class TammMobileDeviceSecurityKeysLogRawDataV1 : ITammMobileLogRawDataV1
    {
        public string DeviceId { get; set; }

        public string HandHeldId { get; set; }

        public DateTime Timestamp { get; set; }

        public TammMobilePlatform? Platform { get; set; }

        public string ApplicationVersion { get; set; }

        public HandHeldInfoV1 HandHeldInfo { get; set; }

        public TammMobileLogKind LogKind { get; set; }

        public TammMobileActivityKind ActivityKind { get; set; }

        public TammMobileLogResult Result { get; set; }

        public string OperatorDescription { get; set; }

        public DeviceSecurityKeysWfmSearchInfoV1 WfmSearchInfo { get; set; }

        public TammMobileDeviceSecurityKeysLogRawDataV1(DeviceSecurityKeysWfmSearchInfoV1 searchInfo)
        {
            WfmSearchInfo = searchInfo;

            if (searchInfo != null)
            {
                DeviceId = searchInfo.Request?.DeviceId;
                HandHeldId = searchInfo.Request?.HandHeldId;
                Platform = searchInfo.Request?.Platform;
                ApplicationVersion = searchInfo.Request?.ApplicationVersion;
                HandHeldInfo = searchInfo.Request?.HandHeldInfo;
            }

            Result = searchInfo?.HesOutcome?.Result ?? false ? TammMobileLogResult.Success : TammMobileLogResult.Error;

            LogKind = TammMobileLogKind.DeviceSecurityKeys;
            ActivityKind = TammMobileActivityKind.DeviceSecurityKeysDownload;
            Timestamp = DateTime.Now;
        }
    }
}
