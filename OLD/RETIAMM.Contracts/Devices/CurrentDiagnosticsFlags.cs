using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBEnum;

namespace TammMobile.Contracts.Devices
{
    public enum CurrentDiagnosticsValues
    {
        //Stato
        Mode1,
        Mode2,
        CopyOfLeastSignificantBitOfUNITSDeviceStatus,
        DaylightSavingsActive,

        //Clock	
        ClockSynchronizationFailed,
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
        SevereSoftwareError,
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

        //Misure
        OverOrReverseFlow,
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
        PowerBatteryLevelBelow10Percent,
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

        //Valvola	
        ValveError,
        ValveErrorClosing,
        ValveErrorOpening,

        //Specifici comunicazione
        SocketOpeningError,
        SIMCardLock,
        IncorrectPIN,
        NetworkNotFound,
        Comm,
        IncorrectRemoteIP,
        GSMGPRSRegistrationFailure,
        IncorrectRemotePort,
        NoRegistration,
        OtherSIMCardError,
        MANUFMode,
        IncorrectPassword,
        AccessRightsSyncError,
        PasswordSyncError,
        CommBoardFailure,
        OtherNetworkFailures,
        NetworkNoConnection,
        CommunicationError,

        //Altro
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

        AllErrors,
     }

    public class CurrentDiagnosticsFlags : FlagsDictionary<CurrentDiagnosticsValues>
    {
        public bool NoIssues
        {
            get
            {
                foreach (var item in this)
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

            foreach (var item in this)
                cloned.SetFlag(item.Key, item.Value);

            return cloned;
        }
    }
}