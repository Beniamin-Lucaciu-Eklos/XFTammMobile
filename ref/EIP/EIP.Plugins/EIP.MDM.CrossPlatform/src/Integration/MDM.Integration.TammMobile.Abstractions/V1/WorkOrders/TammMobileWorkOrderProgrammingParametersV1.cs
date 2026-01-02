using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class TammMobileWorkOrderProgrammingParametersV1 : IWeekTariffConfigurationV1
    {
        public string SupplyPointCode { get; set; }

        public uint? PrimaryElementRatioTransformer { get; set; }

        public uint? SecondaryElementRatioTransformer { get; set; }

        public uint? EngagedPowerT1 { get; set; }

        public uint? EngagedPowerT2 { get; set; }

        public uint? EngagedPowerT3 { get; set; }

        public uint? EngagedPowerT4 { get; set; }

        public uint? EngagedPowerT5 { get; set; }

        public uint? EngagedPowerT6 { get; set; }

        public uint? AvailablePowerT1 { get; set; }

        public uint? AvailablePowerT2 { get; set; }

        public uint? AvailablePowerT3 { get; set; }

        public uint? AvailablePowerT4 { get; set; }

        public uint? AvailablePowerT5 { get; set; }

        public uint? AvailablePowerT6 { get; set; }

        public uint? AllowancePower { get; set; }

        public bool? DisconnectableSupply { get; set; }

        public bool? BidirectionalSupply { get; set; }

        public uint? ReductionFactor { get; set; }

        public MdmSupplyStatus? SupplyStatus { get; set; }

        public string TariffCode { get; set; }

        public uint? MaximumProducedPower { get; set; }

        public DateTime? SupplyStartDate { get; set; }

        public DateTime? SupplyEndDate { get; set; }

        public DateTime? BillingStartDate { get; set; }

        public uint? BillingPeriodicity { get; set; }

        public string PegiCode { get; set; }

        public string DeviceDisplayCode { get; set; }

        public List<string> DeviceDisplayCustomMessages { get; set; }

        public string DeviceDisplayTraderDescription { get; set; }

        public string DeviceDisplayTraderPhoneNumber { get; set; }

        public string DeviceDisplayCustomerCode { get; set; }

        public DateTime? DeviceDisplaySupplyContractStartDate { get; set; }

        public uint? LoadProfileSamplingFrequency { get; set; }

        public string CalendarCode { get; set; }

        public uint? Tsen { get; set; }

        public MdmDeviceLanguage? DeviceDisplayLanguage { get; set; }

        public List<DayTariffConfigurationV1> TariffConfigurations { get; set; }

        public MdmNetworkConnectionKind? NetworkConnectionKind { get; set; }

        public string AlternativeSupplyPointCode { get; set; }
    }
}
