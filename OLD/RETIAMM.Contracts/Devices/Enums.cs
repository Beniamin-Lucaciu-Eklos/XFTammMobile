using DBEnum;
using TammMobile.Contracts.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public enum PROFValues
    {
        [DBValue("9")]
        None,
        [DBValue("0")]
        Amministratore,
        [DBValue("1")]
        Manutentore,
    }

    public enum DeviceFieldWriteMode
    {
        None,
        Program,
        Exec,
        UploadFirmware
    }

    public enum ModelType
    {
        Unknown,
        GdM,
        Gateway,
        DataLogger,
    }

    public enum Calibro
    {
        [MaxFlow(0f)]
        Undefined = 0,
        [MaxFlow(2.5f)]
        G1_6 = 1,
        [MaxFlow(4.0f)]
        G2_5 = 2,
        [MaxFlow(6.0f)]
        G4 = 4,
        [MaxFlow(10.0f)]
        G6 = 6,
        [MaxFlow(16.0f)]
        G10 = 10,
        [MaxFlow(25.0f)]
        G16 = 16,
        [MaxFlow(40.0f)]
        G25 = 25,
        [MaxFlow(65.0f)]
        G40 = 40,
        [MaxFlow(100.0f)]
        G65 = 65,
        [MaxFlow(160.0f)]
        G100 = 100,
        [MaxFlow(250.0f)]
        G160 = 160,
        [MaxFlow(400.0f)]
        G250 = 250,
        [MaxFlow(650.0f)]
        G400 = 400,
        [MaxFlow(1000.0f)]
        G650 = 650,
        [MaxFlow(1600.0f)]
        G1000 = 1000,
        [MaxFlow(2500.0f)]
        G1600 = 1600,
        [MaxFlow(4000.0f)]
        G2500 = 2500,
        [MaxFlow(6500.0f)]
        G4000 = 4000,
        [MaxFlow(10000.0f)]
        G6500 = 6500
    }

    public enum CommunicationMode
    {
        Undefined,
        Clear,
        Ciphered,
    }

    public enum CommunicationProfile
    {
        Undefined,
        PP4,
        PM1,
        NBIoT,
    }

    public enum DeviceStatus
    {
        Normal,
        Maintenance,
        NotConfigured,
        InError
    }

    public enum PM1AffiliationModality
    {
        [DBValue("C")]
        ModoC,
        [DBValue("NC")]
        ModoNC
    }

    public enum ValveControlStateValues : byte
    {
        Disconnected = 0x0,
        Connected = 0x1,
        ReadyForReconnection = 0x2
    }

    [Flags]
    public enum PhysicalChannelInformationPlanFlags : ushort
    {
        None = 0x0,
        Channel_1a_2400Bps = 0x1,
        Channel_1b_2400Bps = 0x2,
        Channel_2a_2400Bps = 0x4,
        Channel_2b_2400Bps = 0x8,
        Channel_3a_2400Bps = 0x10,
        Channel_3b_2400Bps = 0x20,
        Channel_1a_4800Bps = 0x40,
        Channel_1b_4800Bps = 0x80,
        Channel_2a_4800Bps = 0x100,
        Channel_2b_4800Bps = 0x200,
        Channel_3a_4800Bps = 0x400,
        Channel_3b_4800Bps = 0x800,
        Channel_Page1 = 0x1000,
        Channel_Page2 = 0x2000,
        Channel_Page3 = 0x4000,
        Channel_Page4 = 0x8000,
    }

    public enum PhysicalChannels
    {
        [DBValue("1a")]
        Channel_1a,
        [DBValue("1b")]
        Channel_1b,
        [DBValue("2a")]
        Channel_2a,
        [DBValue("2b")]
        Channel_2b,
        [DBValue("3a")]
        Channel_3a,
        [DBValue("3b")]
        Channel_3b,
    }

    public enum PhysicalChannelBaudRates
    {
        Disabled = 0,
        BaudRate2400 = 1,
        BaudRate4800 = 2,
        BaudRate2400Or4800 = 3,
    }

    public enum FirmwareOperations
    {
        FullUpgrade,
        RecoverLastUpgrade
    }

    public enum FirmwareTransferStatus
    {
        Unknown,
        TransferStatusTransferNotInitiated,
        TransferStatusTransferInitiatedAndAllBlockSent,
        TransferStatusVerificationStarted,
        TransferStatusVerificationSuccessful,
        TransferStatusVerificationFailed,
        TransferStatusActivationStarted,
        TransferStatusActivationSuccessful,
        TransferStatusActivationFailed,
    }

    public enum LogValueType
    {
        None,
        Float,
        Int,
        DateTime,
        Diagnostics
    }

    public enum CommunicationTypes
    {
        [DBValue("None")]
        None,
        [DBValue("T")]
        GPRS,
        [DBValue("G")]
        GSM
    }

    public enum NetworkCommunicationProtocols
    {
        TCP,
        UDP,
    }

    public enum GsmStatus
    {
        Undefined,
        ErrorOfAccessCommunicationModule,
        ErrorCommunicationModuleConfiguration,
        InsufficientField,
        CallSuccessful,
        NoNetworkConnection,
        NoConnectionWithClient,
        CallUnsuccessful,
        ConfigurationError,
        SIMNotPresent,
        WrongSIMPIN,
        WrongCCID,
        CallInProgress
    }

    public enum ModemNetworkStatus
    {
        NoModemDetected,
        InitialSetup,
        WaitingForGSMNetwork,
        WaitingForGPRSNetwork,
        GPRSSetup,
        AttachingToGPRSNetwork,
        InitializingTCPServerListeningPort,
        SetupCompleted,
        WaitingForIncomingConnections,
    }

    public enum ModemStatus
    {
        On,
        Off,
    }

    public enum Batteries
    {
        First,
        Second,
        M1,
        M2,
        M3,
        M4
    }

    public enum BatteryTypes
    {
        [DBValue("1")]
        Single,
        [DBValue("2")]
        Double,
    }

    public enum ImageTransferMode
    {
        [DBValue("C")]
        Full,
        [DBValue("R")]
        Remaining
    }

    public enum DLMSDeviceClient
    {
        [DBValue("IM")]
        InstallerMaintainer,
        [DBValue("MG")]
        Management,
    }

    public enum AlarmStatus
    {
        RiseOnly,
        Rise,
        Return
    }

    public enum CloneConfigurationMode
    {
        [DBValue("I")]
        Import,
        [DBValue("E")]
        Export
    }

    [Flags]
    public enum DeviceIMSetupPermissions : ushort
    {
        [DBValue("SetAndActionsAllowed")]
        SetAndActionsAllowed = 0x1,
        [DBValue("MetrologicalEventLogResetAllowed")]
        MetrologicalEventLogResetAllowed = 0x2,
        [DBValue("MetrologicaParametersChangeAllowed")]
        MetrologicaParametersChangeAllowed = 0x4,
        [DBValue("ValveManagementAllowed")]
        ValveManagementAllowed = 0x8,
        [DBValue("BatteryAuthorizationChangeInIMAllowed")]
        BatteryAuthorizationChangeInIMAllowed = 0x10,
        [DBValue("TimeSynchronizationAllowed")]
        TimeSynchronizationAllowed = 0x20,
        [DBValue("DatabaseResetAllowed")]
        DatabaseResetAllowed = 0x40,
        [DBValue("PM1SetAndActionsAllowed")]
        PM1SetAndActionsAllowed = 0x80
    }

    public enum NetStatus
    {
        [DBValue("Connecting")]
        Connecting,
        [DBValue("Connected")]
        Connected,
        [DBValue("Disconnected")]
        Disconnected
    }

    public enum RequestStatusValues
    {
        [DBValue("N")]
        OEStatusNew,
        [DBValue("L")]
        OEStatusProcessing,
        [DBValue("E")]
        OEStatusCompleted,
        [DBValue("S")]
        OEStatusToSend,
        [DBValue("I")]
        OEStatusSent,
        [DBValue("M")]
        OEStatusModifiedAfterCompleted,
        [DBValue("R")]
        OEStatusAbandoned,
        [DBValue("A")]
        OEStatusA,
        [DBValue("H")]
        OEStatusH
    }

    public enum DataReadingsTypes
    {
        [DBValue("DLP")]
        DailyLoadProfile,
        [DBValue("EDLM")]
        EnrollingDetectedListModel,
        [DBValue("CME")]
        CtrMetrologicalEvent,
        [DBValue("EVL")]
        EventLog,
        [DBValue("MEL")]
        MetrologicalEventLog,
        [DBValue("MTR")]
        MeterTrace,
    }

    public enum TraceLoadProfilePeriod
    {
        Period300 = 300,
        Period600 = 600,
        Period900 = 900,
        Period1200 = 1200,
        Period1800 = 1800,
        Period3600 = 3600
    }
}