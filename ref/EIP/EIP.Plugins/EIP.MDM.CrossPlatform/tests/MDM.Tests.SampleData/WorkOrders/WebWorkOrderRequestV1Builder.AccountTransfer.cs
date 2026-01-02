using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WebWorkOrderRequestV1Builder
    {
        public WebWorkOrderRequestV1Builder AccountTransferForSecondGenerationDeviceOfElectricService()
        {
            var content = new WorkOrderAccountTransferElectricContentV1()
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
                DeviceDisplayLanguage = MdmDeviceLanguage.it_IT,
                DeviceDisplaySupplyContractStartDate = DateTime.Now,
                DeviceDisplayTraderDescription = "TRADER",
                DeviceDisplayTraderPhoneNumber = "333333333",
                DeviceDisplayCustomMessages = (new string[] { "MESS1", "MESS2", "MESS3", "MESS4", "MESS5" }).ToList(),
                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                PegiCode = "012",
                CalendarCode = "it_cal",
                ReductionFactor = 100,
                CurrentBidirectionalSupply = false,
                CurrentSupplyStatus = MdmSupplyStatus.Activated,
                DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization,
                LoadProfileSamplingFrequency = 15,
                MaximumProducedPower = 100,
                ReadingDay = 31,
                ReadingMonth = 1,
                ReadingRecurrence = 1,
                SupplyStartDate = DateTime.Now,
                SupplyEndDate = DateTime.Now,
                TariffCode = "TCODE",
                Tsen = 1,
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.AccountTransfer;

            return this;
        }

        public WebWorkOrderRequestV1Builder AccountTransferForFirstGenerationDeviceOfElectricService()
        {
            var content = new WorkOrderAccountTransferElectricContentV1()
            {
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.AccountTransfer;

            return this;
        }
    }
}