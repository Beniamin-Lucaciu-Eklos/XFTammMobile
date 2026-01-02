using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings
{
    /// <summary>
    /// A default command sw settings
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DefaultWorkOrderCommandSettingsV1 : ITrnDto
    {
        [TrnMap(MdmProperty.CustomTariff1)]
        public CustomStringSettingV1 CustomTariff1 { get; set; }

        [TrnMap(MdmProperty.CustomTariff2)]
        public CustomStringSettingV1 CustomTariff2 { get; set; }

        [TrnMap(MdmProperty.CustomTariff3)]
        public CustomStringSettingV1 CustomTariff3 { get; set; }

        [TrnMap(MdmProperty.CustomTariff4)]
        public CustomStringSettingV1 CustomTariff4 { get; set; }

        [TrnMap(MdmProperty.BidirectionalSupplyTariffCode)]
        public string BidirectionalSupplyTariffCode { get; set; }

        [TrnMap(MdmProperty.UnidirectionalSupplyTariffCode)]
        public string UnidirectionalSupplyTariffCode { get; set; }

        [TrnMap(MdmProperty.SupplyStartDate)]
        public DateTime? SupplyStartDate { get; set; }

        [TrnMap(MdmProperty.SupplyEndDate)]
        public DateTime? SupplyEndDate { get; set; }

        [TrnMap(MdmProperty.Tsen)]
        public uint? Tsen { get; set; }

        [TrnMap(MdmProperty.PegiCode)]
        public string PegiCode { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayCustomMessage1)]
        public string DeviceDisplayCustomMessage1 { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayCustomMessage2)]
        public string DeviceDisplayCustomMessage2 { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayCustomMessage3)]
        public string DeviceDisplayCustomMessage3 { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayCustomMessage4)]
        public string DeviceDisplayCustomMessage4 { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayCustomMessage5)]
        public string DeviceDisplayCustomMessage5 { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayTraderDescription)]
        public string DeviceDisplayTraderDescription { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayTraderPhoneNumber)]
        public string DeviceDisplayTraderPhoneNumber { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayCustomerCode)]
        public string DeviceDisplayCustomerCode { get; set; }

        [TrnMap(MdmProperty.DeviceDisplaySupplyContractStartDate)]
        public DateTime? DeviceDisplaySupplyContractStartDate { get; set; }

        [TrnMap(MdmProperty.BillingStartDate)]
        public DateTime? BillingStartDate { get; set; }

        [TrnMap(MdmProperty.CalendarCode)]
        public string CalendarCode { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayMessageMode)]
        public MdmDeviceDisplayMessageMode? DeviceDisplayMessageMode { get; set; }

        [TrnMap(MdmProperty.CompanyCode)]
        public string CompanyCode { get; set; }

        [TrnMap(MdmProperty.LoadProfileSamplingFrequency)]
        public uint? LoadProfileSamplingFrequency { get; set; }

        [TrnMap(MdmProperty.ReadingDay)]
        public uint? ReadingDay { get; set; }

        [TrnMap(MdmProperty.ReadingMonth)]
        public uint? ReadingMonth { get; set; }

        [TrnMap(MdmProperty.ReadingRecurrence)]
        public uint? ReadingRecurrence { get; set; }

        [TrnMap(MdmProperty.GeographicalAreaCode)]
        public string GeographicalAreaCode { get; set; }

        [TrnMap(MdmProperty.MonoPhaseDeviceEngagedPower)]
        public uint? MonoPhaseDeviceEngagedPower { get; set; }

        [TrnMap(MdmProperty.MonoPhaseDeviceAvailablePower)]
        public uint? MonoPhaseDeviceAvailablePower { get; set; }

        [TrnMap(MdmProperty.ThreePhaseDeviceEngagedPower)]
        public uint? ThreePhaseDeviceEngagedPower { get; set; }

        [TrnMap(MdmProperty.ThreePhaseDeviceAvailablePower)]
        public uint? ThreePhaseDeviceAvailablePower { get; set; }

        [TrnMap(MdmProperty.SemiDirectDeviceEngagedPower)]
        public uint? SemiDirectDeviceEngagedPower { get; set; }

        [TrnMap(MdmProperty.SemiDirectDeviceAvailablePower)]
        public uint? SemiDirectDeviceAvailablePower { get; set; }

        [TrnMap(MdmProperty.BidirectionalSupply)]
        public bool? BidirectionalSupply { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayCode)]
        public string DeviceDisplayCode { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayCustomCode1)]
        public CustomStringSettingV1 DeviceDisplayCustomCode1 { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayCustomCode2)]
        public CustomStringSettingV1 DeviceDisplayCustomCode2 { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayCustomCode3)]
        public CustomStringSettingV1 DeviceDisplayCustomCode3 { get; set; }

        [TrnMap(MdmProperty.DeviceDisplayCustomCode4)]
        public CustomStringSettingV1 DeviceDisplayCustomCode4 { get; set; }

        [TrnMap(MdmProperty.PrimaryElementRatioTransformer)]
        public uint? PrimaryElementRatioTransformer { get; set; }

        [TrnMap(MdmProperty.SecondaryElementRatioTransformer)]
        public uint? SecondaryElementRatioTransformer { get; set; }

        [TrnMap(MdmProperty.ReductionFactor)]
        public uint? ReductionFactor { get; set; }

        [TrnMap(MdmProperty.DisconnectableSupply)]
        public bool? DisconnectableSupply { get; set; }

        [TrnMap(MdmProperty.BillingPeriodicity)]
        public uint? BillingPeriodicity { get; set; }

        [TrnMap(MdmProperty.CustomNumberOfTokenValidityDays1)]
        public CustomUintSettingV1 CustomNumberOfTokenValidityDays1 { get; set; }

        [TrnMap(MdmProperty.CustomNumberOfTokenValidityDays2)]
        public CustomUintSettingV1 CustomNumberOfTokenValidityDays2 { get; set; }

        [TrnMap(MdmProperty.EnabledCategoriesForCompanyCode)]
        public List<MdmCommandCategory> EnabledCategoriesForCompanyCode { get; set; }

        [TrnMap(MdmProperty.TariffConfigurations)]
        public List<DayTariffConfigurationV1> TariffConfigurations { get; set; }

        [TrnMap(MdmProperty.NetworkConnectionKind)]
        public MdmNetworkConnectionKind? NetworkConnectionKind { get; set; }

        [TrnMap(MdmProperty.AlternativeSupplyPointCode)]
        public string AlternativeSupplyPointCode { get; set; }

        [TrnMap(MdmProperty.TechnologyCode)]
        public string TechnologyCode { get; set; }

        [TrnMap(MdmProperty.RetryIntervalMinutes)]
        public uint? RetryIntervalMinutes { get; set; }

        [TrnMap(MdmProperty.LoadProfilesDepthDays)]
        public uint? LoadProfilesDepthDays { get; set; }
    }

    /// <summary>
    /// A custom string setting
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CustomStringSettingV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Value)]
        public string Value { get; set; }

        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

    }

    /// <summary>
    /// A custom uint setting
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CustomUintSettingV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Value)]
        public uint? Value { get; set; }

        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

    }
}
