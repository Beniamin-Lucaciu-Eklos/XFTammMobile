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
    public partial class WorkOrderRequestV1Builder
    {
        public WorkOrderRequestV1Builder SupplyActivationForSecondGenerationDeviceOfElectricService(bool bidirectionalSupply = false, bool currentBidirectionalSupply = false, string tariffCode = null, List<DayTariffConfigurationV1> tariffConfigurations = null, bool availablePowerChanged = false, bool engagedPowerChanged = false, bool deviceSizeClassChanged = false, bool supplyPointRoleChanged = false)
        {
            var content = new WorkOrderSupplyActivationElectricContentV1()
            {
                AvailablePowerT1 = 3300 + (availablePowerChanged ? 100u : 0u),
                AvailablePowerT2 = 3300 + (availablePowerChanged ? 100u : 0u),
                AvailablePowerT3 = 3300 + (availablePowerChanged ? 100u : 0u),
                AvailablePowerT4 = 3300 + (availablePowerChanged ? 100u : 0u),
                AvailablePowerT5 = 3300 + (availablePowerChanged ? 100u : 0u),
                AvailablePowerT6 = 3300 + (availablePowerChanged ? 100u : 0u),
                CurrentAvailablePowerT1 = 3300,
                CurrentAvailablePowerT2 = 3300,
                CurrentAvailablePowerT3 = 3300,
                CurrentAvailablePowerT4 = 3300,
                CurrentAvailablePowerT5 = 3300,
                CurrentAvailablePowerT6 = 3300,
                EngagedPowerT1 = 3000 + (engagedPowerChanged ? 100u : 0u),
                EngagedPowerT2 = 3000 + (engagedPowerChanged ? 100u : 0u),
                EngagedPowerT3 = 3000 + (engagedPowerChanged ? 100u : 0u),
                EngagedPowerT4 = 3000 + (engagedPowerChanged ? 100u : 0u),
                EngagedPowerT5 = 3000 + (engagedPowerChanged ? 100u : 0u),
                EngagedPowerT6 = 3000 + (engagedPowerChanged ? 100u : 0u),
                CurrentEngagedPowerT1 = 3000,
                CurrentEngagedPowerT2 = 3000,
                CurrentEngagedPowerT3 = 3000,
                CurrentEngagedPowerT4 = 3000,
                CurrentEngagedPowerT5 = 3000,
                CurrentEngagedPowerT6 = 3000,
                DeviceSizeClass = deviceSizeClassChanged ? MdmExternalSizeClassKind.ThreePhase : MdmExternalSizeClassKind.SinglePhase,
                CurrentDeviceSizeClass = MdmExternalSizeClassKind.SinglePhase,
                SupplyPointRole = supplyPointRoleChanged ? MdmPhysicalDeliveryPointsCategory.ElectricExchange : MdmPhysicalDeliveryPointsCategory.ElectricOutput,
                CurrentSupplyPointRole = MdmPhysicalDeliveryPointsCategory.ElectricOutput,
                BidirectionalSupply = bidirectionalSupply,
                DisconnectableSupply = true,
                NumberOfTokenValidityDays = 17,
                PrimaryElementRatioTransformer = 125,
                SecondaryElementRatioTransformer = 5,
                BillingStartDate = DateTime.Now,
                BillingPeriodicity = 1,
                DeviceDisplayCode = "DCODE",
                DeviceDisplayTraderDescription = "Alperia",
                DeviceDisplayLanguage = MdmDeviceLanguage.it_IT,
                DeviceDisplayCustomMessages = (new string[] { "MESS1", }).ToList(),
                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                PegiCode = "012",
                SupplyStartDate = new DateTime(2020, 6, 1),
                SupplyEndDate = new DateTime(2021, 1, 1),
                Tsen = 1,
                CurrentBidirectionalSupply = currentBidirectionalSupply,
                CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                MaximumProducedPower = 3300,
                TariffConfigurations = tariffConfigurations != null ? tariffConfigurations : SampleStorage.Dto.BuildSampleTariffConfigurations(),
                TariffCode = tariffCode.IfNullOrEmpty(() => "TARIFFC"),
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.SupplyActivation;

            return this;
        }

        public WorkOrderRequestV1Builder SupplyActivationForFirstGenerationDeviceOfElectricService()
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