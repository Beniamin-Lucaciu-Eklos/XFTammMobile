using TammMobile.Comm.Modbus.Helpers;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Readings
{
    public abstract class MiniDLAlarmOrEventRecordAttribute<T> : ModbusAttribute<T> where T : MiniDLAlarmOrEventBase, new()
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLAlarmOrEventRecordAttribute(ushort address, ModbusSlave slave, IDevice device)
            : base(address, 13, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            try
            {
                Value = new T();

                byte[] byValue = (byte[])value;

                try
                {
                    Value.TimeStamp = ParseHelper.ParseMiniDLTimestamp(byValue);
                }
                catch (Exception ex)
                {
                    TrnLogger.Instance.WriteError(ex, $"Fail on acquire alarm date at:{this.Address}");
                    Value.TimeStamp = DateTime.MinValue;
                }

                Value.ID = BitConverter.ToUInt16(new byte[] { byValue[6], byValue[7] }, 0);

                Value.Type = (MiniDLAlarmOrEventKind)BitConverter.ToUInt16(new byte[] { byValue[8], byValue[9] }, 0);

                ushort alarmNum = BitConverter.ToUInt16(new byte[] { byValue[10], byValue[11] }, 0);

                Func<AlarmStatus> parseRiseReturnStatus = () =>
                {
                    ushort status = BitConverter.ToUInt16(new byte[] { byValue[12], byValue[13] }, 0);
                    return status == 1 ? AlarmStatus.Return : AlarmStatus.Rise;
                };

                uint alarmMask = BitConverter.ToUInt32(new byte[] { byValue[16], byValue[17], byValue[14], byValue[15] }, 0);

                switch (Value.Type)
                {
                    case MiniDLAlarmOrEventKind.Analogue:
                        Value.Status = parseRiseReturnStatus();
                        Value.ParametersValues = (MiniDLLogParametersValue)alarmNum;
                        Value.AnalogInputAlarmOrEventType = (MiniDLAlarmOrEventAnalogInputValues)alarmMask;
                        Value.ValueType = LogValueType.Float;
                        Value.Value = BitConverter.ToSingle(new byte[] { byValue[20], byValue[21], byValue[18], byValue[19] }, 0);
                        break;

                    case MiniDLAlarmOrEventKind.Counter:
                        Value.Status = parseRiseReturnStatus();
                        Value.ParametersValues = (MiniDLLogParametersValue)alarmNum;
                        Value.AnalogInputAlarmOrEventType = (MiniDLAlarmOrEventAnalogInputValues)alarmMask;
                        Value.ValueType = LogValueType.Int;
                        Value.Value = BitConverter.ToInt32(new byte[] { byValue[20], byValue[21], byValue[18], byValue[19] }, 0);
                        break;

                    case MiniDLAlarmOrEventKind.Digital:
                        Value.Status = parseRiseReturnStatus();
                        Value.ValueType = LogValueType.Diagnostics;

                        MiniDLCurrentDiagnosticsFlags deviceDiagnosticsFlags = (MiniDLCurrentDiagnosticsFlags)alarmMask;

                        Value.DiagnosticsFlags = new CurrentDiagnosticsFlags();
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.DigitalInput1Status, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.DigitalInput1Status));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.DigitalInput2Status, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.DigitalInput2Status));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.GeneralAlarm, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.GeneralAlarm));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.BatteryLevelCritical, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.BatteryLevelCritical));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.AlarmSensor1, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmSensor1));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.AlarmSensor2, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmSensor2));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.RTCError, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.RTCError));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.AlarmLogged, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmLogged));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.CommunicationError, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.CommunicationError));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.ConversionError, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.ConversionError));
                        break;

                    case MiniDLAlarmOrEventKind.ConfigurationChange:
                        Value.Status = parseRiseReturnStatus();
                        break;

                    case MiniDLAlarmOrEventKind.StartEndCalibration:
                        Value.Status = parseRiseReturnStatus();
                        Value.StartEndCalibrationOperations = (MiniDLStartEndCalibrationOperation)alarmNum;
                        break;

                    case MiniDLAlarmOrEventKind.NormalOperatingStatusON:
                    case MiniDLAlarmOrEventKind.RTCError:
                        Value.Status = AlarmStatus.RiseOnly;
                        break;

                    case MiniDLAlarmOrEventKind.CommunicationEvent:
                        Value.Status = AlarmStatus.RiseOnly;
                        Value.CommunicationEvents = (MiniDLCommunicationEvent)alarmNum;
                        break;

                    case MiniDLAlarmOrEventKind.HWReset:
                        Value.Status = AlarmStatus.RiseOnly;
                        break;

                    case MiniDLAlarmOrEventKind.AnalogueError:
                        Value.Status = parseRiseReturnStatus();
                        Value.ParametersValues = (MiniDLLogParametersValue)alarmNum;
                        break;

                    case MiniDLAlarmOrEventKind.LowBattery:
                        Value.Status = parseRiseReturnStatus();
                        Value.BatteryType = (MiniDLBatteryType)alarmNum;
                        break;

                    case MiniDLAlarmOrEventKind.GeneralAlarm:
                    case MiniDLAlarmOrEventKind.EvtRegErase:
                        Value.Status = AlarmStatus.RiseOnly;
                        break;

                    case MiniDLAlarmOrEventKind.SetDateTime:
                        Value.Status = AlarmStatus.RiseOnly;
                        //byte[] byDate;

                        //byDate = new byte[] { byValue[18], byValue[19], byValue[20], byValue[21] };
                        //byDate = new byte[] { byValue[20], byValue[21], byValue[18], byValue[19] };

                        //uint seconds = BitConverter.ToUInt32(byDate, 0);
                        //Value.Value = seconds.UnixSecondsToUtcTime();


                        //Value.Value = ParseHelper.ParseMiniDLTimestamp(byDate);

                        //byDate = new byte[] { byValue[22], byValue[23], byValue[24], byValue[25] };
                        //Value.PreviousValue = ParseHelper.ParseMiniDLTimestamp(byDate);

                        break;

                    case MiniDLAlarmOrEventKind.ConfigurationDataModified:
                        Value.Status = AlarmStatus.RiseOnly;
                        Value.ConfigurationDataChanges = (MiniDLConfigurationDataChangeEvent)alarmNum;
                        Value.Value = BitConverter.ToSingle(new byte[] { byValue[20], byValue[21], byValue[18], byValue[19] }, 0);
                        Value.PreviousValue = BitConverter.ToSingle(new byte[] { byValue[24], byValue[25], byValue[22], byValue[23] }, 0);
                        break;

                    case MiniDLAlarmOrEventKind.MaintenanceStatus:
                        Value.Status = parseRiseReturnStatus();
                        break;

                    case MiniDLAlarmOrEventKind.NewFWReceived:
                    case MiniDLAlarmOrEventKind.NewFWActivated:
                        Value.Status = AlarmStatus.RiseOnly;
                        break;

                    case MiniDLAlarmOrEventKind.PowerOff:
                        Value.Status = parseRiseReturnStatus();
                        break;

                    case MiniDLAlarmOrEventKind.ProgKeyActivation:
                        Value.Status = AlarmStatus.RiseOnly;
                        break;

                    case MiniDLAlarmOrEventKind.Reset:
                        Value.Status = AlarmStatus.RiseOnly;
                        Value.ResetHistoricalDataEvents = (MiniDLResetHistoricalDataEvent)alarmNum;
                        break;

                    case MiniDLAlarmOrEventKind.BatterySubstitution:
                        Value.Status = AlarmStatus.RiseOnly;
                        Value.BatteryChangeEvents = (MiniDLBatteryChangeEvent)alarmNum;
                        break;

                    case MiniDLAlarmOrEventKind.WarmRestart:
                    case MiniDLAlarmOrEventKind.ColdRestart:
                    case MiniDLAlarmOrEventKind.OperatorIntervention:
                        Value.Status = AlarmStatus.RiseOnly;
                        break;
                }
            }
            catch (Exception ex)
            {
                throw MiniDLValueParseException.Create(ex.Message, ex);
            }
        }

        public override T Value { get; protected set; }
    }
}