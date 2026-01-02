using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    public enum CurrentDiagnosticsValue
    {
        //Stato
        Mode1,
        Mode2,
        CopyOfLeastSignificantBitOfUNITSDeviceStatus,
        UNITSDeviceStatusModified,
        DaylightSavingsActive,

        //Clock	
        ClockSynchronizationFailed,
        ClockSynchronizationOngoing,
        ClockSynchronizationNonRegulatoryRelevant,
        ClockSynchronizationRegulatoryRelevant,
        CCTimeSyncError,
        MisalignedClock,
        ModemClockSynchronizationFailed,
        CCMBTimeSyncError,

        //Log
        MetrologicalEventLogComplete,
        MetrologicalEventLogEqualOrMoreThan90Percent,
        EventLogComplete,
        EventLogEqualOrMoreThan90Percent,
        ParamLogFull,
        ParamLog90Percent,

        //Errori generici, guasti, allarmi generici
        MeasurementAlgorithmInError,
        GenericFailure,
        GenericFailureOrSevereSoftwareError,
        MemoryError,
        SensorBroken,
        ExternalMeasureConversionUnitFailure,
        RemoteCommunicationModuleFailure,
        DatabaseCorrupt,
        GeneralAlarm,
        Reset,
        ExternalMemoryError,
        StackError,
        NoConnectionWithConverter,
        ConverterAlarm,
        DigitalInput1Status,
        DigitalInput2Status,
        AlarmSensor1,
        AlarmSensor2,
        RTCError,
        AlarmLogged,
        ConversionError,
        DisconnectionPhysicalModule,
        DecryptionError,
        AuthenticationError,
        EncryptionKeysProgramming,
        EncryptionKeysApplication,
        DatabaseReset,

        //Misure
        OverOrReverseFlow,
        Overflow,
        ReverseFlow,
        FlowrateError,
        InverseFlux,
        MeasureOutOfPhysicalWorkingRange,
        GasConversionFactorBelowMinimum,
        GasFlowRateBelowMinimum,
        GasFlowRateAboveMaximum,
        GasPressureApplicationLimitAboveMaximum,
        GasPressureApplicationLimitBelowMinimum,
        GasTemperatureApplicationLimitAboveMaximum,
        GasTemperatureApplicationLimitBelowMinimum,
        PressureLow,
        PressureHigh,
        PressureLowWarning,
        PressureHighWarning,
        PressureSensor,
        PressureError,
        TemperatureLow,
        TemperatureLowWarning,
        TemperatureHigh,
        TemperatureHighWarning,
        TemperatureSensor,
        UnconvFlowLow,
        UnconvFlowHigh,
        ConvFlowLow,
        ConvFlowHigh,
        CFactorLow,
        CFactorHigh,
        TempOutOfRange,
        PressureOutOfRange,
        FlowOutOfRange,

        //Alimentazione e batterie
        BatteryLevelLessThan10Percent,
        BatteryLevelCritical,
        PowerMainPowerOutage,
        PowerModemBattery,
        PowerACMainsPowerFailureAboveLimitForMoreThan30Minutes,
        BatteryLife,
        ExternalPower,
        ExternalPower30Min,
        NoExternalPower,

        //Manomissioni
        TamperingDetected,
        IflagTampering,
        TamperBatteryCover,
        TamperMagnet,
        TamperMetrological,
        UnauthorizedBatteryRemoval,

        //Valvola	
        ValveError,
        ValveErrorClosing,
        ValveErrorOpening,
        AirInGasPipe,

        //Specifici comunicazione
        SocketOpeningError,
        SIMCardLock,
        IncorrectPIN,
        NetworkNotFound,
        Comm,
        MBComm,
        IncorrectRemoteIP,
        GSMGPRSRegistrationFailure,
        IncorrectRemotePort,
        NoRegistration,
        SIMCardError,
        MANUFMode,
        IncorrectPassword,
        AccessRightsSyncError,
        PasswordSyncError,
        CommBoardFailure,
        OtherNetworkFailures,
        NetworkNoConnection,
        CommunicationError,

        //Altro
        Sync,
        ValveCloseWithLeak,
        Leak,
        Burst,
        Reserved1,
        Reserved2,
        Reserved3,
        CRCParam,
        CRCIndex,
        CRCKernel,
        MetrolTask,
        TimeGreaterThan2h,
        LFCoherence,
        OnOff1,
        OnOff2,
        ConvConsoHigh,
        FCFWCRCError,
        FCParametersCRCError,
        BlinkaAuthenticationFailure,
        BlinkaError,
        BrownOutReset,
        SelfCheckWDT,
        CCMode,
        RecordInvalidated,
        TamperingOpenhousing,
        IceError,
        NoWaterError,
        BillingPeriodFinished,
        NewFirmwareUpgradeInitiated,
        AccessElectronicPart,
        UnauthorizedAccess,

        ALARM_CH1_DC,
        ALARM_CH2_DC,
        ALARM_CH3_DC,
        ALARM_CH4_DC,
        ALARM_CH1_AC,
        ALARM_CH2_AC,
        ALARM_CH3_AC,
        ALARM_CH4_AC,
        ALARM_CH_OFF,
        ALARM_CH_FREQ,
        ALARM_DIAGNOSTICS,
        ALARM_BATTERY,
        ALARM_EXT_POWERLINE,
        ALARM_PERMANENT_DATA,
        HARDWARE_FAILURE,
        ALARM_16,

        //SSM USA only
        EarthquakeEvent,

        AllErrors,

        // Aquo specific
        ValveClosed,
        NightConsumptionActivated,
        NightCheckAlarm,
        HourlyConsumption,
        ZeroConsumption,
        Eeprom,
        RadioComm,
        RadioTx,
        NFC,
        GP30,
        Unlocked,
        IeslabChange,
        Intersil,
        LeakSolved,
        BurstSolved,
        H2OTempError,
        LostLitersInMb,
        ClearEepromError,
    }

    public class CurrentDiagnosticsFlags : TrnEnumFlagsDictionary<CurrentDiagnosticsValue>
    {
        public bool NoIssues
        {
            get
            {
                foreach (var item in Flags)
                {
                    if (item.Value)
                        return false;
                }
                return true;
            }
        }

        public new CurrentDiagnosticsFlags Clone()
        {
            CurrentDiagnosticsFlags cloned = new CurrentDiagnosticsFlags();

            foreach (var item in Flags)
                cloned.SetFlag(item.Key, item.Value);

            return cloned;
        }
    }
}
