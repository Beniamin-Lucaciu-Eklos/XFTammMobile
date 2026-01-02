using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;
using TammMobile.Core;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLCurrentDiagnosticsAttribute : ModbusAttribute<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLCurrentDiagnosticsAttribute(IDevice device)
            : this(226, 4, device)
        {
        }

        public MiniDLCurrentDiagnosticsAttribute(ushort address, ushort count, IDevice device)
            : base(address, count, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            this.Value = new CurrentDiagnosticsFlags();
        }
        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLCurrentDiagnosticsAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = new CurrentDiagnosticsFlags();

            MiniDLCurrentDiagnosticsFlags diag = (MiniDLCurrentDiagnosticsFlags)(int)value;

            this.Value.SetFlag(CurrentDiagnosticsValue.DigitalInput1Status, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.DigitalInput1Status));
            this.Value.SetFlag(CurrentDiagnosticsValue.DigitalInput2Status, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.DigitalInput2Status));
            this.Value.SetFlag(CurrentDiagnosticsValue.GeneralAlarm, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.GeneralAlarm));
            this.Value.SetFlag(CurrentDiagnosticsValue.BatteryLevelCritical, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.BatteryLevelCritical));
            this.Value.SetFlag(CurrentDiagnosticsValue.AlarmSensor1, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmSensor1));
            this.Value.SetFlag(CurrentDiagnosticsValue.AlarmSensor2, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmSensor2));
            this.Value.SetFlag(CurrentDiagnosticsValue.RTCError, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.RTCError));
            this.Value.SetFlag(CurrentDiagnosticsValue.AlarmLogged, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmLogged));
            this.Value.SetFlag(CurrentDiagnosticsValue.CommunicationError, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.CommunicationError));
            this.Value.SetFlag(CurrentDiagnosticsValue.ConversionError, diag.HasFlag(MiniDLCurrentDiagnosticsFlags.ConversionError));
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Long; } }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            //nothing to do here
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.Invalidate(exInvalidate);
        }
    }
}