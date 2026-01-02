using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.ElectricContents;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WorkOrderRequestV1Builder
    {
        public WorkOrderRequestV1Builder DeviceDataReadingTotalizersElectricService(MdmDeviceDataReadingTotalizersKind kind, List<MdmReadingMeasureType> types = null, string tariffCode = null, List<DayTariffConfigurationV1> tariffConf = null)
        {
            var content = new WorkOrderDeviceDataReadingElectricContentV1()
            {
                Code = MdmDataReadingCode.Totalizers,
                TotalizersKind = kind,
                TotalizerPhysicalQuantities = types,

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
                CurrentSupplyStatus = MdmSupplyStatus.Activated,
                TariffConfigurations = tariffConf,
                TariffCode = tariffCode,
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.DeviceDataReading;

            return this;
        }

        public WorkOrderRequestV1Builder DeviceDataReadingLoadProfilesElectricService(List<MdmQuarterHourLoadProfileMeasureType> types, DateTime? from, DateTime? to, uint? depth)
        {
            var content = new WorkOrderDeviceDataReadingElectricContentV1()
            {
                Code = MdmDataReadingCode.LoadProfiles,
                LoadProfilePhysicalQuantities = types,
                FromPeriod = from,
                ToPeriod = to,
                DepthDays = depth,
            };

            Value.Content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(DtoSettings.Json),
            };

            Value.Code = MdmWorkOrderCode.DeviceDataReading;

            return this;
        }
    }
}