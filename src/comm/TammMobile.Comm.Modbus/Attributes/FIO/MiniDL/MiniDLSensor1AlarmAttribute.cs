using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using TammMobile.Comm.Modbus.Types;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLSensor1AlarmAttribute : ModbusAttribute<MiniDLAlarmThresholds>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLSensor1AlarmAttribute(IDevice device)
            : base(350, 18, ModbusSlave.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            this.Value = new MiniDLAlarmThresholds();
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLSensor1AlarmAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            float[] fVal = Array.ConvertAll<object, float>((object[])value, new Converter<object, float>(Convert.ToSingle));

            MiniDLSensorThresholdMask eventMask = new MiniDLSensorThresholdMask();
            MiniDLSensorThresholdMask alarmMask = new MiniDLSensorThresholdMask();
            eventMask.Content = (MiniDLSensorThresholdFlags)(int)fVal[7];
            alarmMask.Content = (MiniDLSensorThresholdFlags)(int)fVal[8];

            MiniDLAlarmThresholds content = new MiniDLAlarmThresholds();
            content.SignalId = (uint)MiniDLAlarmId.G1;
            content.FaultHigh.ThresholdValue = fVal[1];
            content.FaultHigh.AlarmEnabled = alarmMask.ThresholdFLS;
            content.FaultHigh.EventEnabled = eventMask.ThresholdFLS;

            content.AlarmHighHigh.ThresholdValue = fVal[2];
            content.AlarmHighHigh.AlarmEnabled = alarmMask.ThresholdAA;
            content.AlarmHighHigh.EventEnabled = eventMask.ThresholdAA;

            content.AlarmHigh.ThresholdValue = fVal[3];
            content.AlarmHigh.AlarmEnabled = alarmMask.ThresholdA;
            content.AlarmHigh.EventEnabled = eventMask.ThresholdA;

            content.AlarmLow.ThresholdValue = fVal[4];
            content.AlarmLow.AlarmEnabled = alarmMask.ThresholdB;
            content.AlarmLow.EventEnabled = eventMask.ThresholdB;

            content.AlarmLowLow.ThresholdValue = fVal[5];
            content.AlarmLowLow.AlarmEnabled = alarmMask.ThresholdBB;
            content.AlarmLowLow.EventEnabled = eventMask.ThresholdBB;

            content.FaultLow.ThresholdValue = fVal[6];
            content.FaultLow.AlarmEnabled = alarmMask.ThresholdFLI;
            content.FaultLow.EventEnabled = eventMask.ThresholdFLI;

            SetValue(content);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            SetValue(valuesForWriting.MiniDL.Sensor1AlarmThresholds.Value);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            valuesForReading.MiniDL.Sensor1AlarmThresholds.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            valuesForReading.MiniDL.Sensor1AlarmThresholds.SetValue(valuesForWriting.MiniDL.Sensor1AlarmThresholds.Value, valuesForWriting.MiniDL.Sensor1AlarmThresholds.ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.MiniDL.Sensor1AlarmThresholds.Invalidate(exInvalidate);
        }

        public override MiniDLAlarmThresholds Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Sensor1Alarm; } }
    }
}