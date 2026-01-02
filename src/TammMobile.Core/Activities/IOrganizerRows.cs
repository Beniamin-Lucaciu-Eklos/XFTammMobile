using DBEnum;
using System;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Activities
{
    public interface IOrganizerRows : ITrnAcquireService<IOrganizerRows>
    {
        long IDT { set; get; }

        long KID { set; get; }

        string IDN { get; set; }

        DeviceActivityCode Code { set; get; }

        string ActivityCodeDescription { get; }

        IValueInfo<KnownTimeZoneValue?> TimeZone { get; }

        IValueInfo<AutoDSTValue?> AutoDst { get; }

        IValueInfo<TimeSpan?> StartOfConventionalGasDay { get; }

        IValueInfo<string> Apn { get; }
        IValueInfo<string> ApnPwd { get; }
        IValueInfo<string> ApnUsn { get; }
        string CESI { get; set; }
        DateTime? EDATE { get; set; }
        IValueInfo<uint?> PLMN { get; }

        IValueInfo<string> FileName { get; }
        IValueInfo<string> FirmwareHashTag { get; }
        IValueInfo<string> FirmwareKDL { get; }
        IValueInfo<string> KeyC { get; }
        string KPR { get; set; }
        IValueInfo<ushort?> LeakageGasFlow { get; }
        IValueInfo<ushort?> LeakageTestDuration { get; }
        string Note { get; set; }
        IValueInfo<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan { get; }
        IValueInfo<PhysicalChannel?> RFChannel { get; }

        IValueInfo<string> SimPin { get; }
        IValueInfo<string> Iccid { get; }
        IValueInfo<string> SimTelephoneNumber { get; }
        IValueInfo<bool?> IsSimOnChip { get; }

        IValueInfo<bool?> PM1RFMode { get; }
        IValueInfo<bool?> PM1IsAffiliated { get; }

        IValueInfo<string> PMInstMode { get; }

        string PREPR { get; set; }
        IValueInfo<bool?> SACCommunicationEnabled { get; }
        IValueInfo<string> SacIp { get; }
        IValueInfo<string> SacPort { get; }

        IValueInfo<RemoteClient> RemoteClient1 { get; }
        IValueInfo<RemoteClient> RemoteClient2 { get; }
        IValueInfo<RemoteClient> RemoteClient3 { get; }
        IValueInfo<RemoteClient> RemoteClient4 { get; }

        IValueInfo<bool?> ValveCannotBeClosedOnSpecialDays { get; }
        IValueInfo<string> ValveEnablePin { get; }
        IValueInfo<bool?> ValveMandatoryTestOnLossInOpening { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenCommAbsenceForAConfigurableTime { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenCriticalBatteryLevel { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenMeasuringSystemFault { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenTamperingAttemptsAboveThreshold { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenTooLongBatteryChange { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenUnauthorizedBatteryChange { get; }

        IValueInfo<bool?> ValveMustBeClosedWhenEnableLeakageTestAndFail { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenPressureIsOutOfRange { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenGasTemperatureIsOutOfRange { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenAirDetectedIntoGasPipe { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenEarthquakeIsDetected { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenBackflowEvent { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenBatteryLowEvent { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenOverflowEvent { get; }
        IValueInfo<bool?> ValveMustBeClosedWhenTamperingEvent { get; }

        //SSM Icon 250 LTE only
        IValueInfo<bool?> StartSensorErrorNotificationAlarm { get; }
        IValueInfo<bool?> StopSensorErrorNotificationAlarm { get; }
        IValueInfo<bool?> StartInverseFlowDetectedAlarm { get; }
        IValueInfo<bool?> StopInverseFlowDetectedAlarm { get; }
        IValueInfo<bool?> StartFlowrateOverflowDetectedAlarm { get; }
        IValueInfo<bool?> StopFlowrateOverflowDetectedAlarm { get; }
        IValueInfo<bool?> StartFlowrateOverloadDetectedAlarm { get; }
        IValueInfo<bool?> StopFlowrateOverloadDetectedAlarm { get; }
        IValueInfo<bool?> StartTamperingEventDetectedAlarm { get; }
        IValueInfo<bool?> StopTamperingEventDetectedAlarm { get; }
        IValueInfo<bool?> StartLowBatteryNotificationAlarm { get; }
        IValueInfo<bool?> StopLowBatteryNotificationAlarm { get; }
        IValueInfo<bool?> StartCriticalBatteryLevelNotificationAlarm { get; }
        IValueInfo<bool?> StopCriticalBatteryLevelNotificationAlarm { get; }
        IValueInfo<bool?> StartOutOfRangeTemperatureNotificationAlarm { get; }
        IValueInfo<bool?> StopOutOfRangeTemperatureNotificationAlarm { get; }
        IValueInfo<bool?> StartTemperatureReadNotificationAlarm { get; }
        IValueInfo<bool?> StopTemperatureReadNotificationAlarm { get; }
        IValueInfo<bool?> StartAirDetectionNotificationAlarm { get; }
        IValueInfo<bool?> StopAirDetectionNotificationAlarm { get; }
        IValueInfo<bool?> FirmwareIntegrityErrorNotificationAlarm { get; }
        IValueInfo<bool?> StartOutOfRangePressureNotificationAlarm { get; }
        IValueInfo<bool?> StopOutOfRangePressureNotificationAlarm { get; }
        IValueInfo<bool?> EarthquakeNotificationAlarm { get; }
        IValueInfo<bool?> ValveClosedAlarmNotificationAlarm { get; }
        IValueInfo<bool?> StartOutOfRangeIntermediatePressureNotificationAlarm { get; }
        IValueInfo<bool?> StopOutOfRangeIntermediatePressureNotificationAlarm { get; }
        IValueInfo<bool?> FirmwareResetNotificationAlarm { get; }

        IValueInfo<bool?> SetCommunicationBandCatMLte01 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte02 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte03 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte04 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte05 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte08 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte12 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte13 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte18 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte19 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte20 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte25 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte26 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte27 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte28 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte31 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte66 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte72 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte73 { get; }
        IValueInfo<bool?> SetCommunicationBandCatMLte85 { get; }

        IValueInfo<bool?> SetCommunicationBandNBIoTLte01 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte02 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte03 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte04 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte05 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte08 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte12 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte13 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte18 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte19 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte20 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte25 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte28 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte31 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte66 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte71 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte72 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte73 { get; }
        IValueInfo<bool?> SetCommunicationBandNBIoTLte85 { get; }

        IValueInfo<ushort?> ValveNumberOfDaysWithoutCommsThreshold { get; }
        bool? ValveOutputState { get; set; }
        IValueInfo<bool?> ValvePINNeededForOpening { get; }
        string VF { get; set; }
        IValueInfo<int?> WakeUpDuration { get; }
        IValueInfo<TimeSpan?> AwakeningTime1 { get; }
        IValueInfo<TimeSpan?> AwakeningTime2 { get; }
        IValueInfo<TimeSpan?> AwakeningTime3 { get; }
        IValueInfo<TimeSpan?> AwakeningTime4 { get; }
        IValueInfo<TimeSpan?> WakeUpRandomInterval { get; }

        DateTime? SDATE { set; get; }

        ActivityOutcome? EsitoID { get; set; }

        IValueInfo<TimeSpan?> PushFrequency1 { get; }
        IValueInfo<TimeSpan?> PushFrequency2 { get; }

        IValueInfo<NBIoTMode> NBIoTMode { get; }
        IValueInfo<PairingCommunicationModuleReading> CurrentPairingCommunicationModule { get; }
    }

    public enum ActivityOutcome
    {
        [DBValue("S")]
        Positive,
        [DBValue("N")]
        Negative,
    }

    public enum AutoDSTValue
    {
        [DBValue("0")]
        Manuale,
        [DBValue("1")]
        Automatica
    }
}