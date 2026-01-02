using TammMobile.Comm.Modbus.Types;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLDigitalInputsAlarmsAndEventsSettingsAttribute : ModbusAttribute<IModbusByteArray>, IModbusByteArray
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        private ushort _duration;
        private uint _eventMask;
        private uint _alarmMask;


        public MiniDLDigitalInputsAlarmsAndEventsSettingsAttribute(IDevice device)
            : base(475, 5, ModbusSlave.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalInputsAlarmsAndEventsSettingsAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] byValue = (byte[])value;

            _eventMask = BitConverter.ToUInt32(byValue, 0);
            _alarmMask = BitConverter.ToUInt32(byValue, 4);
            _duration = BitConverter.ToUInt16(byValue, 8);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            MiniDLDigitalInputsAlarmsAndEventsSettings settings = valuesForWriting.MiniDL.DigitalInputsAlarmsAndEventsSettings.Value;

            _eventMask = 0;
            _eventMask |= (uint)(settings.DigitalInput1RaisesEvents ? 0x1 : 0);
            _eventMask |= (uint)(settings.DigitalInput2RaisesEvents ? 0x2 : 0);

            _alarmMask = 0;
            _alarmMask |= (uint)(settings.DigitalInput1RaisesAlarms ? 0x1 : 0);
            _alarmMask |= (uint)(settings.DigitalInput2RaisesAlarms ? 0x2 : 0);

            _duration = settings.Duration;

            SetValue((IModbusByteArray)this);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            MiniDLDigitalInputsAlarmsAndEventsSettings settings = new MiniDLDigitalInputsAlarmsAndEventsSettings();

            settings.DigitalInput1RaisesEvents = (_eventMask & 0x1) != 0;
            settings.DigitalInput2RaisesEvents = (_eventMask & 0x2) != 0;
            settings.DigitalInput1RaisesAlarms = (_alarmMask & 0x1) != 0;
            settings.DigitalInput2RaisesAlarms = (_alarmMask & 0x2) != 0;
            settings.Duration = _duration;

            valuesForReading.MiniDL.DigitalInputsAlarmsAndEventsSettings.SetValue(settings, ValueException);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            ITMDeviceValue<MiniDLDigitalInputsAlarmsAndEventsSettings> settingsForWriting = valuesForWriting.MiniDL.DigitalInputsAlarmsAndEventsSettings;
            ITMDeviceValue<MiniDLDigitalInputsAlarmsAndEventsSettings> settingsForReading = valuesForReading.MiniDL.DigitalInputsAlarmsAndEventsSettings;

            settingsForReading.Value.DigitalInput1RaisesAlarms = settingsForWriting.Value.DigitalInput1RaisesAlarms;
            settingsForReading.Value.DigitalInput2RaisesAlarms = settingsForWriting.Value.DigitalInput2RaisesAlarms;
            settingsForReading.Value.DigitalInput1RaisesEvents = settingsForWriting.Value.DigitalInput1RaisesEvents;
            settingsForReading.Value.DigitalInput2RaisesEvents = settingsForWriting.Value.DigitalInput2RaisesEvents;
            settingsForReading.Value.Duration = settingsForWriting.Value.Duration;
            settingsForReading.SetValueExceptionIfNeeded(settingsForWriting.ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.MiniDL.DigitalInputsAlarmsAndEventsSettings.Invalidate();
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.ByteArray; } }

        public override IModbusByteArray Value
        {
            get { return this; }
            protected set { /* intentionally empty */ }
        }

        public byte[] GetBytes()
        {
            List<byte> bytes = new List<byte>();

            bytes.AddRange(BitConverter.GetBytes(_eventMask));
            bytes.AddRange(BitConverter.GetBytes(_alarmMask));
            bytes.AddRange(BitConverter.GetBytes(_duration));

            return bytes.ToArray();
        }
    }
}
