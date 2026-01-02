using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Content about Work order request of type "Shifting", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderShiftingElectricContentV1 : IRemovalElectricCommandContentV1, IInstallationElectricCommandContentV1, IMeasurementReprogrammingElectricConfigurationV1
    {
        /// <summary>
        /// (Ampere transformer) Primary element ratio transformer (KAPI)
        /// </summary>
        public uint? PrimaryElementRatioTransformer { get; set; }

        /// <summary>
        /// (Ampere transformer) Secondary element ratio transformer (KASI)
        /// </summary>
        public uint? SecondaryElementRatioTransformer { get; set; }

        /// <summary>
        /// Engaged power T1
        /// </summary>
        public uint? EngagedPowerT1 { get; set; }

        /// <summary>
        /// Engaged power T2
        /// </summary>
        public uint? EngagedPowerT2 { get; set; }

        /// <summary>
        /// Engaged power T3
        /// </summary>
        public uint? EngagedPowerT3 { get; set; }

        /// <summary>
        /// Engaged power T4
        /// </summary>
        public uint? EngagedPowerT4 { get; set; }

        /// <summary>
        /// Engaged power T5
        /// </summary>
        public uint? EngagedPowerT5 { get; set; }

        /// <summary>
        /// Engaged power T6
        /// </summary>
        public uint? EngagedPowerT6 { get; set; }

        /// <summary>
        /// Available power T1
        /// </summary>
        public uint? AvailablePowerT1 { get; set; }

        /// <summary>
        /// Available power T2
        /// </summary>
        public uint? AvailablePowerT2 { get; set; }

        /// <summary>
        /// Available power T3
        /// </summary>
        public uint? AvailablePowerT3 { get; set; }

        /// <summary>
        /// Available power T4
        /// </summary>
        public uint? AvailablePowerT4 { get; set; }

        /// <summary>
        /// Available power T5
        /// </summary>
        public uint? AvailablePowerT5 { get; set; }

        /// <summary>
        /// Available power T6
        /// </summary>
        public uint? AvailablePowerT6 { get; set; }

        /// <summary>
        /// Maximum produced power expressed in W (output power)
        /// </summary>
        public uint? MaximumProducedPower { get; set; }

        /// <summary>
        /// Requested bidirectional flag (true= bidirectional)
        /// </summary>
        public bool? BidirectionalSupply { get; set; }

        /// <summary>
        /// Disconnectable supply (true= disconnectable if the requested power is higher than the available power)
        /// </summary>
        public bool? DisconnectableSupply { get; set; }

        /// <summary>
        /// Tariff code
        /// </summary>
        public string TariffCode { get; set; }

        /// <summary>
        /// Sampling frequency of load profile expressed in minutes
        /// </summary>
        public uint? LoadProfileSamplingFrequency { get; set; }

        /// <summary>
        /// Calendar code
        /// </summary>
        public string CalendarCode { get; set; }

        /// <summary>
        /// Reduction factor
        /// </summary>
        public uint? ReductionFactor { get; set; }

        /// <summary>
        /// Token validity
        /// </summary>
        public uint? NumberOfTokenValidityDays { get; set; }

        /// <summary>
        /// Supply start date
        /// </summary>
        public DateTime? SupplyStartDate { get; set; }

        /// <summary>
        /// Supply end date
        /// </summary>
        public DateTime? SupplyEndDate { get; set; }


        /// <summary>
        /// Billing start date
        /// </summary>
        public DateTime? BillingStartDate { get; set; }


        /// <summary>
        /// Billing periodicity
        /// </summary>
        public uint? BillingPeriodicity { get; set; }

        /// <summary>
        /// PEGI Code
        /// </summary>
        public string PegiCode { get; set; }

        /// <summary>
        /// Device Display Code 
        /// </summary>
        public string DeviceDisplayCode { get; set; }

        /// <summary>
        /// Custom messages for device display
        /// </summary>
        public List<string> DeviceDisplayCustomMessages { get; set; }

        /// <summary>
        /// Trader description for device display
        /// </summary>
        public string DeviceDisplayTraderDescription { get; set; }

        /// <summary>
        /// Trader phone for device display
        /// </summary>
        public string DeviceDisplayTraderPhoneNumber { get; set; }

        /// <summary>
        /// Customer code for device display 
        /// </summary>
        public string DeviceDisplayCustomerCode { get; set; }

        /// <summary>
        /// Supply contract start date for device display
        /// </summary>
        public DateTime? DeviceDisplaySupplyContractStartDate { get; set; }

        /// <summary>
        /// Device Display Message Mode
        /// </summary>
        public MdmDeviceDisplayMessageMode? DeviceDisplayMessageMode { get; set; }

        /// <summary>
        /// Tsen
        /// </summary>
        public uint? Tsen { get; set; }

        /// <summary>
        /// Execution strategy code, see <see cref="MdmWorkOrderExecutionStrategyCode"/> 
        /// </summary>
        public string ExecutionStrategyCode { get; set; }

        /// <summary>
        /// Reading day
        /// </summary>
        public uint? ReadingDay { get; set; }

        /// <summary>
        /// Reading month
        /// </summary>
        public uint? ReadingMonth { get; set; }

        /// <summary>
        /// Reading recurrence
        /// </summary>
        public uint? ReadingRecurrence { get; set; }

        /// <summary>
        /// Tariff configurations
        /// </summary>
        public List<DayTariffConfigurationV1> TariffConfigurations { get; set; }

        /// <summary>
        /// Alternative Supply Point Code
        /// </summary>
        public string AlternativeSupplyPointCode { get; set; }

        /// <summary>
        /// Network connection kind
        /// </summary>
        public MdmNetworkConnectionKind? NetworkConnectionKind { get; set; }

        /// <summary>
        /// Expected Meter Code (for example GISM/GIST/GISS/GEMIS/GETIS/GESIS)
        /// </summary>
        public string ExpectedMeterCode { get; set; }

        /// <summary>
        /// Expected Device Serial Number (for Installation)
        /// </summary>
        public string ExpectedDeviceSerialNumber { get; set; }

        /// <summary>
        /// Current bidirectional flag (true= bidirectional)
        /// </summary>
        public bool? CurrentBidirectionalSupply { get; set; }

        /// <summary>
        /// Supply point role
        /// </summary>
        public MdmPhysicalDeliveryPointsCategory? SupplyPointRole { get; set; }

        /// <summary>
        /// Current supply point role
        /// </summary>
        public MdmPhysicalDeliveryPointsCategory? CurrentSupplyPointRole { get; set; }

        /// <summary>
        /// Device size class (SinglePhase/ThreePhase/SemiDirect)
        /// </summary>
        public MdmExternalSizeClassKind? DeviceSizeClass { get; set; }

        /// <summary>
        /// Current device size class (SinglePhase/ThreePhase/SemiDirect)
        /// </summary>
        public MdmExternalSizeClassKind? CurrentDeviceSizeClass { get; set; }

        /// <summary>
        /// Current engaged power T1
        /// </summary>
        public uint? CurrentEngagedPowerT1 { get; set; }

        /// <summary>
        /// Current engaged power T2
        /// </summary>
        public uint? CurrentEngagedPowerT2 { get; set; }

        /// <summary>
        /// Current engaged power T3
        /// </summary>
        public uint? CurrentEngagedPowerT3 { get; set; }

        /// <summary>
        /// Current engaged power T4
        /// </summary>
        public uint? CurrentEngagedPowerT4 { get; set; }

        /// <summary>
        /// Current engaged power T5
        /// </summary>
        public uint? CurrentEngagedPowerT5 { get; set; }

        /// <summary>
        /// Current engaged power T6
        /// </summary>
        public uint? CurrentEngagedPowerT6 { get; set; }

        /// <summary>
        /// Current available power T1
        /// </summary>
        public uint? CurrentAvailablePowerT1 { get; set; }

        /// <summary>
        /// Current available power T2
        /// </summary>
        public uint? CurrentAvailablePowerT2 { get; set; }

        /// <summary>
        /// Current available power T3
        /// </summary>
        public uint? CurrentAvailablePowerT3 { get; set; }

        /// <summary>
        /// Current available power T4
        /// </summary>
        public uint? CurrentAvailablePowerT4 { get; set; }

        /// <summary>
        /// Current available power T5
        /// </summary>
        public uint? CurrentAvailablePowerT5 { get; set; }

        /// <summary>
        /// Current available power T6
        /// </summary>
        public uint? CurrentAvailablePowerT6 { get; set; }

        /// <summary>
        /// Geographical Area Code
        /// </summary>
        public string GeographicalAreaCode { get; set; }
    }
}
