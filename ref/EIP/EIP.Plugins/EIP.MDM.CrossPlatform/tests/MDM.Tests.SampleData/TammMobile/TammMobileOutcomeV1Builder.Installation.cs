using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.TammMobile
{
    public partial class TammMobileOutcomeV1Builder
    {
        public TammMobileOutcomeV1Builder InstallationForEnelSecondGenerationDevice(
            string installedSerialNumber,
            string deviceId = SampleStorage.TammMobileOutcome.SampleEnelDeviceId,
            string swVersion = SampleStorage.TammMobileOutcome.SampleEnelSwVersion,
            string hwVersion = SampleStorage.TammMobileOutcome.SampleEnelHwVersion,
            string swFixedVersion = SampleStorage.TammMobileOutcome.SampleEnelSwFixedVersion)
        {
            DateTime currentReadingTimestamp = DateTime.Now;
            DateTime lastBillingReadingTimestamp = new DateTime(currentReadingTimestamp.Year, currentReadingTimestamp.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
            var outcome = BuildOutcomeForEnelSecondGenerationDevice(MdmWorkOrderCode.Installation, TammMobileActivityResult.Success, currentReadingTimestamp, lastBillingReadingTimestamp, installedSerialNumber);
            return outcome;
        }
    }
}