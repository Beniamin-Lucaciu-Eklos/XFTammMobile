using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WfmWorkOrderRequestV1Builder
    {
        public WfmWorkOrderRequestV1Builder DeviceReprogrammingForSecondGenerationDeviceOfElectricService()
        {
            var commandContent = new DeviceReprogrammingElectricCommandContentV1()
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
                ReductionFactor = 100,
                SupplyStatus = MdmSupplyStatus.Activated,
                CurrentBidirectionalSupply = false,
                CurrentSupplyStatus = MdmSupplyStatus.Activated

            }.SerializeAsJson(DtoSettings.Json);

            List<CommandContentV1> commands = new List<CommandContentV1>();
            commands.Add(new CommandContentV1() { Code = MdmCommandCode.DeviceReprogramming, Raw = commandContent });

            var content = new WorkOrderDeviceReprogrammingElectricContentV1()
            {
                NumberOfTokenValidityDays = 17,
                Commands = commands,
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.DeviceReprogramming;

            return this;
        }

        public WfmWorkOrderRequestV1Builder DeviceReprogrammingForFirstGenerationDeviceOfElectricService()
        {
            var commandContent = new DeviceReprogrammingElectricCommandContentV1()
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
                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice,
                ReductionFactor = 100,
                SupplyStatus = MdmSupplyStatus.Activated,


            }.SerializeAsJson(DtoSettings.Json);

            List<CommandContentV1> commands = new List<CommandContentV1>();
            commands.Add(new CommandContentV1() { Code = MdmCommandCode.DeviceReprogramming, Raw = commandContent });

            var content = new WorkOrderDeviceReprogrammingElectricContentV1()
            {
                NumberOfTokenValidityDays = 17,
                Commands = commands,
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.DeviceReprogramming;

            return this;
        }

        public WfmWorkOrderRequestV1Builder DiagnosticsResetForElectricService()
        {
            var commandContent = new DiagnosticsResetElectricCommandContentV1()
            {
                PrimaryElementRatioTransformer = 125,
                SecondaryElementRatioTransformer = 5,


            }.SerializeAsJson(DtoSettings.Json);

            List<CommandContentV1> commands = new List<CommandContentV1>();
            commands.Add(new CommandContentV1() { Code = MdmCommandCode.DiagnosticsReset, Raw = commandContent });

            var content = new WorkOrderDeviceReprogrammingElectricContentV1()
            {
                NumberOfTokenValidityDays = 17,
                Commands = commands,
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.DeviceReprogramming;

            return this;
        }
    }
}