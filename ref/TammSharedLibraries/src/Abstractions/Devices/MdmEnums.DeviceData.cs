using DBEnum;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.Abstractions.Devices
{
    public enum MdmDeviceRawDataKind
    {
        Custom = 0,
        SupplyPointCode = 1,
        EndOfDay = 2,
        GprsApn = 3,
        PhoneNumber = 4,
        PrimayHesReference = 5,
        SecondaryHesReference = 6,
        FirmwareVersion = 7,
        AutomaticWakeUp = 8,
        RadioSignalStrength = 9,
        RadioChannel = 10,
        PushSetup = 11,
        GasParameters = 12,
        ModemConfiguration = 13,
        ValveConfiguration = 14,
        BatteryStatus = 15,
        Diagnostics = 16,
        FirmwareUpdateStatus = 17,
        ClockMisalignment = 18,
        InstallationStatus = 19,
        ReachabilityStatus = 20,
        ValveState = 21,
        TariffConfiguration = 22,
    }

    public enum MdmDeviceDataStorageKind
    {
        [DBValue("H")]
        History,
        [DBValue("C")]
        Changes
    }

    public enum MdmDeviceDataCategory
    {
        [DBValue("C")]
        DeviceConfiguration,
        [DBValue("M")]
        MeasureConfiguration,
        [DBValue("D")]
        DeviceDiagnostics,
        [DBValue("S")]
        MeasureDiagnostics,
        [DBValue("I")]
        DeviceInfo,
        [DBValue("T")]
        CommunicationInfo,
        [DBValue("X")]
        OtherInfo,
    }


    public enum MdmDeviceDataReachabilityStatus
    {
        [DBValue("REAC")]
        Reacheable,

        [DBValue("UNREAC")]
        Unreacheable,
    }

    public enum MdmDeviceDataInstallationStatus
    {
        [DBValue("INST")]
        Installed,

        [DBValue("REM")]
        Removed,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmDataSourceKind
    {
        [DBValue("A")]
        Assumed,

        [DBValue("R")]
        Read,
    }
}