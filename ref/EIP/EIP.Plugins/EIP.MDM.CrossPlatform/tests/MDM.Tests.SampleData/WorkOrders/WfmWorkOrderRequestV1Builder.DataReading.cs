using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WfmWorkOrderRequestV1Builder
    {
        public WfmWorkOrderRequestV1Builder DataReadingLastBillingPeriodElectricService()
        {
            var content = new WorkOrderDataReadingElectricContentV1()
            {
                Criteria = MdmDataReadingFilterMode.Billing,
                BillingPeriod = MdmDataReadingBillingPeriod.Last,
                Code = MdmDataReadingCode.Totalizers,
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.DataReading;

            return this;
        }

        public WfmWorkOrderRequestV1Builder DataReadingPreviousBillingPeriodElectricService()
        {
            var content = new WorkOrderDataReadingElectricContentV1()
            {
                Criteria = MdmDataReadingFilterMode.Billing,
                BillingPeriod = MdmDataReadingBillingPeriod.Previous,
                Code = MdmDataReadingCode.Totalizers,
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.DataReading;

            return this;
        }
    }
}