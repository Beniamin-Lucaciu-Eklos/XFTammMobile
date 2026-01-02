using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security
{
    [ExcludeFromCodeCoverage]
    public class DeviceSecurityKeysSearchOutcomeV1
    {
        public bool Result { get; set; }

        public DeviceSecurityKeysV1 DeviceSecurityKeys { get; set; }

        public FailureInfoV1 FailureInfo { get; set; }

        public DeviceSecurityKeysSearchOutcomeV1()
        {
            DeviceSecurityKeys = new DeviceSecurityKeysV1();
        }

        public static DeviceSecurityKeysSearchOutcomeV1 BuildFromSearchOnHesOutcome(DeviceSecurityKeysSearchOnHesOutcomeV1 searchOnHesOutcome)
        {
            return new DeviceSecurityKeysSearchOutcomeV1()
            {
                Result = searchOnHesOutcome?.Result ?? false,
                FailureInfo = searchOnHesOutcome?.FailureInfo,
                DeviceSecurityKeys = new DeviceSecurityKeysV1()
                {
                    SecurityKeys = searchOnHesOutcome?.Keys
                }
            };
        }
    }
}