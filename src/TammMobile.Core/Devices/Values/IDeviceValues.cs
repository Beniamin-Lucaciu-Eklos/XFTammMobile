using System;
using System.Collections.Generic;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices.Values;
using TammMobile.Core.Devices.Values.Water;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using TammMobile.Core.Devices;
using Tsm.Dlms;

namespace TammMobile.Core.Devices
{
    //TMBL merge with device data
    public partial interface IDeviceValues : ITammDeviceValueStore, IDeviceIdentity, IEnumerable<IDeviceValue>, ITrnAcquireService<IDeviceValues>, ITrnClearService<IDeviceValues>
    {
        IDeviceValue<T> AddDeviceValue<T>(string propertyName);

        IDeviceValue this[string propertyName] { get; }

        IDeviceValue<string> LdnUIBoard { get; }
        string StatusWord { get; set; }
        string ExtendedStatusWord { get; set; }
        string ExtendedStatusWord2 { get; set; }
        string ExtendedStatusWord3 { get; set; }
        string HwVersion { get; set; }
        string SwVersion { get; set; }
        string SwVersion2 { get; set; }
        string FixedSwVersion { get; set; }

        string CECode { get; }
        string CESerialNumber { get; }

        string AlternativeSupplyPointCode { get; set; }

        bool? DisconnectableSupply { get; set; }

        bool? BidirectionalSupply { get; set; }

        uint? ReductionFactor { get; set; }

        MdmSupplyStatus? SupplyStatus { get; set; }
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
        uint? LoadProfileSamplingFrequency { get; set; }
        string CalendarCode { get; set; }
        DateTime? RemovalReadingsTimestamp { get; set; }
        double? RemovalReadingsActiveEnergyT1 { get; set; }
        double? RemovalReadingsActiveEnergyT2 { get; set; }
        double? RemovalReadingsActiveEnergyT3 { get; set; }
        double? RemovalReadingsActiveEnergyT4 { get; set; }
        double? RemovalReadingsActiveEnergyT5 { get; set; }
        double? RemovalReadingsActiveEnergyT6 { get; set; }
        DateTime? LastBillingReadingsTimestamp { get; set; }
        double? LastBillingReadingsActiveEnergyT1 { get; set; }
        double? LastBillingReadingsActiveEnergyT2 { get; set; }
        double? LastBillingReadingsActiveEnergyT3 { get; set; }
        double? LastBillingReadingsActiveEnergyT4 { get; set; }
        double? LastBillingReadingsActiveEnergyT5 { get; set; }
        double? LastBillingReadingsActiveEnergyT6 { get; set; }

        MdmNetworkVoltageKind? NetworkVoltageKind { get; set; }

        MdmNetworkConnectionKind? NetworkConnectionKind { get; set; }

        uint? Tsen { get; set; }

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

        uint? AllowancePower { get; set; }

        string TariffCode { get; set; }

        ITammMobileDeviceReadingsV1 Readings { get; }
        ITammMobileDeviceReadingsV1 AdditionalReadings { get; }

        IDeviceValue<string> DeviceClass { get; }
        
        IDeviceValue<string> DeviceCode{ get; }
        
        IDeviceValue<string> Disco { get; }

        IDeviceValue<DeviceAssociationKind> FirmwareUpdateModality { get; }
        IDeviceValue<List<PreProtectedInfo>> FirmwareInitiatePreProtectedMessages { get; }
        IDeviceValue<string> FirmwareImagePathFileName { get; }
        IDeviceValue<byte[]> FirmwareImageKDL { get; }
        IDeviceValue<byte[]> FirmwareImageHashTag { get; }
        IDeviceValue<byte[]> FirmwareKeyC { get; }
        IDeviceValue<FirmwareOperation> FirmwareOperation { get; }

        IDeviceValue<DeviceStatus> Status { get; }
        IDeviceValue<CurrentDiagnosticsFlags> CurrentDiagnostics { get; }
        IDeviceValue<CurrentDiagnosticsFlags> ModemCurrentDiagnostics { get; }

        IDeviceValue<AlarmMaskFlags> AlarmMask { get; }

        IDeviceLocalDateTime LocalDateTime { get; }
        IDeviceValue<bool> DaylightSavingsEnabled { get; }
        IDeviceValue<KnownTimeZoneValue?> TimeZone { get; }

        IDeviceValue<TimeSpan?> StartOfConventionalGasDay { get; }

        IDeviceValue<bool> IsSacCommunicationEnabled { get; }
        IDeviceValue<NBIoTMode> NBIoTMode { get; }
        IDeviceValue<PairingCommunicationModuleReading> CurrentPairingCommunicationModule { get; }
        IDeviceValue<PairingCommunicationModuleWriting> PairingCommunicationModule { get; }
        IDeviceValue<CommunicationPriority> CommunicationPrioritySsmIcon250Lte { get; }

        IDeviceValue<TimeSpan?> AwakeningTime1 { get; }
        IDeviceValue<TimeSpan?> AwakeningTime2 { get; }
        IDeviceValue<TimeSpan?> AwakeningTime3 { get; }
        IDeviceValue<TimeSpan?> AwakeningTime4 { get; }
        IDeviceValue<TimeSpan?> AwakeningTime5 { get; }
        IEnumerable<IDeviceValue<TimeSpan?>> AwakeningTimes { get; }
        IDeviceValue<int?> WakeUpDurationMinutes { get; }

        IDeviceValue<TimeSpan?> PM1RandomAwakeningTime { get; }

        IDeviceValue<string> Apn { get; }
        IDeviceValue<string> Apn2 { get; }
        IDeviceValue<uint?> PLMN { get; }

        IDeviceValue<string> Username { get; }
        IDeviceValue<string> Username2 { get; }
        IDeviceValue<string> Password { get; }
        IDeviceValue<string> Password2 { get; }

        IDeviceValue<string> IPAddress { get; }
        IDeviceValue<string> Port { get; }

        IDeviceValue<string> InternalIPAddress { get; }
        IDeviceValue<string> InternalPort { get; }

        IDeviceValue<string> SimPin { get; }
        IDeviceValue<string> SimPin2 { get; }
        IDeviceValue<string> SimTelephoneNumber { get; }
        IDeviceValue<string> SimTelephoneNumber2 { get; }
        IDeviceValue<string> ICCIDEmbeddedSim { get; }
        IDeviceValue<string> ICCIDExternalSim { get; }
        IDeviceValue<bool> IsSimOnChip { get; }

        IDeviceValue<RemoteClient> Client1 { get; }
        IDeviceValue<RemoteClient> Client2 { get; }

        IDeviceValue<double> InstantGSMSignalDB { get; }
        IDeviceValue<short> GSMSignal { get; }
        IDeviceValue<string> PP3CellInfo { get; }
        IDeviceValue<UniTSPM1NetworkStatusModeFlags> PM1NetworkStatus { get; }
        IDeviceValue<byte> MaxDurationMinutes { get; }
        IDeviceValue<byte> InterPacketDelay { get; }

        IDeviceValue<GsmStatus> GsmStatus { get; }
        IDeviceValue<ModemNetworkStatus> ModemNetworkStatus { get; }

        IDeviceValue<ModemStatus> ModemStatus { get; }

        IDeviceValue<PhysicalChannel?> RFChannel { get; }

        IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan { get; }
        IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan2 { get; }
        IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan3 { get; }
        IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan4 { get; }
        IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan5 { get; }
        IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan6 { get; }

        IDeviceValue<PM1PowerLevel> PM1TransmittingERPower { get; }
        IDeviceValue<PM1PowerLevel> PM1TransmittingERPower2 { get; }
        IDeviceValue<PM1PowerLevel> PM1TransmittingERPower3 { get; }
        IDeviceValue<PM1PowerLevel> PM1TransmittingERPower4 { get; }
        IDeviceValue<PM1PowerLevel> PM1TransmittingERPower5 { get; }
        IDeviceValue<PM1PowerLevel> PM1TransmittingERPower6 { get; }

        IDeviceValue<PM1AffiliationModality> PM1AffiliationModality { get; }

        IDeviceValue<BatteryInfo> Battery0 { get; }
        IDeviceValue<BatteryInfo> Battery1 { get; }
        IDeviceValue<BatteryInfo> BatteryM1 { get; }
        IDeviceValue<BatteryInfo> BatteryM2 { get; }
        IDeviceValue<BatteryInfo> BatteryM3 { get; }
        IDeviceValue<BatteryInfo> BatteryM4 { get; }
        IDeviceValue<BatteryChangeSettings> BatteryChangeSettings { get; }
        IDeviceValue<int?> BatteryPerc0 { get; }
        IDeviceValue<int?> BatteryPerc1 { get; }

        IDeviceValue<double> VE { get; }
        IDeviceValue<double> VME { get; }
        IDeviceValue<double> QB { get; }
        IDeviceValue<double> QM { get; }
        IDeviceValue<double> VM { get; }
        IDeviceValue<double> VB { get; }
        IDeviceValue<double> AverageHourConvertedFlow { get; }
        IDeviceValue<double> AverageHourNotConvertedFlow { get; }
        IDeviceValue<double> AverageHourPressure { get; }
        IDeviceValue<double> AverageHourTemperature { get; }
        IDeviceValue<double> CurrentPressure { get; }
        IDeviceValue<double> CurrentTemperature { get; }
        IDeviceValue<double> MinimumPressureThreshold { get; }
        IDeviceValue<double> MaximumPressureThreshold { get; }
        IDeviceValue<double> LowPressureThreshold { get; }
        IDeviceValue<double> HighPressureThreshold { get; }
        IDeviceValue<double> MaximumFlowrateThreshold { get; }
        IDeviceValue<double> HighFlowrateThreshold { get; }

        IDeviceValue<bool> ValveState { get; }
        IDeviceValue<ValveControlStateValue?> ValveControlState { get; }
        IDeviceValue<DLMSValveClosureCauseFiorentiniSSMIcon250LTECodes> ValveLastClosureCauseSsmIcon250Lte { get; }

        IDeviceValue<bool> ValveClosedDueToCommunicationAbsenceForFewDays { get; }
        IDeviceValue<bool> ValveClosedDueToFewTamperingAttempts { get; }
        IDeviceValue<bool> ValveClosedDueToBatteryLevelBelowDefinedValue { get; }
        IDeviceValue<bool> ValveClosedDueToUnauthorizedBatteryChange { get; }
        IDeviceValue<bool> ValveClosedDueToBatteryChangeTimeExceededMaximumLimit { get; }
        IDeviceValue<bool> ValveClosedDueToMeasuringSystemFault { get; }
        IDeviceValue<bool> ValveClosedDueToRemoteOrLocalCommand { get; }
        IDeviceValue<bool> ValveClosedDueToExhaustedPasswordAttempts { get; }
        IDeviceValue<bool> ValveClosedDueToExhaustedOpenAttempsDuringLeak { get; }

        IDeviceValue<bool> ValveMustBeClosedWhenCommAbsenceForAConfigurableTime { get; }
        IDeviceValue<ushort?> ValveNumberOfDaysWithoutCommsThreshold { get; }
        IDeviceValue<bool> ValveMustBeClosedWhenTamperingAttemptsAboveThreshold { get; }
        IDeviceValue<uint?> ValveTamperingAttemptsThreshold { get; }
        IDeviceValue<bool> ValveMustBeClosedWhenCriticalBatteryLevel { get; }
        
        IDeviceValue<bool> ValveMustBeClosedWhenUnauthorizedBatteryChange { get; }
        IDeviceValue<bool> ValveMustBeClosedWhenTooLongBatteryChange { get; }
        IDeviceValue<bool> ValveMustBeClosedWhenMeasuringSystemFault { get; }
        IDeviceValue<bool> ValveCannotBeClosedOnSpecialDays { get; }
        IDeviceValue<bool> ValveMustBeClosedWhenTamperingEvent { get; }
        IDeviceValue<bool> ValveMustBeClosedWhenOverflowEvent { get; }
        IDeviceValue<bool> ValveMustBeClosedWhenBackflowEvent { get; }
        IDeviceValue<bool> ValveMustBeClosedWhenBatteryLowEvent { get; }
        IDeviceValue<bool> ValvePINNeededForOpening { get; }
        IDeviceValue<string> ValveEnablePin { get; }
        IDeviceValue<bool> ValveMandatoryTestOnLossInOpening { get; }

        //SSM Icon 250 LTE only
        IDeviceValue<bool> ValveMustBeClosedWhenEnableLeakageTestAndFail { get; }
        IDeviceValue<bool> ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute { get; }
        IDeviceValue<bool> ValveMustBeClosedWhenPressureIsOutOfRange { get; }
        IDeviceValue<bool> ValveMustBeCloseWhenPowerRestoredAfterInterruption { get; } //Gen3
        IDeviceValue<bool> ValveMustBeClosedWhenGasTemperatureIsOutOfRange { get; }
        IDeviceValue<bool> ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange { get; }
        IDeviceValue<bool> ValveMustBeClosedWhenAirDetectedIntoGasPipe { get; }
        IDeviceValue<bool> ValveMustBeClosedWhenEarthquakeIsDetected { get; }

        IDeviceValue<bool> SetCommunicationBandCatMLte01 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte02 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte03 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte04 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte05 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte08 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte12 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte13 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte18 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte19 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte20 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte25 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte26 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte27 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte28 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte31 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte66 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte72 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte73 { get; }
        IDeviceValue<bool> SetCommunicationBandCatMLte85 { get; }

        IDeviceValue<bool> SetCommunicationBandNBIoTLte01 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte02 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte03 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte04 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte05 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte08 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte12 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte13 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte18 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte19 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte20 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte25 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte28 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte31 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte66 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte71 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte72 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte73 { get; }
        IDeviceValue<bool> SetCommunicationBandNBIoTLte85 { get; }

        IDeviceValue<ushort?> LeakageTestDuration { get; }
        IDeviceValue<ushort?> LeakageGasFlow { get; }

        IDeviceValue<uint> EnergyLoadProfileCount { get; }

        IDeviceValue<uint> DailyLoadProfileInUse { get; }
        IDeviceValue<uint> DailyLoadProfileCount { get; }

        IDeviceValue<uint> HourlyLoadProfileInUse { get; }
        IDeviceValue<uint> HourlyLoadProfileCount { get; }

        IDeviceValue<uint> MetrologicalEventDownloadableRecords { get; }
        IDeviceValue<uint> MetrologicalEventLogbookEntriesCount { get; }

        IDeviceValue<uint> AlarmLogbookEntriesInUse { get; }
        IDeviceValue<uint> AlarmLogbookEntriesCount { get; }

        IDeviceValue<uint> NonMetrologicalEventDownloadableRecords { get; }
        IDeviceValue<uint> EventLogbookEntriesCount { get; }

        IDeviceValue<uint> NotEnrolledDetectedListDownloadableRecords { get; }
        IDeviceValue<uint> NotEnrolledDetectedListEntriesCount { get; }

        IDeviceValue<uint> EnrolledDetectedListDownloadableRecords { get; }
        IDeviceValue<uint> EnrolledDetectedListEntriesCount { get; }

        IDeviceValue<uint> WhiteListDevicesDownloadableRecords { get; }
        IDeviceValue<uint> WhiteListDevicesEntriesCount { get; }

        IDeviceValue<uint> BlackListDevicesDownloadableRecords { get; }
        IDeviceValue<uint> BlackListDevicesEntriesCount { get; }

        IDeviceValue<string> ElsterRawData { get; set; }

        IDeviceHistoricalValues Historical { get; set; }

        /// <summary>
        /// GME/Altro - Numero Eventi presenti nel dispositivo
        /// </summary>
        IDeviceValue<uint> EventsLogbookEntriesInUse { get; }

        /// <summary>
        /// GME/Altro - Numero di Eventi 
        /// </summary>
        IDeviceValue<uint> EventsLogbookEntriesCount { get; }

        IDeviceValue<DeviceMeasuresSearchResult> DailyEnergySamples { get; }

        IDeviceValue<DeviceMeasuresSearchResult> LastEnergyActiveImpSearch { get; }
        IDeviceValue<DeviceMeasuresSearchResult> LastEnergyActiveExpSearch { get; }
        IDeviceValue<DeviceMeasuresSearchResult> LastEnergyReactiveQISearch { get; }
        IDeviceValue<DeviceMeasuresSearchResult> LastEnergyReactiveQIISearch { get; }
        IDeviceValue<DeviceMeasuresSearchResult> LastEnergyReactiveQIIISearch { get; }
        IDeviceValue<DeviceMeasuresSearchResult> LastEnergyReactiveQIVSearch { get; }

        IDeviceValue<bool> IsCurrentDiagnosticsToBeReset { get; }
        IDeviceValue<bool> IsMetrologicalEventToBeReset { get; }
        IDeviceValue<bool> IsNonMetrologicalEventToBeReset { get; }
        IDeviceValue<bool> IsNotEnrolledListToBeReset { get; }
        IDeviceValue<bool> IsEnrolledListToBeReset { get; }
        IDeviceValue<bool> IsWhiteListToBeReset { get; }
        IDeviceValue<bool> IsBlackListToBeReset { get; }

        IDeviceValue<bool> IsMetrologicalEventsToBeDownloaded { get; }
        IDeviceValue<bool> IsAlarmEventsToBeDownloaded { get; }
        IDeviceValue<bool> IsEarthquakeEventsToBeDownloaded { get; }

        IDeviceValue<bool> IsNotEnrolledListToBeDownloaded { get; }
        IDeviceValue<bool> IsEnrolledListToBeDownloaded { get; }
        IDeviceValue<bool> IsWhiteListToBeDownloaded { get; }
        IDeviceValue<bool> IsBlackListToBeDownloaded { get; }
        IDeviceValue<bool> IsLogSlave3ToBeDownloaded { get; }
        IDeviceValue<bool> IsLogSlave4ToBeDownloaded { get; }
        IDeviceValue<bool> IsLogSlave5ToBeDownloaded { get; }
        IDeviceValue<bool> IsAlarmsDatabaseToBeDownloaded { get; }
        IDeviceValue<bool> IsEventsDatabaseToBeDownloaded { get; }
        IDeviceValue<bool> IsTraceHourPressureToBeDownloaded { get; }
        IDeviceValue<bool> IsTraceHourTemperatureToBeDownloaded { get; }
        IDeviceValue<bool> IsTraceHourNonConvertedFlowToBeDownloaded { get; }
        IDeviceValue<bool> IsTraceHourConvertedFlowToBeDownloaded { get; }

        IDeviceValue<bool> IsPowerContractEventsToBeDownloaded { get; }
        IDeviceValue<bool> IsFirmwareEventsToBeDownloaded { get; }
        IDeviceValue<bool> IsSynchronizationEventsToBeDownloaded { get; }
        IDeviceValue<bool> IsConfigurationEventsToBeDownloaded { get; }
        IDeviceValue<bool> IsDisconnectControlEventsToBeDownloaded { get; }
        IDeviceValue<bool> IsPowerFailuresEventsToBeDownloaded { get; }
        IDeviceValue<bool> IsQualityOfServiceEventsToBeDownloaded { get; }
        IDeviceValue<bool> IsFraudEventsToBeDownloaded { get; }
        IDeviceValue<bool> IsDemandManagementEventsToBeDownloaded { get; }
        IDeviceValue<bool> IsCommonEventsToBeDownloaded { get; }

        IDeviceValue<bool> IsDailyTotalizersToBeDownloaded { get; }
        IDeviceValue<bool> IsTotalizersReadingsToBeDownloaded { get; }

        IDeviceValue<bool> IsBillingPeriodTotalizersToBeDownloaded { get; }
        IDeviceValue<bool> IsQuarterHourlyTracesToBeDownloaded { get; }
        IDeviceValue<bool> IsNonMetrologicalEventsToBeDownloaded { get; }

        IDeviceValue<List<DeviceOperationKind>> CloningOperations { get; }
        IDeviceValue<CloneConfigurationMode> CloneConfigurationMode { get; }
        IDeviceValue<string> CloneFilePath { get; }

        IDeviceValue<DLMSIMSetupInfo> IMSetupPermissions { get; }

        IEnigmaDeviceValues Enigma { get; }

        IJanzDeviceValues Janz { get; }

        IDeviceValue<float> PulseWeightVM { get; }
        IDeviceValue<Calibro> AssociatedMeterSize { get; }
        IDeviceValue<float> CO2CTR { get; }
        IDeviceValue<float> H2CTR { get; }
        IDeviceValue<float> PCSCTR { get; }
        IDeviceValue<float> DGasCTR { get; }

        IDeviceValue<uint?> PushFrequency1 { get; }
        IDeviceValue<uint?> PushFrequency2 { get; }

        IDeviceValue<sbyte> DemandActiveEnergyImportScaler { get; }
        IDeviceValue<sbyte> TotalActiveEnergyImportScaler { get; }
        IDeviceValue<sbyte> MaxActiveEnergyImportScaler { get; }

        IDeviceValue<double> ImportedActiveEnergyTotalizer { get; }
        IDeviceValue<double> ExportedActiveEnergyTotalizer { get; }
        IDeviceValue<double> ImportedActiveEnergyL1Totalizer { get; }
        IDeviceValue<double> ImportedActiveEnergyL2Totalizer { get; }
        IDeviceValue<double> ImportedActiveEnergyL3Totalizer { get; }
        IDeviceValue<double> ExportedActiveEnergyL1Totalizer { get; }
        IDeviceValue<double> ExportedActiveEnergyL2Totalizer { get; }
        IDeviceValue<double> ExportedActiveEnergyL3Totalizer { get; }

        IDeviceValue<double> ImportedApparentEnergyTotalizer { get; }
        IDeviceValue<double> ExportedApparentEnergyTotalizer { get; }
        IDeviceValue<double> ImportedReactiveEnergyTotalizer { get; }
        IDeviceValue<double> ExportedReactiveEnergyTotalizer { get; }
        IDeviceValue<double> ImportedReactiveInductiveEnergyTotalizer { get; }
        IDeviceValue<double> ImportedReactiveCapacitiveEnergyTotalizer { get; }
        IDeviceValue<double> ExportedReactiveInductiveEnergyTotalizer { get; }
        IDeviceValue<double> ExportedReactiveCapacitiveEnergyTotalizer { get; }
        IDeviceValue<double> ReactiveInductiveEnergyTotalizer { get; }
        IDeviceValue<double> ReactiveCapacitiveEnergyTotalizer { get; }

        IDeviceValue<double> ImportedActivePeakPower { get; }
        IDeviceValue<double> ExportedActivePeakPower { get; }

        IDeviceValue<double> InstantaneousActivePowerImport { get; }
        IDeviceValue<double> InstantaneousActivePowerExport { get; }
        IDeviceValue<double> InstantaneousCurrent { get; }
        IDeviceValue<double> InstantaneousVoltage { get; }

        IDeviceValue<double> InstantaneousVoltageL1 { get; }
        IDeviceValue<double> InstantaneousVoltageL2 { get; }
        IDeviceValue<double> InstantaneousVoltageL3 { get; }

        IDeviceValue<double> InstantaneousCurrentL1 { get; }
        IDeviceValue<double> InstantaneousCurrentL2 { get; }
        IDeviceValue<double> InstantaneousCurrentL3 { get; }

        IDeviceValue<double> InstantaneousVoltageDisplacementAngle { get; }
        IDeviceValue<double> InstantaneousVoltageDisplacementAngleL3L1 { get; }
        IDeviceValue<double> InstantaneousVoltageDisplacementAngleL3L2 { get; }
        IDeviceValue<double> InstantaneousVoltageDisplacementAngleL2L1 { get; }

        IDeviceValue<double> InstantaneousVoltageCurrentDisplacementAngle { get; }
        IDeviceValue<double> InstantaneousVoltageCurrentDisplacementAngleL1 { get; }
        IDeviceValue<double> InstantaneousVoltageCurrentDisplacementAngleL2 { get; }
        IDeviceValue<double> InstantaneousVoltageCurrentDisplacementAngleL3 { get; }

        IDeviceValue<double> InstantaneousPowerFactorL1 { get; }
        IDeviceValue<double> InstantaneousPowerFactorL2 { get; }
        IDeviceValue<double> InstantaneousPowerFactorL3 { get; }
        IDeviceValue<double> InstantaneousPowerFactor { get; }
        IDeviceValue<Tuple<ulong, ulong?>> LoggedMaxDemand1 { get; }
        IDeviceValue<Tuple<ulong, ulong?>> LoggedMaxDemand2 { get; }
        IDeviceValue<Tuple<ulong, ulong?>> LoggedMaxDemand3 { get; }
        IDeviceValue<Tuple<ulong, ulong?>> LoggedMaxDemand4 { get; }
        IDeviceValue<Tuple<ulong, ulong?>> LoggedMaxDemand5 { get; }
        IDeviceValue<Tuple<ulong, ulong?>> LoggedMaxDemand6 { get; }
        IDeviceValue<DeviceEventsSearchResult> PowerContractEventsSearchResult { get; }
        IDeviceValue<uint> PowerContractEventEntriesInUse { get; }
        IDeviceValue<uint> PowerContractEventEntriesCount { get; }

        IDeviceValue<DeviceEventsSearchResult> FirmwareEventsSearchResult { get; }
        IDeviceValue<uint> FirmwareEventEntriesInUse { get; }
        IDeviceValue<uint> FirmwareEventEntriesCount { get; }

        IDeviceValue<DeviceEventsSearchResult> SynchronizationEventsSearchResult { get; }
        IDeviceValue<uint> SynchronizationEventEntriesInUse { get; }
        IDeviceValue<uint> SynchronizationEventEntriesCount { get; }

        IDeviceValue<DeviceEventsSearchResult> ConfigurationEventsSearchResult { get; }
        IDeviceValue<uint> ConfigurationEventEntriesInUse { get; }
        IDeviceValue<uint> ConfigurationEventEntriesCount { get; }

        IDeviceValue<DeviceEventsSearchResult> DisconnectControlEventsSearchResult { get; }
        IDeviceValue<uint> DisconnectControlEventEntriesInUse { get; }
        IDeviceValue<uint> DisconnectControlEventEntriesCount { get; }

        IDeviceValue<DeviceEventsSearchResult> PowerQualityEventsSearchResult { get; }
        IDeviceValue<uint> PowerQualityEventEntriesInUse { get; }
        IDeviceValue<uint> PowerQualityEventEntriesCount { get; }

        IDeviceValue<DeviceEventsSearchResult> FinishedPowerQualityEventsSearchResult { get; }
        IDeviceValue<uint> FinishedPowerEventQualityEntriesInUse { get; }
        IDeviceValue<uint> FinishedPowerEventQualityEntriesCount { get; }

        IDeviceValue<DeviceEventsSearchResult> FraudDetectionEventsSearchResult { get; }
        IDeviceValue<uint> FraudDetectionEventEntriesInUse { get; }
        IDeviceValue<uint> FraudDetectionEventEntriesCount { get; }

        IDeviceValue<DeviceEventsSearchResult> DemandManagementEventsSearchResult { get; }
        IDeviceValue<uint> DemandManagementEventEntriesInUse { get; }
        IDeviceValue<uint> DemandManagementEventEntriesCount { get; }

        IDeviceValue<DeviceEventsSearchResult> CommonEventsSearchResult { get; }
        IDeviceValue<uint> CommonEventEntriesInUse { get; }
        IDeviceValue<uint> CommonEventEntriesCount { get; }

        IDeviceValue<uint?> TraceLoadProfilePeriod { get; }

        IDeviceValue<uint?> LoadProfileObjectCount { get; }

        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnClosedValve { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnClosedValve { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnClosedValve { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnClosedValve { get; }
        IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnClosedValve { get; }

        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnOpenedAndClosedValve { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnOpenedAndClosedValve { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnOpenedAndClosedValve { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnOpenedAndClosedValve { get; }
        IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnOpenedAndClosedValve { get; }

        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnOrphanState { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnOrphanState { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnOrphanState { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnOrphanState { get; }
        IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnOrphanState { get; }

        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnBillingState { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnBillingState { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnBillingState { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnBillingState { get; }
        IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnBillingState { get; }

        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnScheduler1 { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnScheduler1 { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnScheduler1 { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnScheduler1 { get; }
        IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnScheduler1 { get; }

        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnScheduler2 { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnScheduler2 { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnScheduler2 { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnScheduler2 { get; }
        IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnScheduler2 { get; }

        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnScheduler3 { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnScheduler3 { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnScheduler3 { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnScheduler3 { get; }
        IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnScheduler3 { get; }

        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnScheduler4 { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnScheduler4 { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnScheduler4 { get; }
        IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnScheduler4 { get; }
        IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnScheduler4 { get; }

        IDeviceValue<uint> NumberOfActivations { get; }
        IDeviceValue<uint> TotalTimeOfActivity { get; }
        IDeviceValue<uint> NumberOfNetworkRegistrations { get; }
        IDeviceValue<uint> TotalTimeSpentInNetworkRegistration { get; }
        IDeviceValue<uint> NumberOfSentBytes { get; }
        IDeviceValue<uint> NumberOfReceivedBytes { get; }
        IDeviceValue<uint> NumberOfReceivedFirmwarePacket { get; }
        IDeviceValue<uint> TotalTimeSpentInPaging { get; }
        IDeviceValue<uint> TotalTimeSpentInDeepSleep { get; }
        IDeviceValue<uint> GsmStatusComTestDetailResult { get; }

        IDeviceValue<UniTSPP4NetworkStatusModeFlags> PP4NetworkStatus { get; }

        IDeviceValue<int?> LteEcl { get; }
        IDeviceValue<LTEQualityOfService> LteQualityOfService { get; }

        IDeviceValue<ushort?> SacCommunicationTestWithCommunicationParameterManualDelay { get; }
        IDeviceValue<byte?> SacCommunicationTestWithCommunicationParameterManualPushIndex { get; }

        IDeviceValue<LogChannelsConfig> LogChannelsConfig { get; }
        IDeviceValue<int?> LogPeriod { get; }
        IDeviceValue<int?> LogChannelsCount { get; }

        IDeviceLocalDateTime RemoteCommunicationActivationDate { get; }

        WaterDeviceValues Water { get; }

        IDeviceValue<PPCommunicationStatus> PPNetworkStatus { get; }
        IDeviceValue<PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte> PPNetworkStatusForUniTSFiorentiniSSMIcon250Lte { get; }

        IDeviceValue<ushort> ProverPulsesNumber { get; }
        IDeviceValue<ushort> ProverPulseDuration { get; }
    }
}