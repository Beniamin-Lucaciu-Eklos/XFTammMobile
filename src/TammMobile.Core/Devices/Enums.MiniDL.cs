using DBEnum;
using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Core.Devices
{
    public enum MiniDLLogParametersValue
    {
        [DBTags("Unit", "Analogue", "Counter")]
        Undefined = 0,
        [DBTags("Unit", "Analogue")]
        G1 = 1,
        [DBTags("Unit", "Analogue")]
        G2 = 2,
        [DBTags("Unit", "Counter")]
        Vm = 3,
        [DBTags("Unit", "Counter")]
        Vb = 4,
        [DBTags("Unit", "Counter")]
        Vme = 5,
        [DBTags("Unit")]
        TFSmaxG1 = 6,
        [DBTags("Unit")]
        TFSminG1 = 7,
        [DBTags("Unit")]
        TFSmaxG2 = 8,
        [DBTags("Unit")]
        TFSminG2 = 9,
        [DBTags("Unit")]
        Diagn = 10
    }

    public enum MiniDLLoggingType
    {
        MeanValue = 1,
        Statistical = 2,
    }

    public enum MiniDLLoggingStrategy
    {
        Circular = 1,
        StopWhenFull = 2,
    }

    public enum MiniDLAlarmOrEventKind
    {
        [DBValue("0")]
        Analogue = 0,
        [DBValue("1")]
        Counter = 1,
        [DBValue("2")]
        Digital = 2,
        [DBValue("3")]
        ConfigurationChange = 3,
        [DBValue("4")]
        StartEndCalibration = 4,
        [DBValue("5")]
        NormalOperatingStatusON = 5,
        [DBValue("6")]
        RTCError = 6,
        [DBValue("7")]
        CommunicationEvent = 7,
        [DBValue("8")]
        HWReset = 8,
        [DBValue("9")]
        AnalogueError = 9,
        [DBValue("10")]
        LowBattery = 10,
        [DBValue("11")]
        GeneralAlarm = 11,
        [DBValue("12")]
        EvtRegErase = 12,
        [DBValue("13")]
        SetDateTime = 13,
        [DBValue("14")]
        ConfigurationDataModified = 14,
        [DBValue("15")]
        MaintenanceStatus = 15,
        [DBValue("16")]
        NewFWReceived = 16,
        [DBValue("17")]
        NewFWActivated = 17,
        [DBValue("18")]
        PowerOff = 18,
        [DBValue("19")]
        ProgKeyActivation = 19,
        [DBValue("20")]
        Reset = 20,
        [DBValue("21")]
        BatterySubstitution = 21,
        [DBValue("22")]
        WarmRestart = 22,
        [DBValue("23")]
        ColdRestart = 23,
        [DBValue("24")]
        OperatorIntervention = 24
    }

    [Flags]
    public enum MiniDLAlarmOrEventAnalogInputValues
    {
        FliFaultThresholdLow = 0x0,
        BbAlarmThresholdLowLow = 0x1,
        BAlarmThresholdLow = 0x2,
        AAlarmThresholdHigh = 0x4,
        AAAlarmThresholdHighHigh = 0x8,
        FlsFaultThresholdHigh = 0x10,
        ExcMaximumExcursionThreshold = 0x20
    }

    public enum MiniDLStartEndCalibrationOperation
    {
        Save = 0,
        Abandon = 1
    }

    public enum MiniDLBatteryType
    {
        Evcd = 0,
        Modem = 1,
    }

    public enum MiniDLCommunicationEvent
    {
        SwitchOnFailure = 0,
        SimMissingOrNotWorking = 1,
        SimCCIDNotApproved = 2,
        PinMissing = 3,
        PinWrong = 4,
        PukRequired = 5,
        RegistrationFailed = 6,
        GsmNetworkSignalLow = 7,
        OutgoingCallsTerminatedWithoutEOC = 8,
        SmsDispatchError = 9
    }

    public enum MiniDLConfigurationDataChangeEvent
    {
        ZFormula = 0,
        TS = 1,
        PS = 2,
        THS = 3,
        N2 = 4,
        CO2 = 5,
        H2 = 6,
        CO = 7,
        RhosP = 8,
        HV = 9,
        TD = 10,
        PD = 11,
        TH = 12,
        TGR = 13,
        PGR = 14,
        GRGR = 15,
        ZsP = 16,
        PDFLT = 17,
        TDFLT = 18
    }

    public enum MiniDLResetHistoricalDataEvent
    {
        LogID1,
        LogID2,
        LogID3
    }

    public enum MiniDLBatteryChangeEvent
    {
        Cpu = 0,
        Modem1Battery = 1,
        Modem2Batteries = 2
    }

    public enum EMiniDLRetryStrategy
    {
        [DBValue("0")]
        Sequential = 0,
        [DBValue("1")]
        Alternate = 1,
    }

    public enum MiniDLAlarmType
    {
        [DBValue("0")]
        Disable = 0,
        [DBValue("1")]
        Event = 1,
        [DBValue("2")]
        Event_Alarm = 2,
    }

    public enum MiniDLDigitalInputAlarmType
    {
        Disable,
        Event,
        Alarm,
        AlarmEvent,
    }

    public enum MiniDLAddressType
    {
        [DBValue("0")]
        Disable = 0,
        [DBValue("2")]
        TCP = 2,
        [DBValue("3")]
        SMS = 3,
    }

    public enum MiniDLImageCPU
    {
        L,
        H
    }

    public enum MiniDLDigitalOutputPrescaler
    {
        Prescaler0001 = 0,
        Prescaler001 = 1,
        Prescaler01 = 2,
        Prescaler1 = 3,
        Prescaler10 = 4,
        Prescaler100 = 5,
        Prescaler1000 = 6,
    }

    public enum MiniDLDigitalOutputMode
    {
        PulseRepetition = 0,
        RemoteCommand = 1,
        Diagnostics = 2,
    }

    public enum MiniDLDigitalOutputVolumeIdentifier
    {
        NotConfigured = 0,
        Vm = 1,
        Vb = 2,
    }

    public enum MiniDLDigitalOutputCommandState
    {
        Open = 0,
        Closed = 1,
    }

    public enum MiniDLCompressibilityFormula
    {
        ISO122133 = 1,
    }

    public enum MiniDLSensor
    {
        Sensor1 = 1,
        Sensor2 = 2,
    }
}