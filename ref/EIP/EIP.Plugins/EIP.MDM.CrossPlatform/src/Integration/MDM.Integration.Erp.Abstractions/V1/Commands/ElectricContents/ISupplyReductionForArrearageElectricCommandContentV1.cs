using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Configurations;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Content about command of type "Supply reduction for arrearage", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface)]
    public interface ISupplyReductionForArrearageElectricCommandContentV1 : IWeekTariffConfigurationV1, ISupplyBidirectionalityConfigurationV1
    {
        /// <summary>
        /// Engaged power T1
        /// </summary>
        uint? EngagedPowerT1 { get; set; }

        /// <summary>
        /// Engaged power T2
        /// </summary>
        uint? EngagedPowerT2 { get; set; }

        /// <summary>
        /// Engaged power T3
        /// </summary>
        uint? EngagedPowerT3 { get; set; }

        /// <summary>
        /// Engaged power T4
        /// </summary>
        uint? EngagedPowerT4 { get; set; }

        /// <summary>
        /// Engaged power T5
        /// </summary>
        uint? EngagedPowerT5 { get; set; }

        /// <summary>
        /// Engaged power T6
        /// </summary>
        uint? EngagedPowerT6 { get; set; }

        /// <summary>
        /// Available power T1
        /// </summary>
        uint? AvailablePowerT1 { get; set; }

        /// <summary>
        /// Available power T2
        /// </summary>
        uint? AvailablePowerT2 { get; set; }

        /// <summary>
        /// Available power T3
        /// </summary>
        uint? AvailablePowerT3 { get; set; }

        /// <summary>
        /// Available power T4
        /// </summary>
        uint? AvailablePowerT4 { get; set; }

        /// <summary>
        /// Available power T5
        /// </summary>
        uint? AvailablePowerT5 { get; set; }

        /// <summary>
        /// Available power T6
        /// </summary>
        uint? AvailablePowerT6 { get; set; }

        /// <summary>
        /// Maximum produced power expressed in W (output power)
        /// </summary>
        uint? MaximumProducedPower { get; set; }

        /// <summary>
        /// Disconnectable supply (true= disconnectable if the requested power is higher than the available power)
        /// </summary>
        bool? DisconnectableSupply { get; set; }

        /// <summary>
        /// Sampling frequency of load profile expressed in minutes
        /// </summary>
        uint? LoadProfileSamplingFrequency { get; set; }

        /// <summary>
        /// Calendar code
        /// </summary>
        string CalendarCode { get; set; }

        /// <summary>
        /// Reading day
        /// </summary>
        uint? ReadingDay { get; set; }

        /// <summary>
        /// Reading month
        /// </summary>
        uint? ReadingMonth { get; set; }

        /// <summary>
        /// Reading recurrence
        /// </summary>
        uint? ReadingRecurrence { get; set; }

        /// <summary>
        /// Requested bidirectional flag (true= bidirectional)
        /// </summary>
        new bool? BidirectionalSupply { get; set; }

        /// <summary>
        /// Reduction factor
        /// </summary>
        uint? ReductionFactor { get; set; }

        /// <summary>
        /// (Ampere transformer) Primary element ratio transformer (KAPI)
        /// </summary>
        uint? PrimaryElementRatioTransformer { get; set; }

        /// <summary>
        /// (Ampere transformer) Secondary element ratio transformer (KASI)
        /// </summary>
        uint? SecondaryElementRatioTransformer { get; set; }

        /// <summary>
        /// Supply start date
        /// </summary>
        DateTime? SupplyStartDate { get; set; }

        /// <summary>
        /// Supply end date
        /// </summary>
        DateTime? SupplyEndDate { get; set; }

        /// <summary>
        /// Billing start date
        /// </summary>
        DateTime? BillingStartDate { get; set; }

        /// <summary>
        /// Billing periodicity
        /// </summary>
        uint? BillingPeriodicity { get; set; }

        /// <summary>
        /// PEGI Code
        /// </summary>
        string PegiCode { get; set; }

        /// <summary>
        /// Device Display Code 
        /// </summary>
        string DeviceDisplayCode { get; set; }

        /// <summary>
        /// Custom messages for device display
        /// </summary>
        List<string> DeviceDisplayCustomMessages { get; set; }

        /// <summary>
        /// Trader description for device display
        /// </summary>
        string DeviceDisplayTraderDescription { get; set; }

        /// <summary>
        /// Trader phone for device display
        /// </summary>
        string DeviceDisplayTraderPhoneNumber { get; set; }

        /// <summary>
        /// Customer code for device display 
        /// </summary>
        string DeviceDisplayCustomerCode { get; set; }

        /// <summary>
        /// Supply contract start date for device display
        /// </summary>
        DateTime? DeviceDisplaySupplyContractStartDate { get; set; }

        /// <summary>
        /// Device Display Message Mode
        /// </summary>
        MdmDeviceDisplayMessageMode? DeviceDisplayMessageMode { get; set; }

        /// <summary>
        /// Language for device display, see <see cref="MdmDeviceLanguage"/> 
        /// </summary>
        MdmDeviceLanguage? DeviceDisplayLanguage { get; set; }

        /// <summary>
        /// Execution strategy code 
        /// </summary>
        string ExecutionStrategyCode { get; set; }

        /// <summary>
        /// Tsen
        /// </summary>
        uint? Tsen { get; set; }

        /// <summary>
        /// Current bidirectional flag (true= bidirectional)
        /// </summary>
        new bool? CurrentBidirectionalSupply { get; set; }

        /// <summary>
        /// Current Supply status
        /// </summary>
        MdmSupplyStatus? CurrentSupplyStatus { get; set; }

        /// <summary>
        /// Alternative Supply Point Code
        /// </summary>
        string AlternativeSupplyPointCode { get; set; }
    }
}