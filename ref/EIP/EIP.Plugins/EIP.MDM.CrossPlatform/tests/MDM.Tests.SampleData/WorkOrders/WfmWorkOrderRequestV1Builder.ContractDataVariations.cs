using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WfmWorkOrderRequestV1Builder
    {
        public WfmWorkOrderRequestV1Builder ContractDataVariationsForSecondGenerationDeviceOfElectricService(bool bidirectionalSupply = false, bool currentBidirectionalSupply = false, bool availablePowerChanged = false, bool engagedPowerChanged = false, bool deviceSizeClassChanged = false, bool supplyPointRoleChanged = false)
        {
            var content = new WorkOrderContractDataVariationsElectricContentV1()
            {
                CurrentAvailablePowerT1 = 3300,
                CurrentAvailablePowerT2 = 3300,
                CurrentAvailablePowerT3 = 3300,
                CurrentAvailablePowerT4 = 3300,
                CurrentAvailablePowerT5 = 3300,
                CurrentAvailablePowerT6 = 3300,
                AvailablePowerT1 = 3300 + (availablePowerChanged ? 100u : 0u),
                AvailablePowerT2 = 3300 + (availablePowerChanged ? 100u : 0u),
                AvailablePowerT3 = 3300 + (availablePowerChanged ? 100u : 0u),
                AvailablePowerT4 = 3300 + (availablePowerChanged ? 100u : 0u),
                AvailablePowerT5 = 3300 + (availablePowerChanged ? 100u : 0u),
                AvailablePowerT6 = 3300 + (availablePowerChanged ? 100u : 0u),
                CurrentEngagedPowerT1 = 3000,
                CurrentEngagedPowerT2 = 3000,
                CurrentEngagedPowerT3 = 3000,
                CurrentEngagedPowerT4 = 3000,
                CurrentEngagedPowerT5 = 3000,
                CurrentEngagedPowerT6 = 3000,
                EngagedPowerT1 = 3000 + (engagedPowerChanged ? 100u : 0u),
                EngagedPowerT2 = 3000 + (engagedPowerChanged ? 100u : 0u),
                EngagedPowerT3 = 3000 + (engagedPowerChanged ? 100u : 0u),
                EngagedPowerT4 = 3000 + (engagedPowerChanged ? 100u : 0u),
                EngagedPowerT5 = 3000 + (engagedPowerChanged ? 100u : 0u),
                EngagedPowerT6 = 3000 + (engagedPowerChanged ? 100u : 0u),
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
                SupplyStartDate = new DateTime(2020, 6, 1),
                SupplyEndDate = new DateTime(2021, 1, 1),
                Tsen = 1,
                CurrentSupplyStatus = MdmSupplyStatus.Activated,
                DeviceSizeClass = deviceSizeClassChanged ? MdmExternalSizeClassKind.ThreePhase : MdmExternalSizeClassKind.SinglePhase,
                CurrentDeviceSizeClass = MdmExternalSizeClassKind.SinglePhase,
                SupplyPointRole = supplyPointRoleChanged ? MdmPhysicalDeliveryPointsCategory.ElectricExchange : MdmPhysicalDeliveryPointsCategory.ElectricOutput,
                CurrentSupplyPointRole = MdmPhysicalDeliveryPointsCategory.ElectricOutput,
                BidirectionalSupply = bidirectionalSupply,
                CurrentBidirectionalSupply = currentBidirectionalSupply,
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.ContractDataVariations;

            return this;
        }

        public WfmWorkOrderRequestV1Builder ContractDataVariationsForFirstGenerationDeviceOfElectricService()
        {
            var content = new WorkOrderContractDataVariationsElectricContentV1()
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

            Value.Code = MdmWorkOrderCode.ContractDataVariations;

            return this;
        }
    }
}