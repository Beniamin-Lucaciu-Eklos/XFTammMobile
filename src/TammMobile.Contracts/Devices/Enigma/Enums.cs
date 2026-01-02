using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Enigma
{
    public enum EnigmaPostCardReasonValue
    {
        PrimoAvvio,
        RiavvioDopoInterruzione,
        ChiusuraTemporanea,
        ChiusuraDefinitiva,
        MRIReset,
        MRISostituzione,
        Altro,
        None,
    }

    public enum EnigmaNetworkCouplingStrategy
    {
        AutomaticAttachmentToNetwork = 0x00,
        ForcedCouplingFirstOperator = 0x01,
        ForcedCouplingSecondOperator = 0x02,
        ForcedCouplingThirdOperator = 0x03,
        ForcedCouplingFourthOperator = 0x04,
        CyclicallyAttemptBetweenAllFourOperators = 0x05
    }

    public enum EnigmaDeviceWorkingModeValue
    {
        Normal = 0x0,
        Realtime = 0x1
    }

    public enum EnigmaPowerSupplyModeValue
    {
        Battery = 0x0,
        ExternalPowerSupply = 0x1
    }

    public enum ReadChannelConfigurationType
    {
        None,
        ExistsAndDifferent,
        ExistsAndSame,
    }

    public enum ReadConfigurationMode
    {
        OffPresent,
        NotPresent,
    }

    public enum ReadConfigurationCalibrationModeValue
    {
        TRACKSValuesGainAndOffsetSign,
        FloatValuesGainAndOffset,
        NotCalibrated = 0xFF,
    }

    public enum DroneKompactActiveAlarmsValue
    {
        Disabled,
        WithoutActiveSMSToSend,
        WithActiveSMSToBeSent,
    }

    public enum EnigmaRefreshInterval
    {
        OneSecond,
        TenSeconds,
        ThirtySeconds,
        SixtySeconds,
    }

    public enum EnigmaChannelEnableStatus
    {
        Disabled,
        Enabled,
    }

    public enum EnigmaChannelsConfiguration
    {
        Channel1Configuration = 0x63,
        Channel2Configuration = 0x64,
        Channel3Configuration = 0x65,
        Channel4Configuration = 0x66,
        Channel5Configuration = 0x67,
        Channel6Configuration = 0x68,
        Channel7Configuration = 0x69,
        Channel8Configuration = 0x6A,
        Channel9Configuration = 0x6B,
        Channel10Configuration = 0x6C,
        Channel11Configuration = 0x6D,
        Channel12Configuration = 0x6E,
    }

    public enum EnigmaModemStatus
    {
        Off = 0x0,
        On = 0x1,
        Blocked = 0x2
    }

    public enum EnigmaModemConfigurationStatus
    {
        Off = 0x0,
        On = 0x1,
        Configured = 0x2,
        Registered = 0x3,
        GPRSConnected = 0x4,
        GSMConnected = 0x5
    }

    public enum FirmwareUploadStatus
    {
        UploadInactive,
        UploadInProgress,
        UploadCompleted,
        FirmwareConsistencyCheckInProgress,
        FirmwareConsistencyCheckFailed,
        FirmwareConsistencyCheckSucceeded,
        FirmwareActivationStarted,
        FirmwareActivationFailed,
        FirmwareActivationCompleted,
        PreviousFirmwareReactivation,
    }
}
