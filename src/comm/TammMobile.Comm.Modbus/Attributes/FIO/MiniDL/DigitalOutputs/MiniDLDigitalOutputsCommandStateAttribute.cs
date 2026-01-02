using TammMobile.Comm.Modbus.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public abstract class MiniDLDigitalOutputCommandStateBaseAttribute : ModbusAttribute<MiniDLDigitalOutputCommandState>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutputCommandStateBaseAttribute(ushort address, IDevice device)
                : base(address, 1, ModbusSlave.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLDigitalOutputCommandState)value;
        }

        public override MiniDLDigitalOutputCommandState Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLDigitalOutput1CommandStateAttribute : MiniDLDigitalOutputCommandStateBaseAttribute
    {
        public MiniDLDigitalOutput1CommandStateAttribute(IDevice device)
            : base(234, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput1CommandStateAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputCommandState> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.CommandState;
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputCommandState> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.CommandState;
        }
    }

    public class MiniDLDigitalOutput2CommandStateAttribute : MiniDLDigitalOutputCommandStateBaseAttribute
    {
        public MiniDLDigitalOutput2CommandStateAttribute(IDevice device)
            : base(243, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDigitalOutput2CommandStateAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputCommandState> DeviceValueForReading(ITMDeviceData valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.CommandState;
        }

        protected override ITMDeviceValue<MiniDLDigitalOutputCommandState> DeviceValueForWriting(ITMDeviceData valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.CommandState;
        }
    }
}