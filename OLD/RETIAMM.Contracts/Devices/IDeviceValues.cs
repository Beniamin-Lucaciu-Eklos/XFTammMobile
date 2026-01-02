using TammMobile.Contracts.Devices.Readings;
using TammMobile.Contracts.Devices.Readings.Billing;
using TammMobile.Contracts.Devices.Readings.Enrolling;
using TammMobile.Contracts.Devices.Readings.Events;
using TammMobile.Contracts.Devices.Readings.Trace;
using TammMobile.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public interface IDeviceValues : IDeviceIdentity, IEnumerable<IDeviceValue>, IClearable
    {
        IDeviceValue<T> AddDeviceValue<T>(string propertyName);

        IDeviceValue this[string propertyName] { get; }

        IDeviceValue<string> AssociatedMeterSerialNumber { get; }

        IDeviceValue<string> DeviceClass { get; }

        IDeviceValue<string> Disco { get; }

        IDeviceValue<DeviceAssociationType> FirmwareUpdateModality { get; }
        IDeviceValue<List<PreProtectedInfo>> FirmwareInitiatePreProtectedMessages { get; }
        IDeviceValue<string> FirmwareImagePathFileName { get; }
        IDeviceValue<byte[]> FirmwareImageKDL { get; }
        IDeviceValue<byte[]> FirmwareImageHashTag { get; }
        IDeviceValue<byte[]> FirmwareKeyC { get; }
        IDeviceValue<FirmwareOperations> FirmwareOperation { get; }
        IDeviceValue<MiniDLFirmwareImageInfo> FirmwareHImageInfo { get; }
        IDeviceValue<MiniDLFirmwareImageInfo> FirmwareLImageInfo { get; }

        IDeviceValue<DeviceStatus> Status { get; }
        IDeviceValue<CurrentDiagnosticsFlags> CurrentDiagnostics { get; }
        IDeviceValue<CurrentDiagnosticsFlags> ModemCurrentDiagnostics { get; }

        IDeviceLocalTime LocalTime { get; }
        IDeviceValue<bool> DaylightSavingsEnabled { get; }
        IDeviceValue<KnownTimeZoneValues?> TimeZone { get; }

        IDeviceValue<TimeSpan?> StartOfConventionalGasDay { get; }

        IDeviceValue<bool> SACCommunicationEnabled { get; }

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
        IDeviceValue<string> PLMN { get; }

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
        IDeviceValue<string> ICCID { get; }
        IDeviceValue<string> ICCID2 { get; }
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

        IDeviceValue<PhysicalChannels?> RFChannel { get; }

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

        IDeviceValue<double> VE { get; }
        IDeviceValue<double> VME { get; }
        IDeviceValue<double> QB { get; }
        IDeviceValue<double> QM { get; }
        IDeviceValue<double> VM { get; }
        IDeviceValue<double> VB { get; }
        IDeviceValue<double> AverageHourConvertedFlow { get; }
        IDeviceValue<double> AverageHourNotConvertedFlow { get; }
        IDeviceValue<double> AverageHourPressure { get; }
        IDeviceValue<double> AverageHourTemp { get; }
        IDeviceValue<double> CurrentPressure { get; }
        IDeviceValue<double> CurrentTemp { get; }

        IDeviceValue<bool> ValveOutputState { get; }
        IDeviceValue<ValveControlStateValues?> ValveControlState { get; }

        IDeviceValue<bool> ValveClosedDueToCommunicationAbsenceForFewDays { get; }
        IDeviceValue<bool> ValveClosedDueToFewTamperingAttempts { get; }
        IDeviceValue<bool> ValveClosedDueToBatteryLevelBelowDefinedValue { get; }
        IDeviceValue<bool> ValveClosedDueToUnauthorizedBatteryChange { get; }
        IDeviceValue<bool> ValveClosedDueToBatteryChangeTimeExceededMaximumLimit { get; }
        IDeviceValue<bool> ValveClosedDueToMeasuringSystemFault { get; }
        IDeviceValue<bool> ValveClosedDueToRemoteOrLocalCommand { get; }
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
        IDeviceValue<ushort> ValveEnablePin { get; }
        IDeviceValue<bool> ValveMandatoryTestOnLossInOpening { get; }

        IDeviceValue<ushort?> LeakageTestDuration { get; }
        IDeviceValue<ushort?> LeakageGasFlow { get; }

        IDeviceValue<List<DailyLoadProfileCaptureObjects>> DailyLoadProfileCaptureObjects { get; }
        IDeviceValue<uint> DailyLoadProfileCount { get; }

        IDeviceValue<List<MetrologicalEventLogBookCaptureObjects>> MetrologicalEventLogBookCaptureObjects { get; }
        IDeviceValue<uint> MetrologicalEventLogBookEntriesInUse { get; }
        IDeviceValue<uint> MetrologicalEventLogBookEntriesCount { get; }

        IDeviceValue<List<EventLogBookCaptureObjects>> EventLogBookCaptureObjects { get; }
        IDeviceValue<uint> EventLogBookEntriesInUse { get; }
        IDeviceValue<uint> EventLogBookEntriesCount { get; }

        IDeviceValue<List<EnrollingCaptureObjects>> NotEnrolledDetectedListCaptureObjects { get; }
        IDeviceValue<uint> NotEnrolledDetectedListEntriesInUse { get; }
        IDeviceValue<uint> NotEnrolledDetectedListEntriesCount { get; }

        IDeviceValue<List<EnrollingCaptureObjects>> EnrolledDetectedListCaptureObjects { get; }
        IDeviceValue<uint> EnrolledDetectedListEntriesInUse { get; }
        IDeviceValue<uint> EnrolledDetectedListEntriesCount { get; }

        IDeviceValue<List<EnrollingCaptureObjects>> WhiteListCaptureObjects { get; }
        IDeviceValue<uint> WhiteListEntriesInUse { get; }
        IDeviceValue<uint> WhiteListEntriesCount { get; }

        IDeviceValue<List<EnrollingCaptureObjects>> BlackListCaptureObjects { get; }
        IDeviceValue<uint> BlackListEntriesInUse { get; }
        IDeviceValue<uint> BlackListEntriesCount { get; }

        IDeviceValue<DeviceReadingsSearchResult> TraceEnergySamples { get; }
        IDeviceValue<DeviceReadingsSearchResult> MonthlyEnergySamples { get; }
        IDeviceValue<DeviceReadingsSearchResult> DailyEnergySamples { get; }

        IDeviceValue<bool> IsDiagnosticsToBeReset { get; }
        IDeviceValue<bool> IsMetrologicalLogToBeReset { get; }
        IDeviceValue<bool> IsEventLogToBeReset { get; }
        IDeviceValue<bool> IsNotEnrolledListToBeReset { get; }
        IDeviceValue<bool> IsEnrolledListToBeReset { get; }
        IDeviceValue<bool> IsWhiteListToBeReset { get; }
        IDeviceValue<bool> IsBlackListToBeReset { get; }

        IDeviceValue<bool> IsDailyLoadProfileToBeDownloaded { get; }
        IDeviceValue<bool> IsMetrologicalLogToBeDownloaded { get; }
        IDeviceValue<bool> IsEventLogToBeDownloaded { get; }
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
        IDeviceValue<bool> IsTraceHourTempToBeDownloaded { get; }
        IDeviceValue<bool> IsTraceHourNonConvertedFlowToBeDownloaded { get; }
        IDeviceValue<bool> IsTraceHourConvertedFlowToBeDownloaded { get; }

        IDeviceValue<bool> IsStandardEventsToBeDownloaded { get; }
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
        IDeviceValue<bool> IsMonthlyLoadProfileToBeDownloaded { get; }
        IDeviceValue<bool> IsTraceLoadProfileToBeDownloaded { get; }

        IDeviceValue<DownloadedMeterTrace> TraceQmH { get; }
        IDeviceValue<DownloadedMeterTrace> TraceQbH { get; }
        IDeviceValue<DownloadedMeterTrace> TracePH { get; }
        IDeviceValue<DownloadedMeterTrace> TraceTH { get; }

        IDeviceValue<CtrDownloadedMeterEvents> CtrMetrologicalEvents { get; }

        IDeviceValue<List<DeviceOperationType>> CloningOperations { get; }
        IDeviceValue<CloneConfigurationMode> CloneConfigurationMode { get; }
        IDeviceValue<string> CloneFilePath { get; }

        IDeviceValue<DeviceIMSetupPermissions?> IMSetupPermissions { get; }

        IMiniDLDeviceValues MiniDL { get; }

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

        IDeviceValue<double> ActiveEnergyImport { get; }
        IDeviceValue<double> ActiveEnergyExport { get; }
        IDeviceValue<double> ReactiveEnergyQI { get; }
        IDeviceValue<double> ReactiveEnergyQII { get; }
        IDeviceValue<double> ReactiveEnergyQIII { get; }
        IDeviceValue<double> ReactiveEnergyQIV { get; }
        IDeviceValue<double> MaximumDemandActivePowerImport { get; }
        IDeviceValue<double> MaximumDemandActivePowerExport { get; }
        IDeviceValue<double> InstantaneousActivePowerImport { get; }
        IDeviceValue<double> InstantaneousActivePowerExport { get; }

        IDeviceValue<DeviceEventsSearchResult> StandardEventsSearchResult { get; }
        IDeviceValue<uint> StandardEventLogEntriesInUse { get; }
        IDeviceValue<uint> StandardEventLogEntriesCount { get; }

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

        IDeviceValue<DeviceEventsSearchCriteria> LastDeviceEventsSearchCriteria { get; }

        IDeviceValue<uint?> TraceLoadProfilePeriod { get; }
    }
}