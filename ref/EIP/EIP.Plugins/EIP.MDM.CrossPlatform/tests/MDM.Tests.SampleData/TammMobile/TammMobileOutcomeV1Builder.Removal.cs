using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.TammMobile
{
    public partial class TammMobileOutcomeV1Builder
    {
        public TammMobileOutcomeV1Builder RemovalForEnelSecondGenerationDevice(
            string deviceSerialNumber,
            string supplyPointCode = SampleStorage.TammMobileOutcome.SampleSupplyPointCode,
            string deviceId = SampleStorage.TammMobileOutcome.SampleEnelDeviceId,
            string swVersion = SampleStorage.TammMobileOutcome.SampleEnelSwVersion,
            string hwVersion = SampleStorage.TammMobileOutcome.SampleEnelHwVersion,
            string swFixedVersion = SampleStorage.TammMobileOutcome.SampleEnelSwFixedVersion)
        {
            DateTime currentReading = DateTime.Now;
            DateTime lastBillingReading = new DateTime(currentReading.Year, currentReading.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
            var outcome = BuildOutcomeForEnelSecondGenerationDevice(MdmWorkOrderCode.Removal, TammMobileActivityResult.Success, currentReading, lastBillingReading, deviceSerialNumber, supplyPointCode, deviceId, swVersion, hwVersion, swFixedVersion);
            return outcome;
        }
    }
}