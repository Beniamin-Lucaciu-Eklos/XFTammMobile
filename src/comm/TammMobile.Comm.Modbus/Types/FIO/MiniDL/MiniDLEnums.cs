using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBEnum;

namespace TammMobile.Comm.Modbus.Types.FIO.MiniDL
{
    public enum MiniDLAlarmId
    {
        NotSet = 0,
        G1 = 1,
        G2 = 2
    }

    public enum MiniDLCommandValue
    {
        LastCommandExecuted = 0,
        LastCommandUnknown = 1,
        LastCommandNACK = 2,
        StartLogging = 3,
        StopLogging = 4,
        LogErase = 5,
        WriteDateAndTime = 6,
        WriteDateAndTimeImmediate = 7,
        EndOfCommunication = 8,
        EVCDBatteryChange = 9,
        ModemBatteryChange1 = 10,
        ModemBatteryChange2 = 11,
        EnterMaintenanceStatus = 12,
        ExitMaintenanceStatus = 13,
        ResetDiagnostics = 14,
        ModemInit = 15,
        ModemCall = 16,
        EnterConfigurationStatus = 17,
        ExitConfigurationStatus = 18,
        EnterNormalOperationStatus = 19,
    }

    public enum MiniDLCalibrationCommand
    {
        StartCalibration = 1,
        SetZeroScaleFirstPoint = 2,
        SetFullScaleSecondPoint = 3,
        EndCalibrationAndSave = 4,
        EndCalibrationAndCancel = 5,
    }

    public enum FunctionCode
    {
        DataTransfer = 0xE0,
        Test = 0xE1,
        HmLmCommunication = 0xE2,
    }

    public enum Operation
    {
        ClearAllArea = 0x00,
        FlashBlockErase = 0x01,
        WriteFrame = 0x02,
        ReadFrame = 0x04,
        Validate = 0x10,
        ValidateWithTime = 0x11,
        ValidateMulti = 0x12,
        CheckValidation = 0x13
    }

    public enum Area
    {
        UpgradeFirmware = 0x01,
        UpgradeCalibrazione = 0x02,
        Configurazione = 0x03,
        PrimoCollaudo = 0x04,
        UpgradeFirmwareMicroL = 0x11,
        FlashInterna = 0x80,
        RamInterna = 0x81,
        RamEsterna = 0x82,
        FlashEsterna = 0x83,
        TraceDiSistema = 0xA0
    }

    public enum OperationResult
    {
        Success = 0x00,
        Failure = 0x80,
        UnknownCommand = 0x81,
        InvalidParameter = 0x82,
        InvalidAddress = 0x83,
        InvalidMsgLength = 0x84,
        AccessDenied = 0x85,
        WritingError = 0x86,
        WorkInProgress = 0x87
    }

    [Flags]
    public enum MiniDLCurrentDiagnosticsFlags
    {
        DigitalInput1Status = 0x1,
        DigitalInput2Status = 0x2,
        BatteryLevelCritical = 0x4,
        GeneralAlarm = 0x8,
        AlarmSensor1 = 0x10,
        AlarmSensor2 = 0x20,
        RTCError = 0x40,
        AlarmLogged = 0x80,
        CommunicationError = 0x100,
        ConversionError = 0x200,
    }
}