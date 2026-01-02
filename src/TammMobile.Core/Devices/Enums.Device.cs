using DBEnum;
using System.Runtime.Serialization;

namespace TammMobile.Core.Devices
{
    public enum IdentifyReason
    {
        Detect,
        Refresh,
        Write
    }

    [System.Flags]
    public enum ClockStatuses
    {
        Invalid = 1,
        Doubtful = 2,
        DifferentClockBase = 4,
        InvalidClockStatus = 8,
        DaylightSavingActive = 128, // 0x80
        NotSpecified = 255, // 0xFF
    }

    public enum DeviceMeasureValidity
    {
        [DBValue("O")]
        Valid,
        [DBValue("I")]
        Invalid,
        [DBValue("R")]
        OutOfRange,
        [DBValue("N")]
        Null,
        [DBValue("S")]
        SkipSavingForBug,
        [DBValue("U")]
        Outage,
    }

    public enum DeviceDataKind
    {
        Totalizer,
        Trace,
        Event,
        Statistics,
    }

    public enum DeviceMeasureSamplingKind
    {
        [DBValue("I")]
        Instantaneous,
        [DBValue("B")]
        BillingPeriod,
        [DBValue("D")]
        Daily,
        [DBValue("H")]
        Hourly,
        [DBValue("Q")]
        QuarterHourly,
    }

    public enum DeviceMeasureRepresentation
    {
        [DBValue("I")]
        Index,
        [DBValue("D")]
        Delta,
        [DBValue("X")]
        Max,
        [DBValue("N")]
        Min,
        [DBValue("A")]
        Average,
    }

    public enum DeviceMeasureTariff
    {
        [DBValue("A")]
        All,
        [DBValue("1")]
        T1,
        [DBValue("2")]
        T2,
        [DBValue("3")]
        T3,
        [DBValue("4")]
        T4,
        [DBValue("5")]
        T5,
        [DBValue("6")]
        T6,
    }

    public enum ReadingPeriod
    {
        Current,
        Previous
    }

    public enum DeviceMeasureKind
    {
        [DBValue("MeasuredVolume")]
        MeasuredVolume,
        [DBValue("MeasuredVolumeInError")]
        MeasuredVolumeInError,
        [DBValue("CompensatedVolume")]
        CompensatedVolume,
        [DBValue("CompensatedVolumeInError")]
        CompensatedVolumeInError,
        [DBValue("Pressure")]
        Pressure,
        [DBValue("Temperature")]
        Temperature,
        [DBValue("EnvironmentTemperature")]
        EnvironmentTemperature,
        [DBValue("ImportedActiveEnergy")]
        ImportedActiveEnergy,
        [DBValue("ExportedActiveEnergy")]
        ExportedActiveEnergy,
        [DBValue("ImportedReactiveInductiveEnergy")]
        ImportedReactiveInductiveEnergy,
        [DBValue("ImportedReactiveCapacitiveEnergy")]
        ImportedReactiveCapacitiveEnergy,
        [DBValue("ExportedReactiveInductiveEnergy")]
        ExportedReactiveInductiveEnergy,
        [DBValue("ExportedReactiveCapacitiveEnergy")]
        ExportedReactiveCapacitiveEnergy,
        [DBValue("ImportedActivePower")]
        ImportedActivePower,
        [DBValue("ExportedActivePower")]
        ExportedActivePower,
        [DBValue("ImportedReactiveInductivePower")]
        ImportedReactiveInductivePower,
        [DBValue("ExportedReactiveInductivePower")]
        ExportedReactiveInductivePower,
        [DBValue("ImportedReactiveCapacitivePower")]
        ImportedReactiveCapacitivePower,
        [DBValue("ExportedReactiveCapacitivePower")]
        ExportedReactiveCapacitivePower,
        [DBValue("CompensatedFlow")]
        CompensatedFlow,
        [DBValue("MeasuredFlow")]
        MeasuredFlow,
        [DBValue("BackflowMeasuredVolume")]
        BackflowMeasuredVolume,
        [DBValue("NightlyConsumption")]
        NightlyConsumption,
        [DBValue("NightlyMeasuredVolume")]
        NightlyMeasuredVolume,
    }

    public enum DeviceElectricSupplyKind
    {
        [EnumMember(Value = "U")]
        Unidirectional,
        [EnumMember(Value = "B")]
        Bidirectional
    }

    public enum DeviceMeasurementSystem
    {
        International,
        Imperial
    }

    public enum DeviceEventAdditionalInfoKind
    {
        [DBValue("001")]
        CurrentlyApparentPowerThreshold,
        [DBValue("002")]
        PreviousValveOutputState,
        [DBValue("003")]
        PreviousValveControlState,
        [DBValue("004")]
        CurrentValveOutputState,
        [DBValue("005")]
        CurrentValveControlState,
        [DBValue("006")]
        CurrentlyActivePowerThreshold,
        [DBValue("007")]
        StartTimestamp,
        [DBValue("008")]
        MetrologicalFirmwareVersion,
        [DBValue("009")]
        NonMetrologicalFirmwareVersion,
        [DBValue("010")]
        FormerClock,
        [DBValue("011")]
        NewClock,
        [DBValue("998")]
        GenericInfo1,
        [DBValue("999")]
        GenericInfo2
    }

    public enum ChannelLogPhase
    {
        [DBValue("A")]
        All,
        [DBValue("L1")]
        L1,
        [DBValue("L2")]
        L2,
        [DBValue("L3")]
        L3
    }

    public enum ChannelLogValueType
    {
        [DBValue("NA")]
        NA,
        [DBValue("Average")]
        Average,
        [DBValue("Max")]
        Max,
        [DBValue("Min")]
        Min,
        [DBValue("Instant")]
        Instant
    }

    public enum PPCommunicationStatus
    {
        Undefined = 0x0,
        ErrorOfAccessCommunicationModule = 0x1,
        ErrorCommunicationModuleConfiguration = 0x2,
        InsufficientField = 0x3,
        CallSuccessful = 0x4,
        NoNetworkConnection = 0x5,
        NoConnectionWithClient = 0x6,
        CallUnsuccessful = 0x7,
        ConfigurationError = 0x8,
        SIMNotPresent = 0x9,
        WrongSIMPIN = 0xA,
        WrongCCID = 0xB,
        CallInProgress = 0xC,
        NoModemRegistrationResponse = 0xD,
        ModemStartUp = 0xE,
        Nd1 = 0xF,
        Nd2 = 0x10,
        Nd3 = 0x11,
        Nd4 = 0x12,
        Nd5 = 0x13,
        Nd6 = 0x14,
        FramePushTransmission = 0x15,
        NBIoTNetworkAttached = 0x16,
        TransmissionSessionCompletedAndPSMActive = 0x17,
        TransmissionSessionCompletedAndPSMInactive = 0x18,
        CommunicationAttemptDenied = 0x19,
        TransmissionSessionCompletedAndPDPContextLoss = 0x1A,
    }

    public enum PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte
    {
        ModemStartup = 0x0,
        ModemNotResponding = 0x10,
        ModemErrorResponse = 0x20,
        SocketOperationalError = 0x50,
        PushFailed = 0x60,
        SimNotPresent = 0x90,
        IccdError = 0xB0,
        PushSuccesWithPsmOK = 0xD0,
        PushSuccesWithPsmKO = 0xD1,
        Undefined = 0xFF
    }
}