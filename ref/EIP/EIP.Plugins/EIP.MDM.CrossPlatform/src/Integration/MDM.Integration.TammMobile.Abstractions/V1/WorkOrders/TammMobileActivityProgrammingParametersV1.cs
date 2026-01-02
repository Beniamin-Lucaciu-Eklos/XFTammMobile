using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class TammMobileActivityProgrammingParametersV1
    {
        public string SupplyPointCode { get; set; }
        public uint? PrimaryElementRatioTransformer { get; set; }
        public uint? SecondaryElementRatioTransformer { get; set; }
        public uint? AvailablePowerT1 { get; set; }
        public uint? AvailablePowerT2 { get; set; }
        public uint? AvailablePowerT3 { get; set; }
        public uint? AvailablePowerT4 { get; set; }
        public uint? AvailablePowerT5 { get; set; }
        public uint? AvailablePowerT6 { get; set; }
        public uint? EngagedPowerT1 { get; set; }
        public uint? EngagedPowerT2 { get; set; }
        public uint? EngagedPowerT3 { get; set; }
        public uint? EngagedPowerT4 { get; set; }
        public uint? EngagedPowerT5 { get; set; }
        public uint? EngagedPowerT6 { get; set; }
        public uint? AllowancePower { get; set; }
        public uint? ReductionFactor { get; set; }
        public bool? AutomaticSupplyBreak { get; set; }
        public string TariffCode { get; set; }
        public bool? BidirectionalSupply { get; set; }
        public MdmSupplyStatus? SupplyStatus { get; set; }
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
        public DateTime? RemovalReadingsTimestamp { get; set; }
        public double? RemovalReadingsActiveEnergyT1 { get; set; }
        public double? RemovalReadingsActiveEnergyT2 { get; set; }
        public double? RemovalReadingsActiveEnergyT3 { get; set; }
        public double? RemovalReadingsActiveEnergyT4 { get; set; }
        public double? RemovalReadingsActiveEnergyT5 { get; set; }
        public double? RemovalReadingsActiveEnergyT6 { get; set; }
        public DateTime? LastBillingReadingsTimestamp { get; set; }
        public double? LastBillingReadingsActiveEnergyT1 { get; set; }
        public double? LastBillingReadingsActiveEnergyT2 { get; set; }
        public double? LastBillingReadingsActiveEnergyT3 { get; set; }
        public double? LastBillingReadingsActiveEnergyT4 { get; set; }
        public double? LastBillingReadingsActiveEnergyT5 { get; set; }
        public double? LastBillingReadingsActiveEnergyT6 { get; set; }
        public uint? Tsen { get; set; }
        public MdmNetworkConnectionKind? NetworkConnectionKind { get; set; }
        public string AlternativeSupplyPointCode { get; set; }
    }
}
