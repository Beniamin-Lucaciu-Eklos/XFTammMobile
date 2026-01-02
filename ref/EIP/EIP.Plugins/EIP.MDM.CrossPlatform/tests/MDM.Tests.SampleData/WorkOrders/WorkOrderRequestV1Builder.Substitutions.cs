using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WorkOrderRequestV1Builder
    {
        private IWorkOrderSubstitutionElectricContentV1 BuildSampleWorkOrderSubstitutionElectricContentV1()
        {
            var content = new WorkOrderSubstitutionElectricContentV1()
            {
                AvailablePowerT1 = 3300,
                AvailablePowerT2 = 3300,
                AvailablePowerT3 = 3300,
                AvailablePowerT4 = 3300,
                AvailablePowerT5 = 3300,
                AvailablePowerT6 = 3300,
                EngagedPowerT1 = 3000,
                EngagedPowerT2 = 3000,
                EngagedPowerT3 = 3000,
                EngagedPowerT4 = 3000,
                EngagedPowerT5 = 3000,
                EngagedPowerT6 = 3000,
                BidirectionalSupply = false,
                DisconnectableSupply = true,
                NumberOfTokenValidityDays = 17,
                PrimaryElementRatioTransformer = 125,
                SecondaryElementRatioTransformer = 5,
                BillingStartDate = DateTime.Now,
                BillingPeriodicity = 1,
                DeviceDisplayCode = "DCODE",
                DeviceDisplayCustomerCode = "CCODE",
                DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization,
                DeviceDisplaySupplyContractStartDate = DateTime.Now,
                DeviceDisplayTraderDescription = "TRADER",
                DeviceDisplayTraderPhoneNumber = "333333333",
                DeviceDisplayCustomMessages = (new string[] { "MESS1", "MESS2", "MESS3", "MESS4", "MESS5" }).ToList(),
                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                PegiCode = "012",
                SupplyStartDate = new DateTime(2020, 6, 1),
                SupplyEndDate = new DateTime(2021, 1, 1),
                Tsen = 1,
                CalendarCode = "cal",
                LoadProfileSamplingFrequency = 15,
                ReductionFactor = 100,
                TariffCode = "tar",
                GeographicalAreaCode = "geocodereq",
            };

            return content;
        }

        public WorkOrderRequestV1Builder SubstitutionForSecondGenerationDeviceOfElectricService(string expectedMeterCode = null, string tariffCode = "tar")
        {
            var content = BuildSampleWorkOrderSubstitutionElectricContentV1();
            content.ExpectedMeterCode = expectedMeterCode;
            content.TariffCode = tariffCode;

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.Substitution;

            return this;
        }

        public WorkOrderRequestV1Builder SubstitutionWithoutReprogrammingForSecondGenerationDeviceOfElectricService(string expectedMeterCode = null, string tariffCode = "tar")
        {
            var content = BuildSampleWorkOrderSubstitutionElectricContentV1();
            content.ExpectedMeterCode = expectedMeterCode;
            content.TariffCode = tariffCode;

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.SubstitutionWithoutReprogramming;

            return this;
        }

        public WorkOrderRequestV1Builder UnplannedSubstitutionForSecondGenerationDeviceOfElectricService(string expectedMeterCode = null)
        {
            var content = BuildSampleWorkOrderSubstitutionElectricContentV1();
            content.ExpectedMeterCode = expectedMeterCode;

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.UnplannedSubstitution;

            return this;
        }
    }
}