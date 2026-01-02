using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WfmWorkOrderRequestV1Builder
    {
        public WfmWorkOrderRequestV1Builder SupplyActivationForSecondGenerationDeviceOfElectricService()
        {
            var content = new WorkOrderSupplyActivationElectricContentV1()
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
                DeviceDisplayLanguage = MdmDeviceLanguage.it_IT,
                DeviceDisplayCustomMessages = (new string[] { "MESS1", }).ToList(),
                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                PegiCode = "012",
                SupplyStartDate = new DateTime(2020, 6, 1),
                SupplyEndDate = new DateTime(2021, 1, 1),
                Tsen = 1,
                CurrentBidirectionalSupply = false,
                CurrentSupplyStatus = MdmSupplyStatus.Disconnected
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.SupplyActivation;

            return this;
        }

        public WfmWorkOrderRequestV1Builder SupplyActivationForFirstGenerationDeviceOfElectricService()
        {
            var content = new WorkOrderSupplyActivationElectricContentV1()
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
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.SupplyActivation;

            return this;
        }
    }
}