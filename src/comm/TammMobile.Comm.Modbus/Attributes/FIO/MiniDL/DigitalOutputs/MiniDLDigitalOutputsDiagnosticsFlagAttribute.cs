using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public abstract class MiniDLDigitalOutputsDiagnosticsFlagBaseAttribute : ModbusIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        private CurrentDiagnosticsFlags _diagnosticsFlags;

        public MiniDLDigitalOutputsDiagnosticsFlagBaseAttribute(ushort address, IDevice device)
            : base(address, ModbusSlave.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            _diagnosticsFlags = new CurrentDiagnosticsFlags();
        }

        protected new abstract ITMDeviceValue<CurrentDiagnosticsFlags> DeviceValueForReading(ITMDeviceData valuesForReading);

        protected new abstract ITMDeviceValue<CurrentDiagnosticsFlags> DeviceValueForWriting(ITMDeviceData valuesForWriting);

        protected override void OnAcquireValue(object value)
        {
            MiniDLCurrentDiagnosticsFlags diag = (MiniDLCurrentDiagnosticsFlags)(int)value;
            _diagnosticsFlags.Clear();

            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValue.DigitalInput1Status, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.DigitalInput1Status));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValue.DigitalInput2Status, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.DigitalInput2Status));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValue.BatteryLevelCritical, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.BatteryLevelCritical));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValue.GeneralAlarm, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.GeneralAlarm));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValue.AlarmSensor1, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmSensor1));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValue.AlarmSensor2, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmSensor2));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValue.RTCError, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.RTCError));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValue.AlarmLogged, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmLogged));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValue.CommunicationError, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.CommunicationError));
            _diagnosticsFlags.SetFlag(CurrentDiagnosticsValue.ConversionError, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.ConversionError));
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            DeviceValueForReading(valuesForReading).SetValue(_diagnosticsFlags.Clone(), ValueException);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            int value = 0;

            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValue.DigitalInput1Status) ? 1 << 0 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValue.DigitalInput2Status) ? 1 << 1 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValue.BatteryLevelCritical) ? 1 << 2 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValue.GeneralAlarm) ? 1 << 3 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValue.AlarmSensor1) ? 1 << 4 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValue.AlarmSensor2) ? 1 << 5 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValue.RTCError) ? 1 << 6 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValue.AlarmLogged) ? 1 << 7 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValue.CommunicationError) ? 1 << 8 : 0;
            value += DeviceValueForWriting(valuesForWriting).Value.GetFlag(CurrentDiagnosticsValue.ConversionError) ? 1 << 9 : 0;

            SetValue(value);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            DeviceValueForReading(valuesForReading).SetValue(DeviceValueForWriting(valuesForWriting).Value, DeviceValueForWriting(valuesForWriting).ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            DeviceValueForReading(valuesForReading).Invalidate(exInvalidate);
        }
    }

    public class MiniDLDigitalOutput1CurrentDiagnosticsFlagAttribute : MiniDLDigitalOutputsDiagnosticsFlagBaseAttribute
    {
        public MiniDLDigitalOutput1CurrentDiagnosticsFlagAttribute(IDevice device)
            : base(237, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput1CurrentDiagnosticsFlagAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<CurrentDiagnosticsFlags> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.DiagnosticsFlags;
        }

        protected override ITMDeviceValue<CurrentDiagnosticsFlags> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.DiagnosticsFlags;
        }
    }

    public class MiniDLDigitalOutput2CurrentDiagnosticsFlagAttribute : MiniDLDigitalOutputsDiagnosticsFlagBaseAttribute
    {
        public MiniDLDigitalOutput2CurrentDiagnosticsFlagAttribute(IDevice device)
            : base(246, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput2CurrentDiagnosticsFlagAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<CurrentDiagnosticsFlags> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.DiagnosticsFlags;
        }

        protected override ITMDeviceValue<CurrentDiagnosticsFlags> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.DiagnosticsFlags;
        }
    }
}