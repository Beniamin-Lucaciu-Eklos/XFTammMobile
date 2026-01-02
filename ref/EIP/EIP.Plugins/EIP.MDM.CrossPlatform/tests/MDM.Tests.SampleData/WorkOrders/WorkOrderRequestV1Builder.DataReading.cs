using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WorkOrderRequestV1Builder
    {
        public WorkOrderRequestV1Builder DataReadingLastBillingPeriodElectricService()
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

        public WorkOrderRequestV1Builder DataReadingCompleteMeasuresWithLastBillingPeriodElectricService()
        {
            var content = new WorkOrderDataReadingElectricContentV1()
            {
                Criteria = MdmDataReadingFilterMode.Billing,
                BillingPeriod = MdmDataReadingBillingPeriod.Last,
                Code = MdmDataReadingCode.CompleteMeasures,
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.DataReading;

            return this;
        }

        public WorkOrderRequestV1Builder DataReadingCompleteMeasuresElectricService(MdmDataReadingFilterMode? criteria = null, MdmDataReadingBillingPeriod? billingPeriod = null, DateTime? day = null, DateTime? from = null, DateTime? to = null)
        {
            var content = new WorkOrderDataReadingElectricContentV1()
            {
                Code = MdmDataReadingCode.CompleteMeasures,
                Criteria = criteria,
                BillingPeriod = billingPeriod,
                Day = day,
                FromPeriod = from,
                ToPeriod = to,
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