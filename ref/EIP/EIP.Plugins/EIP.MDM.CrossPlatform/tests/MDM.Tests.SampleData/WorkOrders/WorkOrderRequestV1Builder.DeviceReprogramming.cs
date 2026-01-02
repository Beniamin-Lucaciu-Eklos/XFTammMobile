using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WorkOrderRequestV1Builder
    {
        public WorkOrderRequestV1Builder DeviceReprogrammingWithTariffReprogrammingCommandForSecondGenerationDeviceOfElectricService(string tariffCode = null, List<DayTariffConfigurationV1> tariffConfigurations = null)
        {
            var content = new TariffReprogrammingElectricCommandContentV1()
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
                PrimaryElementRatioTransformer = 125,
                SecondaryElementRatioTransformer = 5,
                BillingStartDate = DateTime.Now,
                BillingPeriodicity = 1,
                DeviceDisplayCode = "DCODE",
                DeviceDisplayCustomerCode = "CCODE",
                DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization,
                DeviceDisplayLanguage = MdmDeviceLanguage.it_IT,
                DeviceDisplaySupplyContractStartDate = DateTime.Now,
                DeviceDisplayTraderDescription = "TRADER",
                DeviceDisplayTraderPhoneNumber = "333333333",
                DeviceDisplayCustomMessages = (new string[] { "MESS1", "MESS2", "MESS3", "MESS4", "MESS5" }).ToList(),
                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                PegiCode = "012",
                SupplyStartDate = DateTime.Today.AddDays(1),
                SupplyEndDate = DateTime.Today.AddDays(10),
                Tsen = 255,
                CurrentBidirectionalSupply = false,
                CurrentSupplyStatus = MdmSupplyStatus.Activated,
                LoadProfileSamplingFrequency = 30,
                MaximumProducedPower = 5000,
                ReadingDay = 31,
                ReadingMonth = 1,
                ReadingRecurrence = 1,
                TariffCode = tariffCode.IfNullOrEmpty(() => "TARIFFC"),
                SupplyStatus = MdmSupplyStatus.Activated,
                ReductionFactor = 100,
                TariffConfigurations = tariffConfigurations != null ? tariffConfigurations : SampleStorage.Dto.BuildSampleTariffConfigurations(),
            };

            var commands = new List<CommandContentV1>();
            commands.Add(new CommandContentV1() { Code = MdmCommandCode.TariffReprogramming, Raw = content.SerializeAsJson(DtoSettings.Json) });

            WorkOrderDeviceReprogrammingElectricContentV1 requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
            {
                Commands = commands
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = requestContent.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.DeviceReprogramming;

            return this;
        }

        public WorkOrderRequestV1Builder DeviceReprogrammingWithDeviceReprogrammingCommandForSecondGenerationDeviceOfElectricService(bool bidirectionalSupply = false, bool currentBidirectionalSupply = false, string tariffCode = null, List<DayTariffConfigurationV1> tariffConfigurations = null, bool availablePowerChanged = false, bool engagedPowerChanged = false, bool deviceSizeClassChanged = false, bool supplyPointRoleChanged = false, string executionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice)
        {
            var content = new DeviceReprogrammingElectricCommandContentV1()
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
                PrimaryElementRatioTransformer = 125,
                SecondaryElementRatioTransformer = 5,
                BillingStartDate = DateTime.Now,
                BillingPeriodicity = 1,
                DeviceDisplayCode = "DCODE",
                DeviceDisplayCustomerCode = "CCODE",
                DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization,
                DeviceDisplayLanguage = MdmDeviceLanguage.it_IT,
                DeviceDisplaySupplyContractStartDate = DateTime.Now,
                DeviceDisplayTraderDescription = "TRADER",
                DeviceDisplayTraderPhoneNumber = "333333333",
                DeviceDisplayCustomMessages = (new string[] { "MESS1", "MESS2", "MESS3", "MESS4", "MESS5" }).ToList(),
                ExecutionStrategyCode = executionStrategyCode,
                PegiCode = "012",
                SupplyStartDate = DateTime.Today.AddDays(1),
                SupplyEndDate = DateTime.Today.AddDays(10),
                Tsen = 255,
                CurrentBidirectionalSupply = currentBidirectionalSupply,
                CurrentSupplyStatus = MdmSupplyStatus.Activated,
                LoadProfileSamplingFrequency = 30,
                MaximumProducedPower = 5000,
                ReadingDay = 31,
                ReadingMonth = 1,
                ReadingRecurrence = 1,
                TariffCode = tariffCode.IfNullOrEmpty(() => "TARIFFC"),
                SupplyStatus = MdmSupplyStatus.Activated,
                ReductionFactor = 100,
                TariffConfigurations = tariffConfigurations != null ? tariffConfigurations : SampleStorage.Dto.BuildSampleTariffConfigurations(),
                CalendarCode = "cal",
            };

            var commands = new List<CommandContentV1>();
            commands.Add(new CommandContentV1() { Code = MdmCommandCode.DeviceReprogramming, Raw = content.SerializeAsJson(DtoSettings.Json) });

            WorkOrderDeviceReprogrammingElectricContentV1 requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
            {
                Commands = commands
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = requestContent.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.DeviceReprogramming;

            return this;
        }

        public WorkOrderRequestV1Builder DeviceReprogrammingWithDeviceDisplayReprogrammingCommandForSecondGenerationDeviceOfElectricService(bool bidirectionalSupply = false, bool currentBidirectionalSupply = false, string tariffCode = null, List<DayTariffConfigurationV1> tariffConfigurations = null, List<string> customMessages = null, string jsonRawContent = null)
        {
            if (customMessages == null)
                customMessages = (new string[] { "MESS1", "MESS2", "MESS3", "MESS4", "MESS5" }).ToList();

            if (jsonRawContent == null)
            {
                var content = new DeviceDisplayReprogrammingElectricCommandContentV1()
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
                    BidirectionalSupply = bidirectionalSupply,
                    DisconnectableSupply = true,
                    PrimaryElementRatioTransformer = 125,
                    SecondaryElementRatioTransformer = 5,
                    BillingStartDate = DateTime.Now,
                    BillingPeriodicity = 1,
                    DeviceDisplayCode = "DCODE",
                    DeviceDisplayCustomerCode = "CCODE",
                    DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization,
                    DeviceDisplayLanguage = MdmDeviceLanguage.it_IT,
                    DeviceDisplaySupplyContractStartDate = DateTime.Now,
                    DeviceDisplayTraderDescription = "TRADER",
                    DeviceDisplayTraderPhoneNumber = "333333333",
                    DeviceDisplayCustomMessages = customMessages,
                    ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    PegiCode = "012",
                    SupplyStartDate = DateTime.Today.AddDays(1),
                    SupplyEndDate = DateTime.Today.AddDays(10),
                    Tsen = 255,
                    CurrentBidirectionalSupply = currentBidirectionalSupply,
                    CurrentSupplyStatus = MdmSupplyStatus.Activated,
                    LoadProfileSamplingFrequency = 30,
                    MaximumProducedPower = 5000,
                    ReadingDay = 31,
                    ReadingMonth = 1,
                    ReadingRecurrence = 1,
                    TariffCode = tariffCode.IfNullOrEmpty(() => "TARIFFC"),
                    SupplyStatus = MdmSupplyStatus.Activated,
                    ReductionFactor = 100,
                    TariffConfigurations = tariffConfigurations != null ? tariffConfigurations : SampleStorage.Dto.BuildSampleTariffConfigurations(),
                    CalendarCode = "cal",
                };

                jsonRawContent = content.SerializeAsJson(DtoSettings.Json);
            }

            var commands = new List<CommandContentV1>();
            commands.Add(new CommandContentV1() { Code = MdmCommandCode.DeviceDisplayReprogramming, Raw = jsonRawContent });

            WorkOrderDeviceReprogrammingElectricContentV1 requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
            {
                Commands = commands
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = requestContent.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.DeviceReprogramming;

            return this;
        }

        public WorkOrderRequestV1Builder DeviceReprogrammingWithDeviceDisplayLanguageReprogrammingCommandForSecondGenerationDeviceOfElectricService(bool bidirectionalSupply = false, bool currentBidirectionalSupply = false, string tariffCode = null, List<DayTariffConfigurationV1> tariffConfigurations = null)
        {
            var content = new DeviceDisplayLanguageReprogrammingElectricCommandContentV1()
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
                BidirectionalSupply = bidirectionalSupply,
                DisconnectableSupply = true,
                PrimaryElementRatioTransformer = 125,
                SecondaryElementRatioTransformer = 5,
                BillingStartDate = DateTime.Now,
                BillingPeriodicity = 1,
                DeviceDisplayCode = "DCODE",
                DeviceDisplayCustomerCode = "CCODE",
                DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization,
                DeviceDisplayLanguage = MdmDeviceLanguage.it_IT,
                DeviceDisplaySupplyContractStartDate = DateTime.Now,
                DeviceDisplayTraderDescription = "TRADER",
                DeviceDisplayTraderPhoneNumber = "333333333",
                DeviceDisplayCustomMessages = (new string[] { "MESS1", "MESS2", "MESS3", "MESS4", "MESS5" }).ToList(),
                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                PegiCode = "012",
                SupplyStartDate = DateTime.Today.AddDays(1),
                SupplyEndDate = DateTime.Today.AddDays(10),
                Tsen = 255,
                CurrentBidirectionalSupply = currentBidirectionalSupply,
                CurrentSupplyStatus = MdmSupplyStatus.Activated,
                LoadProfileSamplingFrequency = 30,
                MaximumProducedPower = 5000,
                ReadingDay = 31,
                ReadingMonth = 1,
                ReadingRecurrence = 1,
                TariffCode = tariffCode.IfNullOrEmpty(() => "TARIFFC"),
                SupplyStatus = MdmSupplyStatus.Activated,
                ReductionFactor = 100,
                TariffConfigurations = tariffConfigurations != null ? tariffConfigurations : SampleStorage.Dto.BuildSampleTariffConfigurations(),
                CalendarCode = "cal",                
            };

            var commands = new List<CommandContentV1>();
            commands.Add(new CommandContentV1() { Code = MdmCommandCode.DeviceDisplayLanguageReprogramming, Raw = content.SerializeAsJson(DtoSettings.Json) });

            WorkOrderDeviceReprogrammingElectricContentV1 requestContent = new WorkOrderDeviceReprogrammingElectricContentV1
            {
                Commands = commands
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = requestContent.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.DeviceReprogramming;

            return this;
        }
    }
}