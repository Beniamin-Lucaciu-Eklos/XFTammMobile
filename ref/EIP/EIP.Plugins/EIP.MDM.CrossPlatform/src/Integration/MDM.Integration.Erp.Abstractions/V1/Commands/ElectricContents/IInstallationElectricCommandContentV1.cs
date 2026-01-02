using System;
using System.Collections.Generic;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IInstallationElectricCommandContentV1 : IWeekTariffConfigurationV1, IInstallationExpectedInfoElectricCommandContentV1
    {
        uint? PrimaryElementRatioTransformer { get; set; }

        uint? SecondaryElementRatioTransformer { get; set; }

        uint? EngagedPowerT1 { get; set; }

        uint? EngagedPowerT2 { get; set; }

        uint? EngagedPowerT3 { get; set; }

        uint? EngagedPowerT4 { get; set; }

        uint? EngagedPowerT5 { get; set; }

        uint? EngagedPowerT6 { get; set; }

        uint? AvailablePowerT1 { get; set; }

        uint? AvailablePowerT2 { get; set; }

        uint? AvailablePowerT3 { get; set; }

        uint? AvailablePowerT4 { get; set; }

        uint? AvailablePowerT5 { get; set; }

        uint? AvailablePowerT6 { get; set; }

        uint? MaximumProducedPower { get; set; }

        bool? DisconnectableSupply { get; set; }

        uint? LoadProfileSamplingFrequency { get; set; }

        string CalendarCode { get; set; }

        uint? ReadingDay { get; set; }

        uint? ReadingMonth { get; set; }

        uint? ReadingRecurrence { get; set; }

        bool? BidirectionalSupply { get; set; }

        uint? ReductionFactor { get; set; }

        DateTime? SupplyStartDate { get; set; }

        DateTime? SupplyEndDate { get; set; }

        DateTime? BillingStartDate { get; set; }

        uint? BillingPeriodicity { get; set; }

        string PegiCode { get; set; }

        string DeviceDisplayCode { get; set; }

        List<string> DeviceDisplayCustomMessages { get; set; }

        string DeviceDisplayTraderDescription { get; set; }

        string DeviceDisplayTraderPhoneNumber { get; set; }

        string DeviceDisplayCustomerCode { get; set; }

        DateTime? DeviceDisplaySupplyContractStartDate { get; set; }

        MdmDeviceDisplayMessageMode? DeviceDisplayMessageMode { get; set; }

        uint? Tsen { get; set; }

        string ExecutionStrategyCode { get; set; }

        string AlternativeSupplyPointCode { get; set; }

        MdmNetworkConnectionKind? NetworkConnectionKind { get; set; }

        string GeographicalAreaCode { get; set; }
    }
}
